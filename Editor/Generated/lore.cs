// Copyright Epic Games, Inc. All Rights Reserved.

namespace LoreVcs
{

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using LoreVcs.Types;
using LoreVcs.Types.Args;
using LoreVcs.Types.Enums;
using LoreVcs.Types.Events;
using static LoreVcs.Interop.Native;

public delegate int LoreFunction<LoreArgs>(
    in LoreGlobalArgs globalArgs,
    in LoreArgs args,
    LoreEventCallbackConfig callback
);
public delegate TaskCompletionSource<int> LoreFunctionAsync<LoreArgs>(
    in LoreGlobalArgs globalArgs,
    in LoreArgs args,
    LoreEventCallbackConfig callback
);

/// <summary>
/// Thrown when a Lore operation finishes with a non-zero return code. The
/// message is built from the ERROR events emitted during the operation,
/// falling back to the failed COMPLETE event's error message when no ERROR
/// event was emitted, so an explicit error always takes precedence.
/// </summary>
public sealed class LoreError : Exception
{
    public int ReturnCode { get; }
    public IReadOnlyList<string> Messages { get; }

    public LoreError(int returnCode, IReadOnlyList<string>? messages = null)
        : base(BuildMessage(returnCode, messages))
    {
        ReturnCode = returnCode;
        Messages = messages ?? Array.Empty<string>();
    }

    private static string BuildMessage(int returnCode, IReadOnlyList<string>? messages)
    {
        if (messages != null && messages.Count > 0)
        {
            return $"Lore operation failed with code {returnCode}: {string.Join("; ", messages)}";
        }
        return $"Lore operation failed with code {returnCode}";
    }
}

/// <summary>
/// Accumulates error context from the terminal events of a Lore operation: the
/// message of every ERROR event, and the error message of a failed COMPLETE
/// event (non-zero status). The COMPLETE message is only surfaced when no ERROR
/// event was recorded, so an explicit error always takes precedence.
/// </summary>
internal sealed class TerminalEventRecorder
{
    private readonly List<string> errorMessages = new();
    private string? completeError;

    public void Record(LoreEventFFI loreEvent)
    {
        if (loreEvent.Tag == LoreEventTag.ERROR)
        {
            errorMessages.Add(loreEvent.GetData<LoreErrorEventDataFFI>().ErrorInner);
        }
        else if (loreEvent.Tag == LoreEventTag.COMPLETE)
        {
            var data = loreEvent.GetData<LoreCompleteEventDataFFI>();
            if (data.Status != 0)
            {
                completeError = data.Error.Message;
            }
        }
    }

    // ERROR event messages take precedence; otherwise fall back to the failed
    // COMPLETE event's error message when one was recorded.
    public IReadOnlyList<string> Messages()
    {
        if (errorMessages.Count > 0)
        {
            return errorMessages;
        }
        var complete = completeError;
        if (!string.IsNullOrEmpty(complete))
        {
            return new List<string> { complete };
        }
        return Array.Empty<string>();
    }
}

public sealed class LoreExecutor<LoreArgs>
{
    private LoreGlobalArgs globalArgs;
    private LoreArgs args;
    private LoreFunction<LoreArgs> function;
    private LoreFunctionAsync<LoreArgs> functionAsync;
    private LoreCallback callback = (LoreEventFFI loreEvent, ulong userContext) => { };
    private HashSet<LoreEventTag> filterTags = new();
    private List<LoreEvent> collectedEvents = new();
    private Channel<LoreEvent> channel;
    private ulong userContext;
    private bool terminated;
    private TerminalEventRecorder recorder = new();

    private void WaitEventHandler(LoreEventFFI loreEvent, ulong userContext)
    {
        Lore.HandleGlobalCallbackEvent(loreEvent, userContext);
        recorder.Record(loreEvent);
        if (filterTags.Count > 0 && !filterTags.Contains(loreEvent.Tag))
        {
            return;
        }

        callback(loreEvent, userContext);
    }

    private void CollectEventHandler(LoreEventFFI loreEvent, ulong userContext)
    {
        Lore.HandleGlobalCallbackEvent(loreEvent, userContext);
        recorder.Record(loreEvent);
        if (filterTags.Count > 0 && !filterTags.Contains(loreEvent.Tag))
        {
            return;
        }

        callback(loreEvent, userContext);

        collectedEvents.Add(loreEvent.Clone());
    }

    private void AsyncIterEventHandler(LoreEventFFI loreEvent, ulong userContext)
    {
        Lore.HandleGlobalCallbackEvent(loreEvent, userContext);
        recorder.Record(loreEvent);
        if (filterTags.Count > 0 && !filterTags.Contains(loreEvent.Tag))
        {
            if (loreEvent.Tag == LoreEventTag.END)
            {
                channel.Writer.Complete();
            }
            return;
        }

        callback(loreEvent, userContext);

        channel.Writer.TryWrite(loreEvent.Clone());

        if (loreEvent.Tag == LoreEventTag.END)
        {
            channel.Writer.Complete();
        }
    }

    public LoreExecutor(
        LoreGlobalArgs globalArgs,
        LoreArgs args,
        LoreFunction<LoreArgs> function,
        LoreFunctionAsync<LoreArgs> functionAsync
    )
    {
        this.globalArgs = globalArgs;
        this.args = args;
        this.function = function;
        this.functionAsync = functionAsync;
        this.channel = Channel.CreateUnbounded<LoreEvent>();
    }

    private void VerifyTermination()
    {
        if (terminated)
        {
            throw new InvalidOperationException("Already started");
        }
    }

    private void RaiseIfError(int returnCode)
    {
        if (returnCode != 0)
        {
            throw new LoreError(returnCode, recorder.Messages());
        }
    }

    public LoreExecutor<LoreArgs> Callback(LoreCallback callback)
    {
        this.callback = callback;
        return this;
    }

    public LoreExecutor<LoreArgs> FilterByType(LoreEventTag[] filterTags)
    {
        this.filterTags = new HashSet<LoreEventTag>(filterTags);
        return this;
    }

    public LoreExecutor<LoreArgs> UserContext(ulong userContext)
    {
        this.userContext = userContext;
        return this;
    }

    public int Wait()
    {
        VerifyTermination();
        terminated = true;
        recorder = new TerminalEventRecorder();
        var callback = new LoreEventCallbackConfig
        {
            UserContext = userContext,
            Func = WaitEventHandler,
        };
        var returnCode = function(globalArgs, args, callback);
        RaiseIfError(returnCode);
        return returnCode;
    }

    public async Task<int> WaitAsync()
    {
        VerifyTermination();
        terminated = true;
        recorder = new TerminalEventRecorder();
        var callback = new LoreEventCallbackConfig
        {
            UserContext = userContext,
            Func = WaitEventHandler,
        };
        // functionAsync starts the operation eagerly (so multiple WaitAsync()
        // calls run concurrently); awaiting its Task yields the return code.
        var returnCode = await functionAsync(globalArgs, args, callback).Task;
        RaiseIfError(returnCode);
        return returnCode;
    }

    public async IAsyncEnumerable<LoreEvent> AsyncIter()
    {
        VerifyTermination();
        terminated = true;
        recorder = new TerminalEventRecorder();
        var callback = new LoreEventCallbackConfig
        {
            UserContext = userContext,
            Func = AsyncIterEventHandler,
        };
        var taskCompletionSource = functionAsync(globalArgs, args, callback);
        await foreach (var ev in channel.Reader.ReadAllAsync())
        {
            yield return ev;
        }
        // The channel completed (END): surface a non-zero completion as an error.
        RaiseIfError(await taskCompletionSource.Task);
    }

    public List<LoreEvent> Collect()
    {
        VerifyTermination();
        terminated = true;
        recorder = new TerminalEventRecorder();

        collectedEvents.Clear();
        var callback = new LoreEventCallbackConfig
        {
            UserContext = userContext,
            Func = CollectEventHandler,
        };
        var returnCode = function(globalArgs, args, callback);
        RaiseIfError(returnCode);
        return collectedEvents;
    }

    public async Task<List<LoreEvent>> CollectAsync()
    {
        VerifyTermination();
        terminated = true;
        recorder = new TerminalEventRecorder();

        collectedEvents.Clear();
        var callback = new LoreEventCallbackConfig
        {
            UserContext = userContext,
            Func = CollectEventHandler,
        };
        var returnCode = await functionAsync(globalArgs, args, callback).Task;
        RaiseIfError(returnCode);
        return collectedEvents;
    }
}

public sealed class Lore
{
    private static readonly ConcurrentDictionary<
        LoreEventTag,
        ImmutableArray<LoreCallback>
    > event_subscriptions_by_event_type = new();

    // Creation methods
    /**
    * <summary>
    * Resolve user IDs to display names using the remote authentication service.
    * Requires an authenticated connection.
    *
    * When no user IDs are provided, returns the current user's identity using
    * locally cached tokens (equivalent to `lore_auth_local_user_info`).
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Auth Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_AUTH_USER_INFO` | `lore_auth_user_info_event_data_t` | Emitted with user id and display name for each resolved user |
    * </summary>
    */
    public static LoreExecutor<LoreAuthUserInfoArgs> AuthUserInfo(
        LoreGlobalArgs globalArgs,
        LoreAuthUserInfoArgs args
    )
    {
        return new LoreExecutor<LoreAuthUserInfoArgs>(
            globalArgs,
            args,
            LoreAuthUserInfo,
            LoreAuthUserInfoAsync
        );
    }

    /**
    * <summary>
    * Authenticate using an existing bearer token.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Auth Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_AUTH_USER_INFO` | `lore_auth_user_info_event_data_t` | Emitted with user id and display name after successful token authentication |
    * </summary>
    */
    public static LoreExecutor<LoreAuthLoginWithTokenArgs> AuthLoginWithToken(
        LoreGlobalArgs globalArgs,
        LoreAuthLoginWithTokenArgs args
    )
    {
        return new LoreExecutor<LoreAuthLoginWithTokenArgs>(
            globalArgs,
            args,
            LoreAuthLoginWithToken,
            LoreAuthLoginWithTokenAsync
        );
    }

    /**
    * <summary>
    * List all stored authentication identities.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Auth Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_AUTH_IDENTITY` | `lore_auth_identity_event_data_t` | Emitted once per stored identity |
    * </summary>
    */
    public static LoreExecutor<LoreAuthListArgs> AuthList(
        LoreGlobalArgs globalArgs,
        LoreAuthListArgs args
    )
    {
        return new LoreExecutor<LoreAuthListArgs>(
            globalArgs,
            args,
            LoreAuthList,
            LoreAuthListAsync
        );
    }

    /**
    * <summary>
    * Remove stored authentication and authorization tokens.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreAuthLogoutArgs> AuthLogout(
        LoreGlobalArgs globalArgs,
        LoreAuthLogoutArgs args
    )
    {
        return new LoreExecutor<LoreAuthLogoutArgs>(
            globalArgs,
            args,
            LoreAuthLogout,
            LoreAuthLogoutAsync
        );
    }

    /**
    * <summary>
    * Clear all stored authentication data.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreAuthClearArgs> AuthClear(
        LoreGlobalArgs globalArgs,
        LoreAuthClearArgs args
    )
    {
        return new LoreExecutor<LoreAuthClearArgs>(
            globalArgs,
            args,
            LoreAuthClear,
            LoreAuthClearAsync
        );
    }

    /**
    * <summary>
    * Resolve user identities to display names from locally stored JWT tokens.
    *
    * Does not contact the auth service. Decodes cached JWT tokens to extract
    * display names. For user IDs without a local token, returns the raw user
    * ID. For remote resolution with proper authorization, use
    * `lore_auth_user_info` which queries the remote authentication service.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Auth Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_AUTH_USER_INFO` | `lore_auth_user_info_event_data_t` | Emitted with the resolved user id and display name |
    * </summary>
    */
    public static LoreExecutor<LoreAuthLocalUserInfoArgs> AuthLocalUserInfo(
        LoreGlobalArgs globalArgs,
        LoreAuthLocalUserInfoArgs args
    )
    {
        return new LoreExecutor<LoreAuthLocalUserInfoArgs>(
            globalArgs,
            args,
            LoreAuthLocalUserInfo,
            LoreAuthLocalUserInfoAsync
        );
    }

    /**
    * <summary>
    * Authenticate interactively via a browser-based login flow.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Auth Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_AUTH_URL` | `lore_auth_url_event_data_t` | Emitted with the login URL when no_browser mode is requested |
    * | `LORE_EVENT_AUTH_USER_INFO` | `lore_auth_user_info_event_data_t` | Emitted with user id and display name after successful interactive authentication |
    * </summary>
    */
    public static LoreExecutor<LoreAuthLoginInteractiveArgs> AuthLoginInteractive(
        LoreGlobalArgs globalArgs,
        LoreAuthLoginInteractiveArgs args
    )
    {
        return new LoreExecutor<LoreAuthLoginInteractiveArgs>(
            globalArgs,
            args,
            LoreAuthLoginInteractive,
            LoreAuthLoginInteractiveAsync
        );
    }

    /**
    * <summary>
    * Create a new branch in the repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_CREATE` | `lore_branch_create_event_data_t` | Emitted when the branch has been successfully created, includes branch name and id |
    * </summary>
    */
    public static LoreExecutor<LoreBranchCreateArgs> BranchCreate(
        LoreGlobalArgs globalArgs,
        LoreBranchCreateArgs args
    )
    {
        return new LoreExecutor<LoreBranchCreateArgs>(
            globalArgs,
            args,
            LoreBranchCreate,
            LoreBranchCreateAsync
        );
    }

    /**
    * <summary>
    * Retrieve metadata about a specific branch.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_INFO` | `lore_branch_info_event_data_t` | Emitted with branch metadata (name, id, category, protection status, etc.) |
    * </summary>
    */
    public static LoreExecutor<LoreBranchInfoArgs> BranchInfo(
        LoreGlobalArgs globalArgs,
        LoreBranchInfoArgs args
    )
    {
        return new LoreExecutor<LoreBranchInfoArgs>(
            globalArgs,
            args,
            LoreBranchInfo,
            LoreBranchInfoAsync
        );
    }

    /**
    * <summary>
    * Show the changes and conflicts between two branches.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_DIFF_BEGIN` | `lore_branch_diff_begin_event_data_t` | Emitted before diff results begin streaming |
    * | `LORE_EVENT_BRANCH_DIFF_CHANGE_BEGIN` | `lore_branch_diff_change_begin_event_data_t` | Emitted before the list of changed files begins |
    * | `LORE_EVENT_BRANCH_DIFF_CHANGE` | `lore_branch_diff_change_event_data_t` | Emitted for each changed file between the two branches |
    * | `LORE_EVENT_BRANCH_DIFF_CHANGE_END` | `lore_branch_diff_change_end_event_data_t` | Emitted after all changed files have been reported |
    * | `LORE_EVENT_BRANCH_DIFF_CONFLICT_BEGIN` | `lore_branch_diff_conflict_begin_event_data_t` | Emitted before the list of conflicting files begins |
    * | `LORE_EVENT_BRANCH_DIFF_CONFLICT` | `lore_branch_diff_conflict_event_data_t` | Emitted for each file that has a conflict between the two branches |
    * | `LORE_EVENT_BRANCH_DIFF_CONFLICT_END` | `lore_branch_diff_conflict_end_event_data_t` | Emitted after all conflict files have been reported |
    * | `LORE_EVENT_BRANCH_DIFF_END` | `lore_branch_diff_end_event_data_t` | Emitted after all diff results have been streamed |
    * </summary>
    */
    public static LoreExecutor<LoreBranchDiffArgs> BranchDiff(
        LoreGlobalArgs globalArgs,
        LoreBranchDiffArgs args
    )
    {
        return new LoreExecutor<LoreBranchDiffArgs>(
            globalArgs,
            args,
            LoreBranchDiff,
            LoreBranchDiffAsync
        );
    }

    /**
    * <summary>
    * Enable write protection on a branch to prevent direct commits.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_PROTECT` | `lore_branch_protect_event_data_t` | Emitted when the branch has been successfully protected |
    * </summary>
    */
    public static LoreExecutor<LoreBranchProtectArgs> BranchProtect(
        LoreGlobalArgs globalArgs,
        LoreBranchProtectArgs args
    )
    {
        return new LoreExecutor<LoreBranchProtectArgs>(
            globalArgs,
            args,
            LoreBranchProtect,
            LoreBranchProtectAsync
        );
    }

    /**
    * <summary>
    * Remove write protection from a branch.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_UNPROTECT` | `lore_branch_unprotect_event_data_t` | Emitted when the branch has been successfully unprotected |
    * </summary>
    */
    public static LoreExecutor<LoreBranchUnprotectArgs> BranchUnprotect(
        LoreGlobalArgs globalArgs,
        LoreBranchUnprotectArgs args
    )
    {
        return new LoreExecutor<LoreBranchUnprotectArgs>(
            globalArgs,
            args,
            LoreBranchUnprotect,
            LoreBranchUnprotectAsync
        );
    }

    /**
    * <summary>
    * Archive a branch in the repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_ARCHIVE` | `lore_branch_archive_event_data_t` | Emitted when the branch has been successfully archived |
    * </summary>
    */
    public static LoreExecutor<LoreBranchArchiveArgs> BranchArchive(
        LoreGlobalArgs globalArgs,
        LoreBranchArchiveArgs args
    )
    {
        return new LoreExecutor<LoreBranchArchiveArgs>(
            globalArgs,
            args,
            LoreBranchArchive,
            LoreBranchArchiveAsync
        );
    }

    /**
    * <summary>
    * List all branches in the repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_LIST_BEGIN` | `lore_branch_list_begin_event_data_t` | Emitted before branch list entries begin streaming |
    * | `LORE_EVENT_BRANCH_LIST_ENTRY` | `lore_branch_list_entry_event_data_t` | Emitted for each branch in the repository |
    * | `LORE_EVENT_BRANCH_LIST_END` | `lore_branch_list_end_event_data_t` | Emitted after all branch entries have been streamed |
    * </summary>
    */
    public static LoreExecutor<LoreBranchListArgs> BranchList(
        LoreGlobalArgs globalArgs,
        LoreBranchListArgs args
    )
    {
        return new LoreExecutor<LoreBranchListArgs>(
            globalArgs,
            args,
            LoreBranchList,
            LoreBranchListAsync
        );
    }

    /**
    * <summary>
    * Abort an in-progress branch merge and restore the pre-merge state.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_MERGE_ABORT_BEGIN` | `lore_branch_merge_abort_begin_event_data_t` | Emitted when aborting a branch merge, includes staged and current revision hashes |
    * | `LORE_EVENT_BRANCH_MERGE_ABORT_END` | `lore_branch_merge_abort_end_event_data_t` | Emitted after the merge abort has been completed |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during file realization while reverting merge changes |
    * </summary>
    */
    public static LoreExecutor<LoreBranchMergeAbortArgs> BranchMergeAbort(
        LoreGlobalArgs globalArgs,
        LoreBranchMergeAbortArgs args
    )
    {
        return new LoreExecutor<LoreBranchMergeAbortArgs>(
            globalArgs,
            args,
            LoreBranchMergeAbort,
            LoreBranchMergeAbortAsync
        );
    }

    /**
    * <summary>
    * Mark conflicting files in a merge as unresolved.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_MERGE_UNRESOLVE_FILE` | `lore_branch_merge_unresolve_file_event_data_t` | Emitted for each file that was marked as unresolved |
    * | `LORE_EVENT_BRANCH_MERGE_UNRESOLVE_REVISION` | `lore_branch_merge_unresolve_revision_event_data_t` | Emitted with the updated staged revision after unresolve completes |
    * </summary>
    */
    public static LoreExecutor<LoreBranchMergeUnresolveArgs> BranchMergeUnresolve(
        LoreGlobalArgs globalArgs,
        LoreBranchMergeUnresolveArgs args
    )
    {
        return new LoreExecutor<LoreBranchMergeUnresolveArgs>(
            globalArgs,
            args,
            LoreBranchMergeUnresolve,
            LoreBranchMergeUnresolveAsync
        );
    }

    /**
    * <summary>
    * Merge the current branch into a target branch.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_MERGE_INTO_FILE_BEGIN` | `lore_branch_merge_into_file_begin_event_data_t` | Emitted when starting to merge files into the target branch |
    * | `LORE_EVENT_BRANCH_MERGE_INTO_FILE` | `lore_branch_merge_into_file_event_data_t` | Emitted for each file being merged into the target branch |
    * | `LORE_EVENT_BRANCH_MERGE_INTO_FILE_END` | `lore_branch_merge_into_file_end_event_data_t` | Emitted after all files have been merged |
    * | `LORE_EVENT_BRANCH_MERGE_INTO_FRAGMENT_BEGIN` | `lore_branch_merge_into_fragment_begin_event_data_t` | Emitted when starting fragment transfer for a file |
    * | `LORE_EVENT_BRANCH_MERGE_INTO_FRAGMENT_PROGRESS` | `lore_branch_merge_into_fragment_progress_event_data_t` | Emitted periodically during fragment transfer |
    * | `LORE_EVENT_BRANCH_MERGE_INTO_FRAGMENT_END` | `lore_branch_merge_into_fragment_end_event_data_t` | Emitted when fragment transfer for a file completes |
    * | `LORE_EVENT_BRANCH_MERGE_INTO_REVISION` | `lore_branch_merge_into_revision_event_data_t` | Emitted with the resulting revision after the merge into is complete |
    * | `LORE_EVENT_BRANCH_MERGE_INTO_SYNC_BEGIN` | `lore_branch_merge_into_sync_begin_event_data_t` | Emitted when starting to apply the changes on the target state |
    * | `LORE_EVENT_BRANCH_MERGE_INTO_SYNC_END` | `lore_branch_merge_into_sync_end_event_data_t` | Emitted after applying the changes on the target state is complete |
    * | `LORE_EVENT_REVISION_COMMIT_BEGIN` | `lore_revision_commit_begin_event_data_t` | Emitted when auto-commit starts (if no conflicts) |
    * | `LORE_EVENT_REVISION_COMMIT_PROGRESS` | `lore_revision_commit_progress_event_data_t` | Emitted periodically during auto-commit file processing |
    * | `LORE_EVENT_REVISION_COMMIT_END` | `lore_revision_commit_end_event_data_t` | Emitted when auto-commit file processing completes |
    * | `LORE_EVENT_REVISION_COMMIT_REVISION` | `lore_revision_commit_revision_event_data_t` | Emitted with the committed revision details |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during changes realization |
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for each metadata entry of the committed revision |
    * | `LORE_EVENT_FRAGMENT_WRITE` | `lore_fragment_write_event_data_t` | Emitted for each file fragment written or deduplicated during commit |
    * </summary>
    */
    public static LoreExecutor<LoreBranchMergeIntoArgs> BranchMergeInto(
        LoreGlobalArgs globalArgs,
        LoreBranchMergeIntoArgs args
    )
    {
        return new LoreExecutor<LoreBranchMergeIntoArgs>(
            globalArgs,
            args,
            LoreBranchMergeInto,
            LoreBranchMergeIntoAsync
        );
    }

    /**
    * <summary>
    * Mark conflicting files in a merge as resolved.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_MERGE_RESOLVE_FILE` | `lore_branch_merge_resolve_file_event_data_t` | Emitted for each file that was marked as resolved |
    * | `LORE_EVENT_BRANCH_MERGE_RESOLVE_REVISION` | `lore_branch_merge_resolve_revision_event_data_t` | Emitted with the updated staged revision after resolve completes |
    * </summary>
    */
    public static LoreExecutor<LoreBranchMergeResolveArgs> BranchMergeResolve(
        LoreGlobalArgs globalArgs,
        LoreBranchMergeResolveArgs args
    )
    {
        return new LoreExecutor<LoreBranchMergeResolveArgs>(
            globalArgs,
            args,
            LoreBranchMergeResolve,
            LoreBranchMergeResolveAsync
        );
    }

    /**
    * <summary>
    * Resolve a merge conflict by accepting the "mine" version of each conflicting file.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_MERGE_RESOLVE_FILE` | `lore_branch_merge_resolve_file_event_data_t` | Emitted for each file resolved by keeping "mine" |
    * | `LORE_EVENT_BRANCH_MERGE_RESOLVE_REVISION` | `lore_branch_merge_resolve_revision_event_data_t` | Emitted with the updated staged revision |
    * </summary>
    */
    public static LoreExecutor<LoreBranchMergeResolveMineArgs> BranchMergeResolveMine(
        LoreGlobalArgs globalArgs,
        LoreBranchMergeResolveMineArgs args
    )
    {
        return new LoreExecutor<LoreBranchMergeResolveMineArgs>(
            globalArgs,
            args,
            LoreBranchMergeResolveMine,
            LoreBranchMergeResolveMineAsync
        );
    }

    /**
    * <summary>
    * Resolve a merge conflict by accepting the "theirs" version of each conflicting file.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_MERGE_RESOLVE_FILE` | `lore_branch_merge_resolve_file_event_data_t` | Emitted for each file resolved by keeping "theirs" |
    * | `LORE_EVENT_BRANCH_MERGE_RESOLVE_REVISION` | `lore_branch_merge_resolve_revision_event_data_t` | Emitted with the updated staged revision |
    * </summary>
    */
    public static LoreExecutor<LoreBranchMergeResolveTheirsArgs> BranchMergeResolveTheirs(
        LoreGlobalArgs globalArgs,
        LoreBranchMergeResolveTheirsArgs args
    )
    {
        return new LoreExecutor<LoreBranchMergeResolveTheirsArgs>(
            globalArgs,
            args,
            LoreBranchMergeResolveTheirs,
            LoreBranchMergeResolveTheirsAsync
        );
    }

    /**
    * <summary>
    * Restart an in-progress merge, re-materializing conflicted files.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_MERGE_CONFLICT_FILE` | `lore_branch_merge_conflict_file_event_data_t` | Emitted for each file with a remaining merge conflict |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during file realization during restart |
    * | `LORE_EVENT_REVISION_SYNC_FILE` | `lore_revision_sync_file_event_data_t` | Emitted for each file re-materialized during restart |
    * </summary>
    */
    public static LoreExecutor<LoreBranchMergeRestartArgs> BranchMergeRestart(
        LoreGlobalArgs globalArgs,
        LoreBranchMergeRestartArgs args
    )
    {
        return new LoreExecutor<LoreBranchMergeRestartArgs>(
            globalArgs,
            args,
            LoreBranchMergeRestart,
            LoreBranchMergeRestartAsync
        );
    }

    /**
    * <summary>
    * Start a merge from another branch into the current branch.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_MERGE_START_BEGIN` | `lore_branch_merge_start_begin_event_data_t` | Emitted when merge begins, includes source branch and revision info |
    * | `LORE_EVENT_BRANCH_MERGE_START_END` | `lore_branch_merge_start_end_event_data_t` | Emitted when merge operation completes, includes sync stats and conflict flag |
    * | `LORE_EVENT_BRANCH_MERGE_CONFLICT_FILE` | `lore_branch_merge_conflict_file_event_data_t` | Emitted for each file with an unresolved merge conflict |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during the apply_diff phase of the merge |
    * | `LORE_EVENT_REVISION_SYNC_FILE` | `lore_revision_sync_file_event_data_t` | Emitted for each file modified during merge realization |
    * | `LORE_EVENT_FILE_STAGE_FILE` | `lore_file_stage_file_event_data_t` | Emitted for each file staged for deletion during merge realization |
    * | `LORE_EVENT_REVISION_COMMIT_BEGIN` | `lore_revision_commit_begin_event_data_t` | Emitted when auto-commit starts (no conflicts, no_commit=false) |
    * | `LORE_EVENT_REVISION_COMMIT_PROGRESS` | `lore_revision_commit_progress_event_data_t` | Emitted periodically during auto-commit |
    * | `LORE_EVENT_REVISION_COMMIT_END` | `lore_revision_commit_end_event_data_t` | Emitted when auto-commit file processing completes |
    * | `LORE_EVENT_REVISION_COMMIT_REVISION` | `lore_revision_commit_revision_event_data_t` | Emitted with the committed revision details |
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for each metadata entry of the committed revision |
    * | `LORE_EVENT_FRAGMENT_WRITE` | `lore_fragment_write_event_data_t` | Emitted for each fragment written during auto-commit |
    * </summary>
    */
    public static LoreExecutor<LoreBranchMergeStartArgs> BranchMergeStart(
        LoreGlobalArgs globalArgs,
        LoreBranchMergeStartArgs args
    )
    {
        return new LoreExecutor<LoreBranchMergeStartArgs>(
            globalArgs,
            args,
            LoreBranchMergeStart,
            LoreBranchMergeStartAsync
        );
    }

    /**
    * <summary>
    * Switch to a different branch and update the working directory.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_SWITCH_BEGIN` | `lore_branch_switch_begin_event_data_t` | Emitted when branch switch starts |
    * | `LORE_EVENT_BRANCH_SWITCH_END` | `lore_branch_switch_end_event_data_t` | Emitted when branch switch completes successfully |
    * | `LORE_EVENT_REVISION_SYNC_TARGET` | `lore_revision_sync_target_event_data_t` | Emitted with target revision info after resolving the switch target |
    * | `LORE_EVENT_REVISION_SYNC_FILE` | `lore_revision_sync_file_event_data_t` | Emitted for each file modified/added/deleted during switch |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted periodically during file realization |
    * | `LORE_EVENT_REVISION_SYNC_REVISION` | `lore_revision_sync_revision_event_data_t` | Emitted with the resulting revision after switch |
    * | `LORE_EVENT_FILTER_EXCLUDE` | `lore_filter_exclude_event_data_t` | Emitted for each path excluded by view or ignore filters |
    * | `LORE_EVENT_REVISION_RESOLVE` | `lore_revision_resolve_event_data_t` | Emitted when resolving a partial revision reference |
    * </summary>
    */
    public static LoreExecutor<LoreBranchSwitchArgs> BranchSwitch(
        LoreGlobalArgs globalArgs,
        LoreBranchSwitchArgs args
    )
    {
        return new LoreExecutor<LoreBranchSwitchArgs>(
            globalArgs,
            args,
            LoreBranchSwitch,
            LoreBranchSwitchAsync
        );
    }

    /**
    * <summary>
    * Reset the current branch to a specific revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_RESET` | `lore_branch_reset_event_data_t` | Emitted when the branch has been reset to the target revision |
    * </summary>
    */
    public static LoreExecutor<LoreBranchResetArgs> BranchReset(
        LoreGlobalArgs globalArgs,
        LoreBranchResetArgs args
    )
    {
        return new LoreExecutor<LoreBranchResetArgs>(
            globalArgs,
            args,
            LoreBranchReset,
            LoreBranchResetAsync
        );
    }

    /**
    * <summary>
    * Push local branch commits to the remote repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Branch Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_BRANCH_PUSH` | `lore_branch_push_event_data_t` | Emitted when push begins, includes branch name and revision info |
    * | `LORE_EVENT_BRANCH_PUSH_BRANCH_CREATE_BEGIN` | `lore_branch_push_branch_create_begin_event_data_t` | Emitted when creating the remote branch (first push) |
    * | `LORE_EVENT_BRANCH_PUSH_BRANCH_CREATE_END` | `lore_branch_push_branch_create_end_event_data_t` | Emitted when remote branch creation completes |
    * | `LORE_EVENT_BRANCH_PUSH_REVISION_UPDATE_BEGIN` | `lore_branch_push_revision_update_begin_event_data_t` | Emitted when updating a revision on the remote |
    * | `LORE_EVENT_BRANCH_PUSH_REVISION_UPDATE_END` | `lore_branch_push_revision_update_end_event_data_t` | Emitted when a revision update completes |
    * | `LORE_EVENT_BRANCH_PUSH_FRAGMENT_BEGIN` | `lore_branch_push_fragment_begin_event_data_t` | Emitted when uploading fragment data begins |
    * | `LORE_EVENT_BRANCH_PUSH_FRAGMENT_PROGRESS` | `lore_branch_push_fragment_progress_event_data_t` | Emitted periodically during fragment upload |
    * | `LORE_EVENT_BRANCH_PUSH_FRAGMENT_END` | `lore_branch_push_fragment_end_event_data_t` | Emitted when fragment upload completes |
    * | `LORE_EVENT_BRANCH_PUSH_REVISION_PUSH_BEGIN` | `lore_branch_push_revision_push_begin_event_data_t` | Emitted when pushing a revision to the remote begins |
    * | `LORE_EVENT_BRANCH_PUSH_REVISION_PUSH_UPDATE` | `lore_branch_push_revision_push_update_event_data_t` | Emitted with progress updates during revision push |
    * | `LORE_EVENT_BRANCH_PUSH_REVISION_PUSH_END` | `lore_branch_push_revision_push_end_event_data_t` | Emitted when revision push completes |
    * </summary>
    */
    public static LoreExecutor<LoreBranchPushArgs> BranchPush(
        LoreGlobalArgs globalArgs,
        LoreBranchPushArgs args
    )
    {
        return new LoreExecutor<LoreBranchPushArgs>(
            globalArgs,
            args,
            LoreBranchPush,
            LoreBranchPushAsync
        );
    }

    /**
    * <summary>
    * Retrieve branch metadata.
    * </summary>
    */
    public static LoreExecutor<LoreBranchMetadataGetArgs> BranchMetadataGet(
        LoreGlobalArgs globalArgs,
        LoreBranchMetadataGetArgs args
    )
    {
        return new LoreExecutor<LoreBranchMetadataGetArgs>(
            globalArgs,
            args,
            LoreBranchMetadataGet,
            LoreBranchMetadataGetAsync
        );
    }

    /**
    * <summary>
    * Set branch metadata key-value pairs.
    * </summary>
    */
    public static LoreExecutor<LoreBranchMetadataSetArgs> BranchMetadataSet(
        LoreGlobalArgs globalArgs,
        LoreBranchMetadataSetArgs args
    )
    {
        return new LoreExecutor<LoreBranchMetadataSetArgs>(
            globalArgs,
            args,
            LoreBranchMetadataSet,
            LoreBranchMetadataSetAsync
        );
    }

    /**
    * <summary>
    * Clear branch metadata keys.
    * </summary>
    */
    public static LoreExecutor<LoreBranchMetadataClearArgs> BranchMetadataClear(
        LoreGlobalArgs globalArgs,
        LoreBranchMetadataClearArgs args
    )
    {
        return new LoreExecutor<LoreBranchMetadataClearArgs>(
            globalArgs,
            args,
            LoreBranchMetadataClear,
            LoreBranchMetadataClearAsync
        );
    }

    /**
    * <summary>
    * Retrieve metadata for one or more files in the repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_INFO` | `lore_file_info_event_data_t` | Emitted for each file with its metadata (size, hash, staged status, etc.) |
    * </summary>
    */
    public static LoreExecutor<LoreFileInfoArgs> FileInfo(
        LoreGlobalArgs globalArgs,
        LoreFileInfoArgs args
    )
    {
        return new LoreExecutor<LoreFileInfoArgs>(
            globalArgs,
            args,
            LoreFileInfo,
            LoreFileInfoAsync
        );
    }

    /**
    * <summary>
    * Show which files differ between two revisions.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_DIFF` | `lore_file_diff_event_data_t` | Emitted for each file that differs between the two revisions |
    * </summary>
    */
    public static LoreExecutor<LoreFileDiffArgs> FileDiff(
        LoreGlobalArgs globalArgs,
        LoreFileDiffArgs args
    )
    {
        return new LoreExecutor<LoreFileDiffArgs>(
            globalArgs,
            args,
            LoreFileDiff,
            LoreFileDiffAsync
        );
    }

    /**
    * <summary>
    * Compute the hash of a local file for comparison with repository content.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_HASH` | `lore_file_hash_event_data_t` | Emitted with the computed hash and size of the specified file |
    * </summary>
    */
    public static LoreExecutor<LoreFileHashArgs> FileHash(
        LoreGlobalArgs globalArgs,
        LoreFileHashArgs args
    )
    {
        return new LoreExecutor<LoreFileHashArgs>(
            globalArgs,
            args,
            LoreFileHash,
            LoreFileHashAsync
        );
    }

    /**
    * <summary>
    * Retrieve the revision history for a specific file.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_HISTORY` | `lore_file_history_event_data_t` | Emitted for each revision in which the file was modified |
    * </summary>
    */
    public static LoreExecutor<LoreFileHistoryArgs> FileHistory(
        LoreGlobalArgs globalArgs,
        LoreFileHistoryArgs args
    )
    {
        return new LoreExecutor<LoreFileHistoryArgs>(
            globalArgs,
            args,
            LoreFileHistory,
            LoreFileHistoryAsync
        );
    }

    /**
    * <summary>
    * Clear all metadata from a file.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_METADATA_CLEAR_FILE` | `lore_metadata_clear_file_event_data_t` | Emitted when metadata has been cleared for the file |
    * </summary>
    */
    public static LoreExecutor<LoreFileMetadataClearArgs> FileMetadataClear(
        LoreGlobalArgs globalArgs,
        LoreFileMetadataClearArgs args
    )
    {
        return new LoreExecutor<LoreFileMetadataClearArgs>(
            globalArgs,
            args,
            LoreFileMetadataClear,
            LoreFileMetadataClearAsync
        );
    }

    /**
    * <summary>
    * Get a specific metadata key/value pair from a file.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for the requested metadata key/value pair |
    * </summary>
    */
    public static LoreExecutor<LoreFileMetadataGetArgs> FileMetadataGet(
        LoreGlobalArgs globalArgs,
        LoreFileMetadataGetArgs args
    )
    {
        return new LoreExecutor<LoreFileMetadataGetArgs>(
            globalArgs,
            args,
            LoreFileMetadataGet,
            LoreFileMetadataGetAsync
        );
    }

    /**
    * <summary>
    * List all metadata key/value pairs associated with a file.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for each metadata key/value pair associated with the file |
    * </summary>
    */
    public static LoreExecutor<LoreFileMetadataListArgs> FileMetadataList(
        LoreGlobalArgs globalArgs,
        LoreFileMetadataListArgs args
    )
    {
        return new LoreExecutor<LoreFileMetadataListArgs>(
            globalArgs,
            args,
            LoreFileMetadataList,
            LoreFileMetadataListAsync
        );
    }

    /**
    * <summary>
    * Set a metadata key/value pair on a file.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreFileMetadataSetArgs> FileMetadataSet(
        LoreGlobalArgs globalArgs,
        LoreFileMetadataSetArgs args
    )
    {
        return new LoreExecutor<LoreFileMetadataSetArgs>(
            globalArgs,
            args,
            LoreFileMetadataSet,
            LoreFileMetadataSetAsync
        );
    }

    /**
    * <summary>
    * Reset files to the state recorded in the current or target revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_RESET_BEGIN` | `lore_file_reset_begin_event_data_t` | Emitted when reset starts, includes path count |
    * | `LORE_EVENT_FILE_RESET_PROGRESS` | `lore_file_reset_progress_event_data_t` | Emitted periodically during file reset with progress counts |
    * | `LORE_EVENT_FILE_RESET_END` | `lore_file_reset_end_event_data_t` | Emitted when reset completes |
    * | `LORE_EVENT_FILE_RESET_FILE` | `lore_file_reset_file_event_data_t` | Emitted for each file that was reset |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during file realization |
    * | `LORE_EVENT_REVISION_SYNC_FILE` | `lore_revision_sync_file_event_data_t` | Emitted for each file materialized |
    * | `LORE_EVENT_FILTER_EXCLUDE` | `lore_filter_exclude_event_data_t` | Emitted for each path excluded by filters |
    * </summary>
    */
    public static LoreExecutor<LoreFileResetArgs> FileReset(
        LoreGlobalArgs globalArgs,
        LoreFileResetArgs args
    )
    {
        return new LoreExecutor<LoreFileResetArgs>(
            globalArgs,
            args,
            LoreFileReset,
            LoreFileResetAsync
        );
    }

    /**
    * <summary>
    * Reset files to their state at the last merged revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_RESET_BEGIN` | `lore_file_reset_begin_event_data_t` | Emitted when reset starts |
    * | `LORE_EVENT_FILE_RESET_PROGRESS` | `lore_file_reset_progress_event_data_t` | Emitted periodically during file reset |
    * | `LORE_EVENT_FILE_RESET_END` | `lore_file_reset_end_event_data_t` | Emitted when reset completes |
    * | `LORE_EVENT_FILE_RESET_FILE` | `lore_file_reset_file_event_data_t` | Emitted for each file that was reset |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during file realization |
    * | `LORE_EVENT_REVISION_SYNC_FILE` | `lore_revision_sync_file_event_data_t` | Emitted for each file materialized |
    * </summary>
    */
    public static LoreExecutor<LoreFileResetToLastMergedArgs> FileResetToLastMerged(
        LoreGlobalArgs globalArgs,
        LoreFileResetToLastMergedArgs args
    )
    {
        return new LoreExecutor<LoreFileResetToLastMergedArgs>(
            globalArgs,
            args,
            LoreFileResetToLastMerged,
            LoreFileResetToLastMergedAsync
        );
    }

    /**
    * <summary>
    * Stage files for the next commit.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_STAGE_BEGIN` | `lore_file_stage_begin_event_data_t` | Emitted when staging begins, includes path count |
    * | `LORE_EVENT_FILE_STAGE_PROGRESS` | `lore_file_stage_progress_event_data_t` | Emitted periodically during staging with file counts |
    * | `LORE_EVENT_FILE_STAGE_END` | `lore_file_stage_end_event_data_t` | Emitted when staging completes |
    * | `LORE_EVENT_FILE_STAGE_REVISION` | `lore_file_stage_revision_event_data_t` | Emitted with the resulting staged revision |
    * | `LORE_EVENT_FILE_STAGE_FILE` | `lore_file_stage_file_event_data_t` | Emitted for each file staged or staged for deletion |
    * | `LORE_EVENT_FILTER_EXCLUDE` | `lore_filter_exclude_event_data_t` | Emitted for each path excluded by filters |
    * </summary>
    */
    public static LoreExecutor<LoreFileStageArgs> FileStage(
        LoreGlobalArgs globalArgs,
        LoreFileStageArgs args
    )
    {
        return new LoreExecutor<LoreFileStageArgs>(
            globalArgs,
            args,
            LoreFileStage,
            LoreFileStageAsync
        );
    }

    /**
    * <summary>
    * Stage files for a merge commit, recording resolved merge content.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_STAGE_BEGIN` | `lore_file_stage_begin_event_data_t` | Emitted when merge-staging begins |
    * | `LORE_EVENT_FILE_STAGE_PROGRESS` | `lore_file_stage_progress_event_data_t` | Emitted periodically during merge-staging |
    * | `LORE_EVENT_FILE_STAGE_REVISION` | `lore_file_stage_revision_event_data_t` | Emitted with the resulting staged revision |
    * | `LORE_EVENT_FILE_STAGE_FILE` | `lore_file_stage_file_event_data_t` | Emitted for each file staged |
    * </summary>
    */
    public static LoreExecutor<LoreFileStageMergeArgs> FileStageMerge(
        LoreGlobalArgs globalArgs,
        LoreFileStageMergeArgs args
    )
    {
        return new LoreExecutor<LoreFileStageMergeArgs>(
            globalArgs,
            args,
            LoreFileStageMerge,
            LoreFileStageMergeAsync
        );
    }

    /**
    * <summary>
    * Stage a file move (rename) operation for commit.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_STAGE_BEGIN` | `lore_file_stage_begin_event_data_t` | Emitted when move staging begins |
    * | `LORE_EVENT_FILE_STAGE_END` | `lore_file_stage_end_event_data_t` | Emitted when move staging completes |
    * | `LORE_EVENT_FILE_STAGE_REVISION` | `lore_file_stage_revision_event_data_t` | Emitted with the resulting staged revision |
    * | `LORE_EVENT_FILE_STAGE_FILE` | `lore_file_stage_file_event_data_t` | Emitted for each file staged (deletion of original and new path) |
    * </summary>
    */
    public static LoreExecutor<LoreFileStageMoveArgs> FileStageMove(
        LoreGlobalArgs globalArgs,
        LoreFileStageMoveArgs args
    )
    {
        return new LoreExecutor<LoreFileStageMoveArgs>(
            globalArgs,
            args,
            LoreFileStageMove,
            LoreFileStageMoveAsync
        );
    }

    /**
    * <summary>
    * Mark files as dirty in the staged state without staging their content.
    *
    * Action is determined by checking filesystem existence and current revision state
    * (modify, add, delete, or revert-add). Respects ignore and view filters.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_PATH_IGNORE` | `lore_path_ignore_event_data_t` | Emitted for each input path that could not be resolved to a repository-relative path |
    * | `LORE_EVENT_FILTER_EXCLUDE` | `lore_filter_exclude_event_data_t` | Emitted for each path excluded by view or ignore filters |
    * </summary>
    */
    public static LoreExecutor<LoreFileDirtyArgs> FileDirty(
        LoreGlobalArgs globalArgs,
        LoreFileDirtyArgs args
    )
    {
        return new LoreExecutor<LoreFileDirtyArgs>(
            globalArgs,
            args,
            LoreFileDirty,
            LoreFileDirtyAsync
        );
    }

    /**
    * <summary>
    * Mark a file as dirty-moved from one path to another in the staged state.
    *
    * Updates the source node's parent/name and flags it with `DirtyMove`, propagating
    * `Dirty` to both the old and new parent directories. For directories, the move
    * is propagated recursively to children. No filesystem access is performed.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreFileDirtyMoveArgs> FileDirtyMove(
        LoreGlobalArgs globalArgs,
        LoreFileDirtyMoveArgs args
    )
    {
        return new LoreExecutor<LoreFileDirtyMoveArgs>(
            globalArgs,
            args,
            LoreFileDirtyMove,
            LoreFileDirtyMoveAsync
        );
    }

    /**
    * <summary>
    * Mark a file as dirty-copied from one path to another in the staged state.
    *
    * Creates a new destination node flagged `DirtyCopy`; the source node is unchanged.
    * No filesystem access is performed.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreFileDirtyCopyArgs> FileDirtyCopy(
        LoreGlobalArgs globalArgs,
        LoreFileDirtyCopyArgs args
    )
    {
        return new LoreExecutor<LoreFileDirtyCopyArgs>(
            globalArgs,
            args,
            LoreFileDirtyCopy,
            LoreFileDirtyCopyAsync
        );
    }

    /**
    * <summary>
    * Remove files from the staging area without discarding local changes.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_UNSTAGE_BEGIN` | `lore_file_unstage_begin_event_data_t` | Emitted when unstage begins, includes path count |
    * | `LORE_EVENT_FILE_UNSTAGE_PROGRESS` | `lore_file_unstage_progress_event_data_t` | Emitted periodically during unstaging |
    * | `LORE_EVENT_FILE_UNSTAGE_END` | `lore_file_unstage_end_event_data_t` | Emitted when unstaging completes |
    * | `LORE_EVENT_FILE_UNSTAGE_REVISION` | `lore_file_unstage_revision_event_data_t` | Emitted with the resulting staged revision |
    * | `LORE_EVENT_FILE_UNSTAGE_FILE` | `lore_file_unstage_file_event_data_t` | Emitted for each file that was unstaged |
    * </summary>
    */
    public static LoreExecutor<LoreFileUnstageArgs> FileUnstage(
        LoreGlobalArgs globalArgs,
        LoreFileUnstageArgs args
    )
    {
        return new LoreExecutor<LoreFileUnstageArgs>(
            globalArgs,
            args,
            LoreFileUnstage,
            LoreFileUnstageAsync
        );
    }

    /**
    * <summary>
    * Write binary content to a file in the repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_WRITE` | `lore_file_write_event_data_t` | Emitted when the file has been successfully written to the repository |
    * </summary>
    */
    public static LoreExecutor<LoreFileWriteArgs> FileWrite(
        LoreGlobalArgs globalArgs,
        LoreFileWriteArgs args
    )
    {
        return new LoreExecutor<LoreFileWriteArgs>(
            globalArgs,
            args,
            LoreFileWrite,
            LoreFileWriteAsync
        );
    }

    /**
    * <summary>
    * Permanently remove a file and all its history from the repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_OBLITERATE` | `lore_file_obliterate_event_data_t` | Emitted for each file permanently removed from repository history |
    * </summary>
    */
    public static LoreExecutor<LoreFileObliterateArgs> FileObliterate(
        LoreGlobalArgs globalArgs,
        LoreFileObliterateArgs args
    )
    {
        return new LoreExecutor<LoreFileObliterateArgs>(
            globalArgs,
            args,
            LoreFileObliterate,
            LoreFileObliterateAsync
        );
    }

    /**
    * <summary>
    * Retrieve the binary content of a file at a specific revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## File Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_DUMP` | `lore_file_dump_event_data_t` | Emitted with binary content of the requested file |
    * </summary>
    */
    public static LoreExecutor<LoreFileDumpArgs> FileDump(
        LoreGlobalArgs globalArgs,
        LoreFileDumpArgs args
    )
    {
        return new LoreExecutor<LoreFileDumpArgs>(
            globalArgs,
            args,
            LoreFileDump,
            LoreFileDumpAsync
        );
    }

    /**
    * <summary>
    * Adds dependency relationships between files.
    *
    * # Events
    *
    * ## Standard Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Dependency Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_DEPENDENCY_ADD_BEGIN` | `lore_file_dependency_add_begin_event_data_t` | Start of operation |
    * | `LORE_EVENT_FILE_DEPENDENCY_ADD_ENTRY` | `lore_file_dependency_add_entry_event_data_t` | Each dependency added |
    * | `LORE_EVENT_FILE_DEPENDENCY_ADD_END` | `lore_file_dependency_add_end_event_data_t` | Operation complete |
    * </summary>
    */
    public static LoreExecutor<LoreFileDependencyAddArgs> FileDependencyAdd(
        LoreGlobalArgs globalArgs,
        LoreFileDependencyAddArgs args
    )
    {
        return new LoreExecutor<LoreFileDependencyAddArgs>(
            globalArgs,
            args,
            LoreFileDependencyAdd,
            LoreFileDependencyAddAsync
        );
    }

    /**
    * <summary>
    * Removes dependency relationships between files.
    *
    * # Events
    *
    * ## Standard Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Dependency Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_DEPENDENCY_REMOVE_BEGIN` | `lore_file_dependency_remove_begin_event_data_t` | Start of operation |
    * | `LORE_EVENT_FILE_DEPENDENCY_REMOVE_ENTRY` | `lore_file_dependency_remove_entry_event_data_t` | Each dependency removed |
    * | `LORE_EVENT_FILE_DEPENDENCY_REMOVE_END` | `lore_file_dependency_remove_end_event_data_t` | Operation complete |
    * </summary>
    */
    public static LoreExecutor<LoreFileDependencyRemoveArgs> FileDependencyRemove(
        LoreGlobalArgs globalArgs,
        LoreFileDependencyRemoveArgs args
    )
    {
        return new LoreExecutor<LoreFileDependencyRemoveArgs>(
            globalArgs,
            args,
            LoreFileDependencyRemove,
            LoreFileDependencyRemoveAsync
        );
    }

    /**
    * <summary>
    * Queries dependency information for files.
    *
    * # Events
    *
    * ## Standard Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Dependency Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_FILE_DEPENDENCY_LIST_BEGIN` | `lore_file_dependency_list_begin_event_data_t` | Start of listing |
    * | `LORE_EVENT_FILE_DEPENDENCY_LIST_FILE` | `lore_file_dependency_list_file_event_data_t` | Start of entries for one file |
    * | `LORE_EVENT_FILE_DEPENDENCY_LIST_ENTRY` | `lore_file_dependency_list_entry_event_data_t` | One dependency entry |
    * | `LORE_EVENT_FILE_DEPENDENCY_LIST_FILE_END` | `lore_file_dependency_list_file_end_event_data_t` | End of entries for one file |
    * | `LORE_EVENT_FILE_DEPENDENCY_LIST_END` | `lore_file_dependency_list_end_event_data_t` | End of listing |
    * </summary>
    */
    public static LoreExecutor<LoreFileDependencyListArgs> FileDependencyList(
        LoreGlobalArgs globalArgs,
        LoreFileDependencyListArgs args
    )
    {
        return new LoreExecutor<LoreFileDependencyListArgs>(
            globalArgs,
            args,
            LoreFileDependencyList,
            LoreFileDependencyListAsync
        );
    }

    /**
    * <summary>
    * Acquire exclusive locks on one or more files in the repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Lock Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOCK_FILE_ACQUIRE` | `lore_lock_file_acquire_event_data_t` | Emitted for each file for which a lock was successfully acquired |
    * | `LORE_EVENT_LOCK_FILE_ACQUIRE_IGNORE` | `lore_lock_file_acquire_ignore_event_data_t` | Emitted for each file for which a lock was ignored (already owned) |
    * </summary>
    */
    public static LoreExecutor<LoreLockFileAcquireArgs> LockFileAcquire(
        LoreGlobalArgs globalArgs,
        LoreLockFileAcquireArgs args
    )
    {
        return new LoreExecutor<LoreLockFileAcquireArgs>(
            globalArgs,
            args,
            LoreLockFileAcquire,
            LoreLockFileAcquireAsync
        );
    }

    /**
    * <summary>
    * Get the lock status of files in the repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Lock Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOCK_FILE_STATUS_BEGIN` | `lore_lock_file_status_begin_event_data_t` | Emitted before lock status results begin streaming |
    * | `LORE_EVENT_LOCK_FILE_STATUS` | `lore_lock_file_status_event_data_t` | Emitted for each locked file with owner and lock details |
    * </summary>
    */
    public static LoreExecutor<LoreLockFileStatusArgs> LockFileStatus(
        LoreGlobalArgs globalArgs,
        LoreLockFileStatusArgs args
    )
    {
        return new LoreExecutor<LoreLockFileStatusArgs>(
            globalArgs,
            args,
            LoreLockFileStatus,
            LoreLockFileStatusAsync
        );
    }

    /**
    * <summary>
    * Query which files are currently locked, optionally filtered by user or path.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Lock Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOCK_FILE_QUERY_BEGIN` | `lore_lock_file_query_begin_event_data_t` | Emitted before query results begin streaming |
    * | `LORE_EVENT_LOCK_FILE_QUERY` | `lore_lock_file_query_event_data_t` | Emitted for each file matching the query |
    * </summary>
    */
    public static LoreExecutor<LoreLockFileQueryArgs> LockFileQuery(
        LoreGlobalArgs globalArgs,
        LoreLockFileQueryArgs args
    )
    {
        return new LoreExecutor<LoreLockFileQueryArgs>(
            globalArgs,
            args,
            LoreLockFileQuery,
            LoreLockFileQueryAsync
        );
    }

    /**
    * <summary>
    * Release file locks previously acquired by this client.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Lock Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOCK_FILE_RELEASE` | `lore_lock_file_release_event_data_t` | Emitted for each file lock successfully released |
    * | `LORE_EVENT_LOCK_FILE_RELEASE_NOT_FOUND` | `lore_lock_file_release_not_found_event_data_t` | Emitted for each file whose lock was not found |
    * </summary>
    */
    public static LoreExecutor<LoreLockFileReleaseArgs> LockFileRelease(
        LoreGlobalArgs globalArgs,
        LoreLockFileReleaseArgs args
    )
    {
        return new LoreExecutor<LoreLockFileReleaseArgs>(
            globalArgs,
            args,
            LoreLockFileRelease,
            LoreLockFileReleaseAsync
        );
    }

    /**
    * <summary>
    * Add a link to another repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Link Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REPOSITORY_CLONE_BEGIN` | `lore_repository_clone_begin_event_data_t` | Emitted when cloning a linked repository begins |
    * | `LORE_EVENT_REPOSITORY_CLONE_END` | `lore_repository_clone_end_event_data_t` | Emitted when cloning a linked repository completes |
    * | `LORE_EVENT_LINK_CHANGE` | `lore_link_change_event_data_t` | Emitted when the link has been added and saved |
    * </summary>
    */
    public static LoreExecutor<LoreLinkAddArgs> LinkAdd(
        LoreGlobalArgs globalArgs,
        LoreLinkAddArgs args
    )
    {
        return new LoreExecutor<LoreLinkAddArgs>(globalArgs, args, LoreLinkAdd, LoreLinkAddAsync);
    }

    /**
    * <summary>
    * Remove a link to another repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Link Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LINK_CHANGE` | `lore_link_change_event_data_t` | Emitted when the link has been removed |
    * </summary>
    */
    public static LoreExecutor<LoreLinkRemoveArgs> LinkRemove(
        LoreGlobalArgs globalArgs,
        LoreLinkRemoveArgs args
    )
    {
        return new LoreExecutor<LoreLinkRemoveArgs>(
            globalArgs,
            args,
            LoreLinkRemove,
            LoreLinkRemoveAsync
        );
    }

    /**
    * <summary>
    * List all repository links configured in the current repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Link Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LINK_ENTRY` | `lore_link_entry_event_data_t` | Emitted for each linked repository |
    * </summary>
    */
    public static LoreExecutor<LoreLinkListArgs> LinkList(
        LoreGlobalArgs globalArgs,
        LoreLinkListArgs args
    )
    {
        return new LoreExecutor<LoreLinkListArgs>(
            globalArgs,
            args,
            LoreLinkList,
            LoreLinkListAsync
        );
    }

    /**
    * <summary>
    * Update properties of an existing repository link.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Link Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LINK_CHANGE` | `lore_link_change_event_data_t` | Emitted when a link property is updated or finalized |
    * </summary>
    */
    public static LoreExecutor<LoreLinkUpdateArgs> LinkUpdate(
        LoreGlobalArgs globalArgs,
        LoreLinkUpdateArgs args
    )
    {
        return new LoreExecutor<LoreLinkUpdateArgs>(
            globalArgs,
            args,
            LoreLinkUpdate,
            LoreLinkUpdateAsync
        );
    }

    /**
    * <summary>
    * Clone a remote repository to a local path.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Repository Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REPOSITORY_CLONE_BEGIN` | `lore_repository_clone_begin_event_data_t` | Emitted when clone begins, includes remote URL and target path |
    * | `LORE_EVENT_REPOSITORY_CLONE_PROGRESS` | `lore_repository_clone_progress_event_data_t` | Emitted periodically during clone with progress data |
    * | `LORE_EVENT_REPOSITORY_CLONE_END` | `lore_repository_clone_end_event_data_t` | Emitted when clone completes successfully |
    * | `LORE_EVENT_REVISION_SYNC_TARGET` | `lore_revision_sync_target_event_data_t` | Emitted after resolving the target revision to sync during clone |
    * | `LORE_EVENT_REVISION_SYNC_FILE` | `lore_revision_sync_file_event_data_t` | Emitted for each file written during initial sync |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted periodically during initial file sync |
    * | `LORE_EVENT_REVISION_SYNC_REVISION` | `lore_revision_sync_revision_event_data_t` | Emitted with the resulting revision |
    * | `LORE_EVENT_FILTER_EXCLUDE` | `lore_filter_exclude_event_data_t` | Emitted for each path excluded by view filters |
    * | `LORE_EVENT_FRAGMENT_WRITE` | `lore_fragment_write_event_data_t` | Emitted for each fragment written to the local store |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryCloneArgs> RepositoryClone(
        LoreGlobalArgs globalArgs,
        LoreRepositoryCloneArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryCloneArgs>(
            globalArgs,
            args,
            LoreRepositoryClone,
            LoreRepositoryCloneAsync
        );
    }

    /**
    * <summary>
    * Retrieve metadata about the current repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Repository Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REPOSITORY_DATA` | `lore_repository_data_event_data_t` | Emitted with repository metadata (name, URL, branch info, etc.) |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryInfoArgs> RepositoryInfo(
        LoreGlobalArgs globalArgs,
        LoreRepositoryInfoArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryInfoArgs>(
            globalArgs,
            args,
            LoreRepositoryInfo,
            LoreRepositoryInfoAsync
        );
    }

    /**
    * <summary>
    * Dump the internal state of the repository for diagnostic purposes.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Repository Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REPOSITORY_DUMP_BEGIN` | `lore_repository_dump_begin_event_data_t` | Emitted before dump output begins |
    * | `LORE_EVENT_REPOSITORY_DUMP_END` | `lore_repository_dump_end_event_data_t` | Emitted when dump completes |
    * | `LORE_EVENT_REPOSITORY_STATE_DUMP` | `lore_repository_state_dump_event_data_t` | Emitted with repository state summary |
    * | `LORE_EVENT_REPOSITORY_STATE_DUMP_NODE` | `lore_repository_state_dump_node_event_data_t` | Emitted for each node in the state tree |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryDumpArgs> RepositoryDump(
        LoreGlobalArgs globalArgs,
        LoreRepositoryDumpArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryDumpArgs>(
            globalArgs,
            args,
            LoreRepositoryDump,
            LoreRepositoryDumpAsync
        );
    }

    /**
    * <summary>
    * Create a new Lore repository on the remote server.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Repository Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REPOSITORY_CREATE` | `lore_repository_create_event_data_t` | Emitted when the repository has been successfully created |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryCreateArgs> RepositoryCreate(
        LoreGlobalArgs globalArgs,
        LoreRepositoryCreateArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryCreateArgs>(
            globalArgs,
            args,
            LoreRepositoryCreate,
            LoreRepositoryCreateAsync
        );
    }

    /**
    * <summary>
    * Flush pending repository state to persistent storage.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryFlushArgs> RepositoryFlush(
        LoreGlobalArgs globalArgs,
        LoreRepositoryFlushArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryFlushArgs>(
            globalArgs,
            args,
            LoreRepositoryFlush,
            LoreRepositoryFlushAsync
        );
    }

    /**
    * <summary>
    * Run garbage collection to reclaim unreferenced storage in the repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryGcArgs> RepositoryGc(
        LoreGlobalArgs globalArgs,
        LoreRepositoryGcArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryGcArgs>(
            globalArgs,
            args,
            LoreRepositoryGc,
            LoreRepositoryGcAsync
        );
    }

    /**
    * <summary>
    * Release all cached store references for the given repository path.
    *
    * Frees in-memory store data and releases file-backed store cache entries.
    * Any active repository contexts for this path remain valid, but once they
    * are dropped the stores will be freed. Subsequent opens will create fresh stores.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryReleaseArgs> RepositoryRelease(
        LoreGlobalArgs globalArgs,
        LoreRepositoryReleaseArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryReleaseArgs>(
            globalArgs,
            args,
            LoreRepositoryRelease,
            LoreRepositoryReleaseAsync
        );
    }

    /**
    * <summary>
    * Add a new layer to the repository configuration.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Layer Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LAYER_ADD` | `lore_layer_add_event_data_t` | Emitted when a layer has been successfully added |
    * </summary>
    */
    public static LoreExecutor<LoreLayerAddArgs> LayerAdd(
        LoreGlobalArgs globalArgs,
        LoreLayerAddArgs args
    )
    {
        return new LoreExecutor<LoreLayerAddArgs>(
            globalArgs,
            args,
            LoreLayerAdd,
            LoreLayerAddAsync
        );
    }

    /**
    * <summary>
    * Remove a layer from the repository configuration.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreLayerRemoveArgs> LayerRemove(
        LoreGlobalArgs globalArgs,
        LoreLayerRemoveArgs args
    )
    {
        return new LoreExecutor<LoreLayerRemoveArgs>(
            globalArgs,
            args,
            LoreLayerRemove,
            LoreLayerRemoveAsync
        );
    }

    /**
    * <summary>
    * List all layers configured in the repository.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Layer Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LAYER_ENTRY` | `lore_layer_entry_event_data_t` | Emitted for each layer configured in the repository |
    * </summary>
    */
    public static LoreExecutor<LoreLayerListArgs> LayerList(
        LoreGlobalArgs globalArgs,
        LoreLayerListArgs args
    )
    {
        return new LoreExecutor<LoreLayerListArgs>(
            globalArgs,
            args,
            LoreLayerList,
            LoreLayerListAsync
        );
    }

    /**
    * <summary>
    * List all repositories available on the remote server.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Repository Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REPOSITORY_LIST_ENTRY` | `lore_repository_list_entry_event_data_t` | Emitted for each repository found |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryListArgs> RepositoryList(
        LoreGlobalArgs globalArgs,
        LoreRepositoryListArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryListArgs>(
            globalArgs,
            args,
            LoreRepositoryList,
            LoreRepositoryListAsync
        );
    }

    /**
    * <summary>
    * Show the working directory status, including staged, dirty, and conflicted files.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Repository Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REPOSITORY_STATUS_REVISION` | `lore_repository_status_revision_event_data_t` | Emitted with current and staged revision info |
    * | `LORE_EVENT_REPOSITORY_STATUS_FILE` | `lore_repository_status_file_event_data_t` | Emitted for each file with pending changes, conflict status, or untracked status |
    * | `LORE_EVENT_PATH_IGNORE` | `lore_path_ignore_event_data_t` | Emitted for each path excluded by ignore rules |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryStatusArgs> RepositoryStatus(
        LoreGlobalArgs globalArgs,
        LoreRepositoryStatusArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryStatusArgs>(
            globalArgs,
            args,
            LoreRepositoryStatus,
            LoreRepositoryStatusAsync
        );
    }

    /**
    * <summary>
    * Query the repository's immutable fragment store.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Repository Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REPOSITORY_STORE_IMMUTABLE_QUERY` | `lore_repository_store_immutable_query_event_data_t` | Emitted for each fragment entry found in the immutable store |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryStoreImmutableQueryArgs> RepositoryStoreImmutableQuery(
        LoreGlobalArgs globalArgs,
        LoreRepositoryStoreImmutableQueryArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryStoreImmutableQueryArgs>(
            globalArgs,
            args,
            LoreRepositoryStoreImmutableQuery,
            LoreRepositoryStoreImmutableQueryAsync
        );
    }

    /**
    * <summary>
    * Verify the integrity of the repository's stored fragments.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Repository Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REPOSITORY_VERIFY_STATE_BEGIN` | `lore_repository_verify_state_begin_event_data_t` | Emitted when verify begins |
    * | `LORE_EVENT_REPOSITORY_VERIFY_STATE_END` | `lore_repository_verify_state_end_event_data_t` | Emitted when verify completes (success or with errors) |
    * | `LORE_EVENT_REPOSITORY_VERIFY_FRAGMENT` | `lore_repository_verify_fragment_event_data_t` | Emitted for each fragment verified in the local store |
    * | `LORE_EVENT_REPOSITORY_VERIFY_FRAGMENT_REMOTE` | `lore_repository_verify_fragment_remote_event_data_t` | Emitted for each fragment verified against the remote store |
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryVerifyStateArgs> RepositoryVerifyState(
        LoreGlobalArgs globalArgs,
        LoreRepositoryVerifyStateArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryVerifyStateArgs>(
            globalArgs,
            args,
            LoreRepositoryVerifyState,
            LoreRepositoryVerifyStateAsync
        );
    }

    /**
    * <summary>
    * Commit staged files to create a new revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revision Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVISION_COMMIT_BEGIN` | `lore_revision_commit_begin_event_data_t` | Emitted when commit begins fragmenting files |
    * | `LORE_EVENT_REVISION_COMMIT_PROGRESS` | `lore_revision_commit_progress_event_data_t` | Emitted periodically during commit with file processing counts |
    * | `LORE_EVENT_REVISION_COMMIT_END` | `lore_revision_commit_end_event_data_t` | Emitted when commit file processing completes |
    * | `LORE_EVENT_REVISION_COMMIT_REVISION` | `lore_revision_commit_revision_event_data_t` | Emitted with the committed revision details (hash, branch, parents) |
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for each metadata entry of the committed revision |
    * | `LORE_EVENT_FRAGMENT_WRITE` | `lore_fragment_write_event_data_t` | Emitted for each fragment written or deduplicated |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionCommitArgs> RevisionCommit(
        LoreGlobalArgs globalArgs,
        LoreRevisionCommitArgs args
    )
    {
        return new LoreExecutor<LoreRevisionCommitArgs>(
            globalArgs,
            args,
            LoreRevisionCommit,
            LoreRevisionCommitAsync
        );
    }

    /**
    * <summary>
    * Amend the most recent revision with updated metadata.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revision Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVISION_COMMIT_REVISION` | `lore_revision_commit_revision_event_data_t` | Emitted with the amended revision details |
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for each metadata entry of the amended revision |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionAmendArgs> RevisionAmend(
        LoreGlobalArgs globalArgs,
        LoreRevisionAmendArgs args
    )
    {
        return new LoreExecutor<LoreRevisionAmendArgs>(
            globalArgs,
            args,
            LoreRevisionAmend,
            LoreRevisionAmendAsync
        );
    }

    /**
    * <summary>
    * Retrieve metadata and delta information about a specific revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revision Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVISION_INFO` | `lore_revision_info_event_data_t` | Emitted with revision metadata (hash, branch, parents, file count, etc.) |
    * | `LORE_EVENT_REVISION_INFO_DELTA` | `lore_revision_info_delta_event_data_t` | Emitted with delta information between revision and its parent (when delta=true) |
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for each metadata key/value of the revision (when metadata=true) |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionInfoArgs> RevisionInfo(
        LoreGlobalArgs globalArgs,
        LoreRevisionInfoArgs args
    )
    {
        return new LoreExecutor<LoreRevisionInfoArgs>(
            globalArgs,
            args,
            LoreRevisionInfo,
            LoreRevisionInfoAsync
        );
    }

    /**
    * <summary>
    * Show files that differ between two revisions.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revision Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVISION_DIFF_FILE` | `lore_revision_diff_file_event_data_t` | Emitted for each file that differs between the two revisions |
    * | `LORE_EVENT_REVISION_RESOLVE` | `lore_revision_resolve_event_data_t` | Emitted when resolving a partial or numbered revision reference |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionDiffArgs> RevisionDiff(
        LoreGlobalArgs globalArgs,
        LoreRevisionDiffArgs args
    )
    {
        return new LoreExecutor<LoreRevisionDiffArgs>(
            globalArgs,
            args,
            LoreRevisionDiff,
            LoreRevisionDiffAsync
        );
    }

    /**
    * <summary>
    * Find a revision by metadata or revision number.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revision Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVISION_FIND` | `lore_revision_find_event_data_t` | Emitted when a matching revision is found (exact or partial match) |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionFindArgs> RevisionFind(
        LoreGlobalArgs globalArgs,
        LoreRevisionFindArgs args
    )
    {
        return new LoreExecutor<LoreRevisionFindArgs>(
            globalArgs,
            args,
            LoreRevisionFind,
            LoreRevisionFindAsync
        );
    }

    /**
    * <summary>
    * Retrieve the commit history of the current branch.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revision Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVISION_HISTORY` | `lore_revision_history_event_data_t` | Emitted once with summary info before entries stream |
    * | `LORE_EVENT_REVISION_HISTORY_ENTRY` | `lore_revision_history_entry_event_data_t` | Emitted for each revision in the history |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionHistoryArgs> RevisionHistory(
        LoreGlobalArgs globalArgs,
        LoreRevisionHistoryArgs args
    )
    {
        return new LoreExecutor<LoreRevisionHistoryArgs>(
            globalArgs,
            args,
            LoreRevisionHistory,
            LoreRevisionHistoryAsync
        );
    }

    /**
    * <summary>
    * Restore the working directory to a previously committed revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revision Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVISION_RESTORE_FILE_BEGIN` | `lore_revision_restore_file_begin_event_data_t` | Emitted when restore starts processing files |
    * | `LORE_EVENT_REVISION_RESTORE_FILE` | `lore_revision_restore_file_event_data_t` | Emitted for each file being restored |
    * | `LORE_EVENT_REVISION_RESTORE_FILE_END` | `lore_revision_restore_file_end_event_data_t` | Emitted when file processing completes |
    * | `LORE_EVENT_REVISION_RESTORE_FRAGMENT_BEGIN` | `lore_revision_restore_fragment_begin_event_data_t` | Emitted when fragment download begins for a file |
    * | `LORE_EVENT_REVISION_RESTORE_FRAGMENT_PROGRESS` | `lore_revision_restore_fragment_progress_event_data_t` | Emitted periodically during fragment download |
    * | `LORE_EVENT_REVISION_RESTORE_FRAGMENT_END` | `lore_revision_restore_fragment_end_event_data_t` | Emitted when fragment download completes |
    * | `LORE_EVENT_REVISION_RESTORE_REVISION` | `lore_revision_restore_revision_event_data_t` | Emitted with the restored revision details |
    * | `LORE_EVENT_REVISION_RESTORE_SYNC_BEGIN` | `lore_revision_restore_sync_begin_event_data_t` | Emitted when starting to apply the changes on the target state |
    * | `LORE_EVENT_REVISION_RESTORE_SYNC_END` | `lore_revision_restore_sync_end_event_data_t` | Emitted after applying the changes on the target state is complete |
    * | `LORE_EVENT_REVISION_COMMIT_BEGIN` | `lore_revision_commit_begin_event_data_t` | Emitted when auto-commit of restored revision starts |
    * | `LORE_EVENT_REVISION_COMMIT_PROGRESS` | `lore_revision_commit_progress_event_data_t` | Emitted during auto-commit |
    * | `LORE_EVENT_REVISION_COMMIT_END` | `lore_revision_commit_end_event_data_t` | Emitted when auto-commit completes |
    * | `LORE_EVENT_REVISION_COMMIT_REVISION` | `lore_revision_commit_revision_event_data_t` | Emitted with the committed restored revision |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during changes realization |
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for metadata of the restored revision |
    * | `LORE_EVENT_FRAGMENT_WRITE` | `lore_fragment_write_event_data_t` | Emitted for fragments written during restore commit |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionRestoreArgs> RevisionRestore(
        LoreGlobalArgs globalArgs,
        LoreRevisionRestoreArgs args
    )
    {
        return new LoreExecutor<LoreRevisionRestoreArgs>(
            globalArgs,
            args,
            LoreRevisionRestore,
            LoreRevisionRestoreAsync
        );
    }

    /**
    * <summary>
    * Clear all metadata from the current revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revision Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_METADATA_CLEAR_REVISION` | `lore_metadata_clear_revision_event_data_t` | Emitted when metadata has been cleared for the current revision |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionMetadataClearArgs> RevisionMetadataClear(
        LoreGlobalArgs globalArgs,
        LoreRevisionMetadataClearArgs args
    )
    {
        return new LoreExecutor<LoreRevisionMetadataClearArgs>(
            globalArgs,
            args,
            LoreRevisionMetadataClear,
            LoreRevisionMetadataClearAsync
        );
    }

    /**
    * <summary>
    * Get a specific metadata key/value pair from the current revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revision Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted with the requested key/value for the revision |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionMetadataGetArgs> RevisionMetadataGet(
        LoreGlobalArgs globalArgs,
        LoreRevisionMetadataGetArgs args
    )
    {
        return new LoreExecutor<LoreRevisionMetadataGetArgs>(
            globalArgs,
            args,
            LoreRevisionMetadataGet,
            LoreRevisionMetadataGetAsync
        );
    }

    /**
    * <summary>
    * List all metadata key/value pairs associated with the current revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revision Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for each metadata key/value associated with the revision |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionMetadataListArgs> RevisionMetadataList(
        LoreGlobalArgs globalArgs,
        LoreRevisionMetadataListArgs args
    )
    {
        return new LoreExecutor<LoreRevisionMetadataListArgs>(
            globalArgs,
            args,
            LoreRevisionMetadataList,
            LoreRevisionMetadataListAsync
        );
    }

    /**
    * <summary>
    * Set a metadata key/value pair on the current revision.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionMetadataSetArgs> RevisionMetadataSet(
        LoreGlobalArgs globalArgs,
        LoreRevisionMetadataSetArgs args
    )
    {
        return new LoreExecutor<LoreRevisionMetadataSetArgs>(
            globalArgs,
            args,
            LoreRevisionMetadataSet,
            LoreRevisionMetadataSetAsync
        );
    }

    /**
    * <summary>
    * Synchronize the working directory to a target revision, optionally merging divergent branches.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Sync Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVISION_SYNC_TARGET` | `lore_revision_sync_target_event_data_t` | Emitted once after resolving the target revision with source/target revision info, branch, and remote URL |
    * | `LORE_EVENT_REVISION_SYNC_FILE` | `lore_revision_sync_file_event_data_t` | Emitted for each file deleted, modified, added, or merged during sync |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted periodically during file realization and once at completion with cumulative update/delete/automerge/conflict counts |
    * | `LORE_EVENT_REVISION_SYNC_REVISION` | `lore_revision_sync_revision_event_data_t` | Emitted once at the end with the resulting revision, branch, and merge/conflict flags |
    * | `LORE_EVENT_REVISION_RESOLVE` | `lore_revision_resolve_event_data_t` | Emitted when resolving a partial or numbered revision reference |
    * | `LORE_EVENT_FILTER_EXCLUDE` | `lore_filter_exclude_event_data_t` | Emitted for each path excluded by view or ignore filters |
    * | `LORE_EVENT_BRANCH_MERGE_START_BEGIN` | `lore_branch_merge_start_begin_event_data_t` | Emitted when an auto-merge is initiated (diverged branches) |
    * | `LORE_EVENT_BRANCH_MERGE_START_END` | `lore_branch_merge_start_end_event_data_t` | Emitted when the auto-merge operation completes |
    * | `LORE_EVENT_BRANCH_MERGE_CONFLICT_FILE` | `lore_branch_merge_conflict_file_event_data_t` | Emitted for each file with an unresolved merge conflict |
    * | `LORE_EVENT_REVISION_COMMIT_BEGIN` | `lore_revision_commit_begin_event_data_t` | Emitted when auto-merge auto-commits (no conflicts) |
    * | `LORE_EVENT_REVISION_COMMIT_PROGRESS` | `lore_revision_commit_progress_event_data_t` | Emitted during auto-commit |
    * | `LORE_EVENT_REVISION_COMMIT_END` | `lore_revision_commit_end_event_data_t` | Emitted when auto-commit completes |
    * | `LORE_EVENT_REVISION_COMMIT_REVISION` | `lore_revision_commit_revision_event_data_t` | Emitted with the committed merge revision |
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for metadata of the auto-merge commit |
    * | `LORE_EVENT_FRAGMENT_WRITE` | `lore_fragment_write_event_data_t` | Emitted for each fragment written during auto-merge commit |
    * | `LORE_EVENT_FILE_STAGE_FILE` | `lore_file_stage_file_event_data_t` | Emitted for each file staged for deletion during merge realization |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionSyncArgs> RevisionSync(
        LoreGlobalArgs globalArgs,
        LoreRevisionSyncArgs args
    )
    {
        return new LoreExecutor<LoreRevisionSyncArgs>(
            globalArgs,
            args,
            LoreRevisionSync,
            LoreRevisionSyncAsync
        );
    }

    /**
    * <summary>
    * Revert a revision, applying its inverse changes to the working tree.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revert Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVERT_START_BEGIN` | `lore_revert_start_begin_event_data_t` | Emitted when revert begins, includes target revision info |
    * | `LORE_EVENT_REVERT_START_END` | `lore_revert_start_end_event_data_t` | Emitted when revert completes, includes conflict flag |
    * | `LORE_EVENT_REVERT_CONFLICT_FILE` | `lore_revert_conflict_file_event_data_t` | Emitted for each file with an unresolved revert conflict |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during apply_diff phase |
    * | `LORE_EVENT_REVISION_SYNC_FILE` | `lore_revision_sync_file_event_data_t` | Emitted for each file modified during revert realization |
    * | `LORE_EVENT_FILE_STAGE_FILE` | `lore_file_stage_file_event_data_t` | Emitted for each file staged for deletion during revert |
    * | `LORE_EVENT_REVISION_COMMIT_BEGIN` | `lore_revision_commit_begin_event_data_t` | Emitted when auto-commit starts (no conflicts) |
    * | `LORE_EVENT_REVISION_COMMIT_PROGRESS` | `lore_revision_commit_progress_event_data_t` | Emitted during auto-commit |
    * | `LORE_EVENT_REVISION_COMMIT_END` | `lore_revision_commit_end_event_data_t` | Emitted when auto-commit completes |
    * | `LORE_EVENT_REVISION_COMMIT_REVISION` | `lore_revision_commit_revision_event_data_t` | Emitted with the committed revert revision |
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for metadata of the auto-commit |
    * | `LORE_EVENT_FRAGMENT_WRITE` | `lore_fragment_write_event_data_t` | Emitted for fragments written during auto-commit |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionRevertArgs> RevisionRevert(
        LoreGlobalArgs globalArgs,
        LoreRevisionRevertArgs args
    )
    {
        return new LoreExecutor<LoreRevisionRevertArgs>(
            globalArgs,
            args,
            LoreRevisionRevert,
            LoreRevisionRevertAsync
        );
    }

    /**
    * <summary>
    * Abort an in-progress revert operation and restore the previous state.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revert Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVERT_ABORT_BEGIN` | `lore_revert_abort_begin_event_data_t` | Emitted when revert abort begins |
    * | `LORE_EVENT_REVERT_ABORT_END` | `lore_revert_abort_end_event_data_t` | Emitted when revert abort completes |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during file realization while reverting |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionRevertAbortArgs> RevisionRevertAbort(
        LoreGlobalArgs globalArgs,
        LoreRevisionRevertAbortArgs args
    )
    {
        return new LoreExecutor<LoreRevisionRevertAbortArgs>(
            globalArgs,
            args,
            LoreRevisionRevertAbort,
            LoreRevisionRevertAbortAsync
        );
    }

    /**
    * <summary>
    * Mark conflicting files in a revert operation as unresolved.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revert Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVERT_UNRESOLVE_FILE` | `lore_revert_unresolve_file_event_data_t` | Emitted for each file marked as unresolved |
    * | `LORE_EVENT_REVERT_UNRESOLVE_REVISION` | `lore_revert_unresolve_revision_event_data_t` | Emitted with the updated staged revision |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionRevertUnresolveArgs> RevisionRevertUnresolve(
        LoreGlobalArgs globalArgs,
        LoreRevisionRevertUnresolveArgs args
    )
    {
        return new LoreExecutor<LoreRevisionRevertUnresolveArgs>(
            globalArgs,
            args,
            LoreRevisionRevertUnresolve,
            LoreRevisionRevertUnresolveAsync
        );
    }

    /**
    * <summary>
    * Restart a revert operation, re-materializing files with conflicts.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revert Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVERT_CONFLICT_FILE` | `lore_revert_conflict_file_event_data_t` | Emitted for each file with a remaining revert conflict |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during file realization |
    * | `LORE_EVENT_REVISION_SYNC_FILE` | `lore_revision_sync_file_event_data_t` | Emitted for each file re-materialized |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionRevertRestartArgs> RevisionRevertRestart(
        LoreGlobalArgs globalArgs,
        LoreRevisionRevertRestartArgs args
    )
    {
        return new LoreExecutor<LoreRevisionRevertRestartArgs>(
            globalArgs,
            args,
            LoreRevisionRevertRestart,
            LoreRevisionRevertRestartAsync
        );
    }

    /**
    * <summary>
    * Resolve a revert conflict by marking conflicting files as resolved.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revert Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVERT_RESOLVE_FILE` | `lore_revert_resolve_file_event_data_t` | Emitted for each file marked as resolved |
    * | `LORE_EVENT_REVERT_RESOLVE_REVISION` | `lore_revert_resolve_revision_event_data_t` | Emitted with the updated staged revision |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionRevertResolveArgs> RevisionRevertResolve(
        LoreGlobalArgs globalArgs,
        LoreRevisionRevertResolveArgs args
    )
    {
        return new LoreExecutor<LoreRevisionRevertResolveArgs>(
            globalArgs,
            args,
            LoreRevisionRevertResolve,
            LoreRevisionRevertResolveAsync
        );
    }

    /**
    * <summary>
    * Resolve a revert conflict by accepting the "mine" version of each conflicting file.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revert Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVERT_RESOLVE_FILE` | `lore_revert_resolve_file_event_data_t` | Emitted for each file resolved by keeping "mine" |
    * | `LORE_EVENT_REVERT_RESOLVE_REVISION` | `lore_revert_resolve_revision_event_data_t` | Emitted with the updated staged revision |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionRevertResolveMineArgs> RevisionRevertResolveMine(
        LoreGlobalArgs globalArgs,
        LoreRevisionRevertResolveMineArgs args
    )
    {
        return new LoreExecutor<LoreRevisionRevertResolveMineArgs>(
            globalArgs,
            args,
            LoreRevisionRevertResolveMine,
            LoreRevisionRevertResolveMineAsync
        );
    }

    /**
    * <summary>
    * Resolve a revert conflict by accepting the "theirs" version of each conflicting file.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Revert Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_REVERT_RESOLVE_FILE` | `lore_revert_resolve_file_event_data_t` | Emitted for each file resolved by keeping "theirs" |
    * | `LORE_EVENT_REVERT_RESOLVE_REVISION` | `lore_revert_resolve_revision_event_data_t` | Emitted with the updated staged revision |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionRevertResolveTheirsArgs> RevisionRevertResolveTheirs(
        LoreGlobalArgs globalArgs,
        LoreRevisionRevertResolveTheirsArgs args
    )
    {
        return new LoreExecutor<LoreRevisionRevertResolveTheirsArgs>(
            globalArgs,
            args,
            LoreRevisionRevertResolveTheirs,
            LoreRevisionRevertResolveTheirsAsync
        );
    }

    /**
    * <summary>
    * Create a new shared store at the specified path.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Shared Store Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_SHARED_STORE_CREATE` | `lore_shared_store_create_event_data_t` | Emitted on success after the shared store is created, carrying the path of the newly created store |
    * </summary>
    */
    public static LoreExecutor<LoreSharedStoreCreateArgs> SharedStoreCreate(
        LoreGlobalArgs globalArgs,
        LoreSharedStoreCreateArgs args
    )
    {
        return new LoreExecutor<LoreSharedStoreCreateArgs>(
            globalArgs,
            args,
            LoreSharedStoreCreate,
            LoreSharedStoreCreateAsync
        );
    }

    /**
    * <summary>
    * Retrieve the path of the configured default shared store.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Shared Store Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_SHARED_STORE_INFO` | `lore_shared_store_info_event_data_t` | Emitted on success carrying the path of the configured default shared store |
    * </summary>
    */
    public static LoreExecutor<LoreSharedStoreInfoArgs> SharedStoreInfo(
        LoreGlobalArgs globalArgs,
        LoreSharedStoreInfoArgs args
    )
    {
        return new LoreExecutor<LoreSharedStoreInfoArgs>(
            globalArgs,
            args,
            LoreSharedStoreInfo,
            LoreSharedStoreInfoAsync
        );
    }

    /**
    * <summary>
    * Set whether to automatically use the shared store.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreSharedStoreSetUseAutomaticallyArgs> SharedStoreSetUseAutomatically(
        LoreGlobalArgs globalArgs,
        LoreSharedStoreSetUseAutomaticallyArgs args
    )
    {
        return new LoreExecutor<LoreSharedStoreSetUseAutomaticallyArgs>(
            globalArgs,
            args,
            LoreSharedStoreSetUseAutomatically,
            LoreSharedStoreSetUseAutomaticallyAsync
        );
    }

    /**
    * <summary>
    * Open a content-addressed storage handle.
    *
    * # Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_STORAGE_OPENED` | `lore_storage_opened_event_data_t` | Emitted on success carrying the opened handle id |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | `status` is `0` on success or the error code on failure |
    * </summary>
    */
    public static LoreExecutor<LoreStorageOpenArgs> StorageOpen(
        LoreGlobalArgs globalArgs,
        LoreStorageOpenArgs args
    )
    {
        return new LoreExecutor<LoreStorageOpenArgs>(
            globalArgs,
            args,
            LoreStorageOpen,
            LoreStorageOpenAsync
        );
    }

    /**
    * <summary>
    * Store one or more content-addressed buffers.
    *
    * # Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_STORAGE_PUT_ITEM_COMPLETE` | `lore_storage_put_item_complete_event_data_t` | Emitted once per input item — success or failure |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | `status` is `0` iff every item succeeded, else the error code |
    * </summary>
    */
    public static LoreExecutor<LoreStoragePutArgs> StoragePut(
        LoreGlobalArgs globalArgs,
        LoreStoragePutArgs args
    )
    {
        return new LoreExecutor<LoreStoragePutArgs>(
            globalArgs,
            args,
            LoreStoragePut,
            LoreStoragePutAsync
        );
    }

    /**
    * <summary>
    * Read one or more content-addressed buffers.
    *
    * # Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_STORAGE_GET_HEADER` | `lore_storage_get_header_event_data_t` | Size of the item's reassembled content, emitted before any DATA events |
    * | `LORE_EVENT_STORAGE_GET_DATA` | `lore_storage_get_data_event_data_t` | Payload bytes — valid only during the callback invocation |
    * | `LORE_EVENT_STORAGE_GET_ITEM_COMPLETE` | `lore_storage_get_item_complete_event_data_t` | Terminal per-item event |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | `status` is `0` iff every item succeeded, else the error code |
    * </summary>
    */
    public static LoreExecutor<LoreStorageGetArgs> StorageGet(
        LoreGlobalArgs globalArgs,
        LoreStorageGetArgs args
    )
    {
        return new LoreExecutor<LoreStorageGetArgs>(
            globalArgs,
            args,
            LoreStorageGet,
            LoreStorageGetAsync
        );
    }

    /**
    * <summary>
    * Release a content-addressed storage handle.
    *
    * Subsequent calls against the same handle return `InvalidArguments`.
    * Close does not block on the flush it spawns — `Complete` fires after
    * the in-flight counter drains, not after the flush finishes.
    * </summary>
    */
    public static LoreExecutor<LoreStorageCloseArgs> StorageClose(
        LoreGlobalArgs globalArgs,
        LoreStorageCloseArgs args
    )
    {
        return new LoreExecutor<LoreStorageCloseArgs>(
            globalArgs,
            args,
            LoreStorageClose,
            LoreStorageCloseAsync
        );
    }

    /**
    * <summary>
    * Flush pending writes through the handle's stores.
    *
    * On disk-backed stores this performs an fsync honoring `globals.sync_data`.
    * On in-memory stores the underlying flush is a no-op and the call still
    * completes with `status: 0`.
    * </summary>
    */
    public static LoreExecutor<LoreStorageFlushArgs> StorageFlush(
        LoreGlobalArgs globalArgs,
        LoreStorageFlushArgs args
    )
    {
        return new LoreExecutor<LoreStorageFlushArgs>(
            globalArgs,
            args,
            LoreStorageFlush,
            LoreStorageFlushAsync
        );
    }

    /**
    * <summary>
    * Fetch fragment metadata for one or more `(partition, address)` pairs without paying the
    * payload bytes. Each item's terminal event carries the resolved `Fragment` (`flags`,
    * `size_payload`, `size_content`); on miss `error_code == ADDRESS_NOT_FOUND`.
    *
    * # Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_STORAGE_GET_METADATA_ITEM_COMPLETE` | `lore_storage_get_metadata_item_complete_event_data_t` | Per-item terminal event |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | `status` is `0` iff every item succeeded, else the error code |
    * </summary>
    */
    public static LoreExecutor<LoreStorageGetMetadataArgs> StorageGetMetadata(
        LoreGlobalArgs globalArgs,
        LoreStorageGetMetadataArgs args
    )
    {
        return new LoreExecutor<LoreStorageGetMetadataArgs>(
            globalArgs,
            args,
            LoreStorageGetMetadata,
            LoreStorageGetMetadataAsync
        );
    }

    /**
    * <summary>
    * Delete one or more `(partition, address)` entries from the store.
    *
    * Idempotent on absent items; emits one `OBLITERATE_ITEM_COMPLETE` event
    * per item carrying `local_success` / `remote_success` / `error_code`.
    * </summary>
    */
    public static LoreExecutor<LoreStorageObliterateArgs> StorageObliterate(
        LoreGlobalArgs globalArgs,
        LoreStorageObliterateArgs args
    )
    {
        return new LoreExecutor<LoreStorageObliterateArgs>(
            globalArgs,
            args,
            LoreStorageObliterate,
            LoreStorageObliterateAsync
        );
    }

    /**
    * <summary>
    * Read one or more mutable key values.
    *
    * Each item acts on the local mutable store by default, or the remote mutable store when
    * `globals.remote` is set (or the handle was opened remote-bound), over the shared storage
    * session.
    *
    * # Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_STORAGE_MUTABLE_LOAD_ITEM_COMPLETE` | `lore_storage_mutable_load_item_complete_event_data_t` | Per-item terminal event carrying the value; `error_code == ADDRESS_NOT_FOUND` on a miss |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | `status: 0` iff every item succeeded |
    * </summary>
    */
    public static LoreExecutor<LoreStorageMutableLoadArgs> StorageMutableLoad(
        LoreGlobalArgs globalArgs,
        LoreStorageMutableLoadArgs args
    )
    {
        return new LoreExecutor<LoreStorageMutableLoadArgs>(
            globalArgs,
            args,
            LoreStorageMutableLoad,
            LoreStorageMutableLoadAsync
        );
    }

    /**
    * <summary>
    * Write one or more mutable key-value pairs. Storing the null value removes the key.
    *
    * Each item acts on the local mutable store by default, or the remote mutable store when
    * `globals.remote` is set (or the handle was opened remote-bound), over the shared storage
    * session.
    *
    * # Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_STORAGE_MUTABLE_STORE_ITEM_COMPLETE` | `lore_storage_mutable_store_item_complete_event_data_t` | Per-item terminal event |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | `status: 0` iff every item succeeded |
    * </summary>
    */
    public static LoreExecutor<LoreStorageMutableStoreArgs> StorageMutableStore(
        LoreGlobalArgs globalArgs,
        LoreStorageMutableStoreArgs args
    )
    {
        return new LoreExecutor<LoreStorageMutableStoreArgs>(
            globalArgs,
            args,
            LoreStorageMutableStore,
            LoreStorageMutableStoreAsync
        );
    }

    /**
    * <summary>
    * Conditionally swap one or more mutable key values. Each item updates the key to `value` when
    * its current value matches `expected`, and reports the value the key held before the swap.
    *
    * Each item acts on the local mutable store by default, or the remote mutable store when
    * `globals.remote` is set (or the handle was opened remote-bound), over the shared storage
    * session.
    *
    * # Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_STORAGE_MUTABLE_COMPARE_AND_SWAP_ITEM_COMPLETE` | `lore_storage_mutable_compare_and_swap_item_complete_event_data_t` | Per-item terminal event carrying `previous`; the swap took effect when `previous == expected` |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | `status: 0` iff every item succeeded |
    * </summary>
    */
    public static LoreExecutor<LoreStorageMutableCompareAndSwapArgs> StorageMutableCompareAndSwap(
        LoreGlobalArgs globalArgs,
        LoreStorageMutableCompareAndSwapArgs args
    )
    {
        return new LoreExecutor<LoreStorageMutableCompareAndSwapArgs>(
            globalArgs,
            args,
            LoreStorageMutableCompareAndSwap,
            LoreStorageMutableCompareAndSwapAsync
        );
    }

    /**
    * <summary>
    * List the mutable key-value pairs of a given type for one or more partitions.
    *
    * Acts on the local mutable store only; a remote-targeted call (`globals.remote`, or a
    * remote-bound handle) is rejected with `INVALID_ARGUMENTS`. A zero/default partition lists
    * every partition the caller can access.
    *
    * # Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_STORAGE_MUTABLE_LIST_ENTRY` | `lore_storage_mutable_list_entry_event_data_t` | One `(key, value)` pair, emitted before the item's terminal event |
    * | `LORE_EVENT_STORAGE_MUTABLE_LIST_ITEM_COMPLETE` | `lore_storage_mutable_list_item_complete_event_data_t` | Per-item terminal event |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | `status: 0` iff every item succeeded |
    * </summary>
    */
    public static LoreExecutor<LoreStorageMutableListArgs> StorageMutableList(
        LoreGlobalArgs globalArgs,
        LoreStorageMutableListArgs args
    )
    {
        return new LoreExecutor<LoreStorageMutableListArgs>(
            globalArgs,
            args,
            LoreStorageMutableList,
            LoreStorageMutableListAsync
        );
    }

    /**
    * <summary>
    * Copy content from one partition to another within the same store.
    *
    * Same-partition source/target rejects with `INVALID_ARGUMENTS`. The
    * item's content hash is preserved; only the source address is carried
    * in the per-item event.
    * </summary>
    */
    public static LoreExecutor<LoreStorageCopyArgs> StorageCopy(
        LoreGlobalArgs globalArgs,
        LoreStorageCopyArgs args
    )
    {
        return new LoreExecutor<LoreStorageCopyArgs>(
            globalArgs,
            args,
            LoreStorageCopy,
            LoreStorageCopyAsync
        );
    }

    /**
    * <summary>
    * Read one or more files into the content-addressed store.
    *
    * Each item emits `LORE_EVENT_STORAGE_PUT_ITEM_COMPLETE` carrying the
    * computed address. Empty files short-circuit to the zero-hash address
    * without opening for read.
    * </summary>
    */
    public static LoreExecutor<LoreStoragePutFileArgs> StoragePutFile(
        LoreGlobalArgs globalArgs,
        LoreStoragePutFileArgs args
    )
    {
        return new LoreExecutor<LoreStoragePutFileArgs>(
            globalArgs,
            args,
            LoreStoragePutFile,
            LoreStoragePutFileAsync
        );
    }

    /**
    * <summary>
    * Write content-addressed payloads to filesystem paths.
    *
    * Each item emits `LORE_EVENT_STORAGE_GET_ITEM_COMPLETE`. No HEADER or
    * DATA events are produced — the payload is written straight to disk.
    * On partial-write failure the library leaves whatever state the
    * failure produced; cleanup is the caller's responsibility.
    * </summary>
    */
    public static LoreExecutor<LoreStorageGetFileArgs> StorageGetFile(
        LoreGlobalArgs globalArgs,
        LoreStorageGetFileArgs args
    )
    {
        return new LoreExecutor<LoreStorageGetFileArgs>(
            globalArgs,
            args,
            LoreStorageGetFile,
            LoreStorageGetFileAsync
        );
    }

    /**
    * <summary>
    * Push locally-stored, not-yet-durable content to the remote store.
    *
    * Whole-call pre-dispatch fails when the handle has no remote, when `globals.offline=1`,
    * or when `globals.local=1`. Per-item: `partition == 0` → `INVALID_ARGUMENTS`; zero hash and
    * already-durable both succeed with `already_durable=1` and no remote call; missing local
    * payload → `ADDRESS_NOT_FOUND`. Otherwise the bytes are uploaded and the local entry is
    * updated with `PayloadStoredDurable` set.
    * </summary>
    */
    public static LoreExecutor<LoreStorageUploadArgs> StorageUpload(
        LoreGlobalArgs globalArgs,
        LoreStorageUploadArgs args
    )
    {
        return new LoreExecutor<LoreStorageUploadArgs>(
            globalArgs,
            args,
            LoreStorageUpload,
            LoreStorageUploadAsync
        );
    }

    /**
    * <summary>
    * Start the Lore background service.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreServiceStartArgs> ServiceStart(
        LoreGlobalArgs globalArgs,
        LoreServiceStartArgs args
    )
    {
        return new LoreExecutor<LoreServiceStartArgs>(
            globalArgs,
            args,
            LoreServiceStart,
            LoreServiceStartAsync
        );
    }

    /**
    * <summary>
    * Stop the Lore background service.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    * </summary>
    */
    public static LoreExecutor<LoreServiceStopArgs> ServiceStop(
        LoreGlobalArgs globalArgs,
        LoreServiceStopArgs args
    )
    {
        return new LoreExecutor<LoreServiceStopArgs>(
            globalArgs,
            args,
            LoreServiceStop,
            LoreServiceStopAsync
        );
    }

    /**
    * <summary>
    * Subscribe to repository notifications.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Notification Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_NOTIFICATION_SUBSCRIBED` | `lore_notification_subscribed_event_data_t` | Emitted when successfully subscribed to repository notifications |
    * | `LORE_EVENT_NOTIFICATION_BRANCH_CREATED` | `lore_notification_branch_created_event_data_t` | Emitted when a branch is created in the repository (push notification) |
    * | `LORE_EVENT_NOTIFICATION_BRANCH_DELETED` | `lore_notification_branch_deleted_event_data_t` | Emitted when a branch is deleted in the repository (push notification) |
    * | `LORE_EVENT_NOTIFICATION_BRANCH_PUSHED` | `lore_notification_branch_pushed_event_data_t` | Emitted when a branch is pushed to (push notification) |
    * | `LORE_EVENT_NOTIFICATION_RESOURCE_LOCKED` | `lore_notification_resource_locked_event_data_t` | Emitted when a resource is locked (push notification) |
    * | `LORE_EVENT_NOTIFICATION_RESOURCE_UNLOCKED` | `lore_notification_resource_unlocked_event_data_t` | Emitted when a resource is unlocked (push notification) |
    * </summary>
    */
    public static LoreExecutor<LoreNotificationSubscribeArgs> NotificationSubscribe(
        LoreGlobalArgs globalArgs,
        LoreNotificationSubscribeArgs args
    )
    {
        return new LoreExecutor<LoreNotificationSubscribeArgs>(
            globalArgs,
            args,
            LoreNotificationSubscribe,
            LoreNotificationSubscribeAsync
        );
    }

    /**
    * <summary>
    * Unsubscribe from repository notifications.
    *
    * # Events
    *
    * Events are delivered via the callback as `lore_event_t`. Use the `tag` field to identify the event type.
    *
    * ## Standard Events
    *
    * These events are emitted by all interface functions:
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_LOG` | `lore_log_event_data_t` | Diagnostic messages throughout execution |
    * | `LORE_EVENT_ERROR` | `lore_error_event_data_t` | Emitted for a non-fatal error during the operation |
    * | `LORE_EVENT_COMPLETE` | `lore_complete_event_data_t` | Always emitted at the end; `status` is `0` on success or the error code on failure |
    * | `LORE_EVENT_END` | `lore_end_event_data_t` | Always emitted after `COMPLETE` to signal callback termination |
    *
    * ## Notification Events
    *
    * | Tag | Data Type | Description |
    * |-----|-----------|-------------|
    * | `LORE_EVENT_NOTIFICATION_UNSUBSCRIBED` | `lore_notification_unsubscribed_event_data_t` | Emitted when successfully unsubscribed from repository notifications |
    * </summary>
    */
    public static LoreExecutor<LoreNotificationUnsubscribeArgs> NotificationUnsubscribe(
        LoreGlobalArgs globalArgs,
        LoreNotificationUnsubscribeArgs args
    )
    {
        return new LoreExecutor<LoreNotificationUnsubscribeArgs>(
            globalArgs,
            args,
            LoreNotificationUnsubscribe,
            LoreNotificationUnsubscribeAsync
        );
    }

    /**
    * <summary>
    * Retrieve repository metadata. Reads a single key, or all entries when no
    * key is given.
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryMetadataGetArgs> RepositoryMetadataGet(
        LoreGlobalArgs globalArgs,
        LoreRepositoryMetadataGetArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryMetadataGetArgs>(
            globalArgs,
            args,
            LoreRepositoryMetadataGet,
            LoreRepositoryMetadataGetAsync
        );
    }

    /**
    * <summary>
    * Set repository metadata key-value pairs.
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryMetadataSetArgs> RepositoryMetadataSet(
        LoreGlobalArgs globalArgs,
        LoreRepositoryMetadataSetArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryMetadataSetArgs>(
            globalArgs,
            args,
            LoreRepositoryMetadataSet,
            LoreRepositoryMetadataSetAsync
        );
    }

    /**
    * <summary>
    * Clear repository metadata keys. Clears all user-defined keys when none are
    * given.
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryMetadataClearArgs> RepositoryMetadataClear(
        LoreGlobalArgs globalArgs,
        LoreRepositoryMetadataClearArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryMetadataClearArgs>(
            globalArgs,
            args,
            LoreRepositoryMetadataClear,
            LoreRepositoryMetadataClearAsync
        );
    }

    /**
    * <summary>
    * List the tracked instances of the repository.
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryInstanceListArgs> RepositoryInstanceList(
        LoreGlobalArgs globalArgs,
        LoreRepositoryInstanceListArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryInstanceListArgs>(
            globalArgs,
            args,
            LoreRepositoryInstanceList,
            LoreRepositoryInstanceListAsync
        );
    }

    /**
    * <summary>
    * Remove stale instances of the repository that are no longer present.
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryInstancePruneArgs> RepositoryInstancePrune(
        LoreGlobalArgs globalArgs,
        LoreRepositoryInstancePruneArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryInstancePruneArgs>(
            globalArgs,
            args,
            LoreRepositoryInstancePrune,
            LoreRepositoryInstancePruneAsync
        );
    }

    /**
    * <summary>
    * Update the recorded path of the current repository instance to its present
    * location.
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryUpdatePathArgs> RepositoryUpdatePath(
        LoreGlobalArgs globalArgs,
        LoreRepositoryUpdatePathArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryUpdatePathArgs>(
            globalArgs,
            args,
            LoreRepositoryUpdatePath,
            LoreRepositoryUpdatePathAsync
        );
    }

    /**
    * <summary>
    * Read a configuration value of the current repository by key.
    * </summary>
    */
    public static LoreExecutor<LoreRepositoryConfigGetArgs> RepositoryConfigGet(
        LoreGlobalArgs globalArgs,
        LoreRepositoryConfigGetArgs args
    )
    {
        return new LoreExecutor<LoreRepositoryConfigGetArgs>(
            globalArgs,
            args,
            LoreRepositoryConfigGet,
            LoreRepositoryConfigGetAsync
        );
    }

    /**
    * <summary>
    * Open a memory-based revision tree handle on the given
    * `(store, repository, revision_hash)` tuple. `revision_hash == 0` opens an
    * empty tree suitable for committing an initial revision.
    *
    * | Terminal event                       | Payload                                | Notes                                              |
    * |--------------------------------------|----------------------------------------|----------------------------------------------------|
    * | `LORE_EVENT_REVISION_TREE_LOADED`    | `lore_revision_tree_loaded_event_data_t` | Emitted on success carrying the opened handle id |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionTreeLoadArgs> RevisionTreeLoad(
        LoreGlobalArgs globalArgs,
        LoreRevisionTreeLoadArgs args
    )
    {
        return new LoreExecutor<LoreRevisionTreeLoadArgs>(
            globalArgs,
            args,
            LoreRevisionTreeLoad,
            LoreRevisionTreeLoadAsync
        );
    }

    /**
    * <summary>
    * Release a memory-based revision tree handle.
    *
    * Subsequent calls against the same handle return `InvalidArguments`. The
    * call blocks until every in-flight op on the handle has paired its
    * decrement.
    *
    * | Terminal event                              | Payload                                       | Notes                                              |
    * |---------------------------------------------|-----------------------------------------------|----------------------------------------------------|
    * | `LORE_EVENT_REVISION_TREE_CLOSE_COMPLETE`   | `lore_revision_tree_close_complete_event_data_t` | Emitted on success carrying the caller id       |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionTreeCloseArgs> RevisionTreeClose(
        LoreGlobalArgs globalArgs,
        LoreRevisionTreeCloseArgs args
    )
    {
        return new LoreExecutor<LoreRevisionTreeCloseArgs>(
            globalArgs,
            args,
            LoreRevisionTreeClose,
            LoreRevisionTreeCloseAsync
        );
    }

    /**
    * <summary>
    * Resolve a UTF-8 path against a loaded revision tree to a node id. An empty
    * path resolves to the root node.
    *
    * | Terminal event                                       | Payload                                             | Notes                                                       |
    * |------------------------------------------------------|-----------------------------------------------------|-------------------------------------------------------------|
    * | `LORE_EVENT_REVISION_TREE_RESOLVE_PATH_COMPLETE`     | `lore_revision_tree_resolve_path_complete_event_data_t` | Carries the resolved node id and the per-call outcome   |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionTreeResolvePathArgs> RevisionTreeResolvePath(
        LoreGlobalArgs globalArgs,
        LoreRevisionTreeResolvePathArgs args
    )
    {
        return new LoreExecutor<LoreRevisionTreeResolvePathArgs>(
            globalArgs,
            args,
            LoreRevisionTreeResolvePath,
            LoreRevisionTreeResolvePathAsync
        );
    }

    /**
    * <summary>
    * Stream the children of a directory node in a loaded revision tree.
    *
    * | Terminal event                       | Payload                                | Notes                                                          |
    * |--------------------------------------|----------------------------------------|----------------------------------------------------------------|
    * | `LORE_EVENT_REVISION_TREE_CHILD`     | `lore_revision_tree_child_event_data_t` | One per child; an empty directory emits none before `Complete` |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionTreeListChildrenArgs> RevisionTreeListChildren(
        LoreGlobalArgs globalArgs,
        LoreRevisionTreeListChildrenArgs args
    )
    {
        return new LoreExecutor<LoreRevisionTreeListChildrenArgs>(
            globalArgs,
            args,
            LoreRevisionTreeListChildren,
            LoreRevisionTreeListChildrenAsync
        );
    }

    /**
    * <summary>
    * Fetch the per-node record for a single node id in a loaded revision tree.
    *
    * | Terminal event                          | Payload                                     | Notes                                                          |
    * |-----------------------------------------|---------------------------------------------|----------------------------------------------------------------|
    * | `LORE_EVENT_REVISION_TREE_NODE_INFO`    | `lore_revision_tree_node_info_event_data_t` | Carries the node record, uniform across every node id (revision metadata: `lore_revision_tree_info`) |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionTreeNodeInfoArgs> RevisionTreeNodeInfo(
        LoreGlobalArgs globalArgs,
        LoreRevisionTreeNodeInfoArgs args
    )
    {
        return new LoreExecutor<LoreRevisionTreeNodeInfoArgs>(
            globalArgs,
            args,
            LoreRevisionTreeNodeInfo,
            LoreRevisionTreeNodeInfoAsync
        );
    }

    /**
    * <summary>
    * Fetch the loaded revision's record-level metadata (parents, creation
    * timestamp, author identity, metadata key count). Revision-scoped — no node id.
    *
    * | Terminal event                     | Payload                                | Notes                                                   |
    * |------------------------------------|----------------------------------------|---------------------------------------------------------|
    * | `LORE_EVENT_REVISION_TREE_INFO`    | `lore_revision_tree_info_event_data_t` | Carries the revision record metadata for the handle     |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionTreeInfoArgs> RevisionTreeInfo(
        LoreGlobalArgs globalArgs,
        LoreRevisionTreeInfoArgs args
    )
    {
        return new LoreExecutor<LoreRevisionTreeInfoArgs>(
            globalArgs,
            args,
            LoreRevisionTreeInfo,
            LoreRevisionTreeInfoAsync
        );
    }

    /**
    * <summary>
    * Reconstruct the full UTF-8 path for a node id by walking parent pointers,
    * relative to the handle's own tree root.
    *
    * | Terminal event                       | Payload                                     | Notes                                                  |
    * |--------------------------------------|---------------------------------------------|--------------------------------------------------------|
    * | `LORE_EVENT_REVISION_TREE_NODE_PATH` | `lore_revision_tree_node_path_event_data_t` | Carries the path; the root resolves to the empty path  |
    * </summary>
    */
    public static LoreExecutor<LoreRevisionTreeNodePathArgs> RevisionTreeNodePath(
        LoreGlobalArgs globalArgs,
        LoreRevisionTreeNodePathArgs args
    )
    {
        return new LoreExecutor<LoreRevisionTreeNodePathArgs>(
            globalArgs,
            args,
            LoreRevisionTreeNodePath,
            LoreRevisionTreeNodePathAsync
        );
    }

    public static void LogConfigure(LoreLogConfig logConfig)
    {
        var result = LoreLogConfigure(logConfig);
        if (result != 0)
        {
            throw new LoreError(result);
        }
    }

    public static int SetThreadLimit(nuint count)
    {
        return LoreSetThreadLimit(count);
    }

    public static void Shutdown()
    {
        var result = LoreShutdown();
        if (result != 0)
        {
            throw new LoreError(result);
        }
    }

    public static IDisposable GlobalCallback(LoreEventTag event_type, LoreCallback callback)
    {
        event_subscriptions_by_event_type.AddOrUpdate(
            event_type,
            _ => ImmutableArray.Create(callback),
            (_, arr) => arr.Add(callback)
        );

        return new Subscription(() => UnsubscribeGlobalCallback(event_type, callback));
    }

    private static void UnsubscribeGlobalCallback(LoreEventTag event_type, LoreCallback callback)
    {
        if (!event_subscriptions_by_event_type.TryGetValue(event_type, out _))
            return;

        event_subscriptions_by_event_type.AddOrUpdate(
            event_type,
            // won't be used because of the TryGetValue guard above, but needed by the API
            _ => ImmutableArray<LoreCallback>.Empty,
            (_, arr) => arr.Remove(callback)
        );
    }

    internal static void HandleGlobalCallbackEvent(LoreEventFFI loreEvent, ulong userContext)
    {
        if (event_subscriptions_by_event_type.TryGetValue(loreEvent.Tag, out var callbacks))
        {
            for (int i = 0; i < callbacks.Length; i++)
            {
                callbacks[i](loreEvent, userContext);
            }
        }
    }

    private sealed class Subscription : IDisposable
    {
        private Action? _dispose;

        public Subscription(Action dispose) => _dispose = dispose;

        public void Dispose() => Interlocked.Exchange(ref _dispose, null)?.Invoke();
    }
}
}
