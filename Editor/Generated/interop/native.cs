// Copyright Epic Games, Inc. All Rights Reserved.

namespace LoreVcs.Interop
{

using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using LoreVcs.Types;
using LoreVcs.Types.Args;
using LoreVcs.Types.Enums;
using LoreVcs.Types.Events;

public static class Native
{
    // The native library ships under a uniform base name so a single managed
    // assembly is portable across platforms. DllImport("lorelib") resolves to
    // lorelib.dll (Windows), liblorelib.so (Linux), liblorelib.dylib (macOS).
    const string LORELIB = "lorelib";

    private static ConcurrentDictionary<
        ulong,
        (ulong userContext, TaskCompletionSource<int>?)
    > handles = new ConcurrentDictionary<ulong, (ulong userContext, TaskCompletionSource<int>?)>();

    private static unsafe void InternalEventHandler(_LoreEvent* loreEvent, ulong handleId)
    {
        var callbackHandle = GCHandle.FromIntPtr((IntPtr)(nint)handleId);

        if (!handles.TryGetValue(handleId, out var handleState) || !callbackHandle.IsAllocated)
        {
            // HandleId key does not exist in handles. Nothing to do but abort.
            Console.Error.WriteLine("Unable to resolve handle.");
            return;
        }

        if (callbackHandle.Target is not LoreCallback userCallback)
        {
            // HandleID key exists in handles but the handle's target is null or is not of type LoreCallback
            Console.Error.WriteLine("Unable to resolve user callback.");
            callbackHandle.Free();
            handles.TryRemove(handleId, out _);
            return;
        }

        using var ev = LoreEventFFI.From(loreEvent);
        userCallback(ev, handleState.Item1);

        if (loreEvent->Tag == LoreEventTag.COMPLETE && handleState.Item2 is not null)
        {
            handleState.Item2.TrySetResult(loreEvent->Complete.Status);
        }

        if (loreEvent->Tag == LoreEventTag.END)
        {
            callbackHandle.Free();
            handles.TryRemove(handleId, out _);
        }
    }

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
    public static unsafe int LoreAuthUserInfo(
        in LoreGlobalArgs globals,
        in LoreAuthUserInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_auth_user_info(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_auth_user_info(
        in LoreGlobalArgs globals,
        in LoreAuthUserInfoArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_auth_user_info`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreAuthUserInfoAsync(
        in LoreGlobalArgs globals,
        in LoreAuthUserInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_auth_user_info_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_auth_user_info_async(
        in LoreGlobalArgs globals,
        in LoreAuthUserInfoArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreAuthLoginWithToken(
        in LoreGlobalArgs globals,
        in LoreAuthLoginWithTokenArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_auth_login_with_token(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_auth_login_with_token(
        in LoreGlobalArgs globals,
        in LoreAuthLoginWithTokenArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_auth_login_with_token`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreAuthLoginWithTokenAsync(
        in LoreGlobalArgs globals,
        in LoreAuthLoginWithTokenArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_auth_login_with_token_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_auth_login_with_token_async(
        in LoreGlobalArgs globals,
        in LoreAuthLoginWithTokenArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreAuthList(
        in LoreGlobalArgs globals,
        in LoreAuthListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_auth_list(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_auth_list(
        in LoreGlobalArgs globals,
        in LoreAuthListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_auth_list`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreAuthListAsync(
        in LoreGlobalArgs globals,
        in LoreAuthListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_auth_list_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_auth_list_async(
        in LoreGlobalArgs globals,
        in LoreAuthListArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreAuthLogout(
        in LoreGlobalArgs globals,
        in LoreAuthLogoutArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_auth_logout(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_auth_logout(
        in LoreGlobalArgs globals,
        in LoreAuthLogoutArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_auth_logout`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreAuthLogoutAsync(
        in LoreGlobalArgs globals,
        in LoreAuthLogoutArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_auth_logout_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_auth_logout_async(
        in LoreGlobalArgs globals,
        in LoreAuthLogoutArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreAuthClear(
        in LoreGlobalArgs globals,
        in LoreAuthClearArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_auth_clear(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_auth_clear(
        in LoreGlobalArgs globals,
        in LoreAuthClearArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_auth_clear`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreAuthClearAsync(
        in LoreGlobalArgs globals,
        in LoreAuthClearArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_auth_clear_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_auth_clear_async(
        in LoreGlobalArgs globals,
        in LoreAuthClearArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreAuthLocalUserInfo(
        in LoreGlobalArgs globals,
        in LoreAuthLocalUserInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_auth_local_user_info(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_auth_local_user_info(
        in LoreGlobalArgs globals,
        in LoreAuthLocalUserInfoArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_auth_local_user_info`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreAuthLocalUserInfoAsync(
        in LoreGlobalArgs globals,
        in LoreAuthLocalUserInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_auth_local_user_info_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_auth_local_user_info_async(
        in LoreGlobalArgs globals,
        in LoreAuthLocalUserInfoArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreAuthLoginInteractive(
        in LoreGlobalArgs globals,
        in LoreAuthLoginInteractiveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_auth_login_interactive(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_auth_login_interactive(
        in LoreGlobalArgs globals,
        in LoreAuthLoginInteractiveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_auth_login_interactive`.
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
    public static unsafe TaskCompletionSource<int> LoreAuthLoginInteractiveAsync(
        in LoreGlobalArgs globals,
        in LoreAuthLoginInteractiveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_auth_login_interactive_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_auth_login_interactive_async(
        in LoreGlobalArgs globals,
        in LoreAuthLoginInteractiveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchCreate(
        in LoreGlobalArgs globals,
        in LoreBranchCreateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_create(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_create(
        in LoreGlobalArgs globals,
        in LoreBranchCreateArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_create`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchCreateAsync(
        in LoreGlobalArgs globals,
        in LoreBranchCreateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_create_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_create_async(
        in LoreGlobalArgs globals,
        in LoreBranchCreateArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchInfo(
        in LoreGlobalArgs globals,
        in LoreBranchInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_info(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_info(
        in LoreGlobalArgs globals,
        in LoreBranchInfoArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_info`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchInfoAsync(
        in LoreGlobalArgs globals,
        in LoreBranchInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_info_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_info_async(
        in LoreGlobalArgs globals,
        in LoreBranchInfoArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchDiff(
        in LoreGlobalArgs globals,
        in LoreBranchDiffArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_diff(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_diff(
        in LoreGlobalArgs globals,
        in LoreBranchDiffArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_diff`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchDiffAsync(
        in LoreGlobalArgs globals,
        in LoreBranchDiffArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_diff_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_diff_async(
        in LoreGlobalArgs globals,
        in LoreBranchDiffArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchProtect(
        in LoreGlobalArgs globals,
        in LoreBranchProtectArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_protect(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_protect(
        in LoreGlobalArgs globals,
        in LoreBranchProtectArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_protect`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchProtectAsync(
        in LoreGlobalArgs globals,
        in LoreBranchProtectArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_protect_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_protect_async(
        in LoreGlobalArgs globals,
        in LoreBranchProtectArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchUnprotect(
        in LoreGlobalArgs globals,
        in LoreBranchUnprotectArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_unprotect(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_unprotect(
        in LoreGlobalArgs globals,
        in LoreBranchUnprotectArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_unprotect`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchUnprotectAsync(
        in LoreGlobalArgs globals,
        in LoreBranchUnprotectArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_unprotect_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_unprotect_async(
        in LoreGlobalArgs globals,
        in LoreBranchUnprotectArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchArchive(
        in LoreGlobalArgs globals,
        in LoreBranchArchiveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_archive(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_archive(
        in LoreGlobalArgs globals,
        in LoreBranchArchiveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_archive`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchArchiveAsync(
        in LoreGlobalArgs globals,
        in LoreBranchArchiveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_archive_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_archive_async(
        in LoreGlobalArgs globals,
        in LoreBranchArchiveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchList(
        in LoreGlobalArgs globals,
        in LoreBranchListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_list(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_list(
        in LoreGlobalArgs globals,
        in LoreBranchListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_list`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchListAsync(
        in LoreGlobalArgs globals,
        in LoreBranchListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_list_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_list_async(
        in LoreGlobalArgs globals,
        in LoreBranchListArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchMergeAbort(
        in LoreGlobalArgs globals,
        in LoreBranchMergeAbortArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_merge_abort(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_merge_abort(
        in LoreGlobalArgs globals,
        in LoreBranchMergeAbortArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_merge_abort`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchMergeAbortAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMergeAbortArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_merge_abort_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_merge_abort_async(
        in LoreGlobalArgs globals,
        in LoreBranchMergeAbortArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchMergeUnresolve(
        in LoreGlobalArgs globals,
        in LoreBranchMergeUnresolveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_merge_unresolve(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_merge_unresolve(
        in LoreGlobalArgs globals,
        in LoreBranchMergeUnresolveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_merge_unresolve`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchMergeUnresolveAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMergeUnresolveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_merge_unresolve_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_merge_unresolve_async(
        in LoreGlobalArgs globals,
        in LoreBranchMergeUnresolveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchMergeInto(
        in LoreGlobalArgs globals,
        in LoreBranchMergeIntoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_merge_into(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_merge_into(
        in LoreGlobalArgs globals,
        in LoreBranchMergeIntoArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_merge_into`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchMergeIntoAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMergeIntoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_merge_into_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_merge_into_async(
        in LoreGlobalArgs globals,
        in LoreBranchMergeIntoArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchMergeResolve(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_merge_resolve(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_merge_resolve(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_merge_resolve`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchMergeResolveAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_merge_resolve_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_merge_resolve_async(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchMergeResolveMine(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveMineArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_merge_resolve_mine(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_merge_resolve_mine(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveMineArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_merge_resolve_mine`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchMergeResolveMineAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveMineArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_merge_resolve_mine_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_merge_resolve_mine_async(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveMineArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchMergeResolveTheirs(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveTheirsArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_merge_resolve_theirs(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_merge_resolve_theirs(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveTheirsArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_merge_resolve_theirs`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchMergeResolveTheirsAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveTheirsArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_merge_resolve_theirs_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_merge_resolve_theirs_async(
        in LoreGlobalArgs globals,
        in LoreBranchMergeResolveTheirsArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchMergeRestart(
        in LoreGlobalArgs globals,
        in LoreBranchMergeRestartArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_merge_restart(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_merge_restart(
        in LoreGlobalArgs globals,
        in LoreBranchMergeRestartArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_merge_restart`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchMergeRestartAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMergeRestartArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_merge_restart_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_merge_restart_async(
        in LoreGlobalArgs globals,
        in LoreBranchMergeRestartArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchMergeStart(
        in LoreGlobalArgs globals,
        in LoreBranchMergeStartArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_merge_start(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_merge_start(
        in LoreGlobalArgs globals,
        in LoreBranchMergeStartArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_merge_start`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchMergeStartAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMergeStartArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_merge_start_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_merge_start_async(
        in LoreGlobalArgs globals,
        in LoreBranchMergeStartArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchSwitch(
        in LoreGlobalArgs globals,
        in LoreBranchSwitchArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_switch(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_switch(
        in LoreGlobalArgs globals,
        in LoreBranchSwitchArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_switch`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchSwitchAsync(
        in LoreGlobalArgs globals,
        in LoreBranchSwitchArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_switch_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_switch_async(
        in LoreGlobalArgs globals,
        in LoreBranchSwitchArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchReset(
        in LoreGlobalArgs globals,
        in LoreBranchResetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_reset(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_reset(
        in LoreGlobalArgs globals,
        in LoreBranchResetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_reset`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchResetAsync(
        in LoreGlobalArgs globals,
        in LoreBranchResetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_reset_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_reset_async(
        in LoreGlobalArgs globals,
        in LoreBranchResetArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreBranchPush(
        in LoreGlobalArgs globals,
        in LoreBranchPushArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_push(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_push(
        in LoreGlobalArgs globals,
        in LoreBranchPushArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_push`.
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
    public static unsafe TaskCompletionSource<int> LoreBranchPushAsync(
        in LoreGlobalArgs globals,
        in LoreBranchPushArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_push_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_push_async(
        in LoreGlobalArgs globals,
        in LoreBranchPushArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Retrieve branch metadata.
    * </summary>
    */
    public static unsafe int LoreBranchMetadataGet(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_metadata_get(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_metadata_get(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataGetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_metadata_get`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreBranchMetadataGetAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_metadata_get_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_metadata_get_async(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataGetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Set branch metadata key-value pairs.
    * </summary>
    */
    public static unsafe int LoreBranchMetadataSet(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataSetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_metadata_set(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_metadata_set(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataSetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_metadata_set`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreBranchMetadataSetAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataSetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_metadata_set_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_metadata_set_async(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataSetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Clear branch metadata keys.
    * </summary>
    */
    public static unsafe int LoreBranchMetadataClear(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataClearArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_branch_metadata_clear(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_branch_metadata_clear(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataClearArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_branch_metadata_clear`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreBranchMetadataClearAsync(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataClearArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_branch_metadata_clear_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_branch_metadata_clear_async(
        in LoreGlobalArgs globals,
        in LoreBranchMetadataClearArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileInfo(
        in LoreGlobalArgs globals,
        in LoreFileInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_info(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_info(
        in LoreGlobalArgs globals,
        in LoreFileInfoArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_info`.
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
    public static unsafe TaskCompletionSource<int> LoreFileInfoAsync(
        in LoreGlobalArgs globals,
        in LoreFileInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_info_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_info_async(
        in LoreGlobalArgs globals,
        in LoreFileInfoArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileDiff(
        in LoreGlobalArgs globals,
        in LoreFileDiffArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_diff(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_diff(
        in LoreGlobalArgs globals,
        in LoreFileDiffArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_diff`.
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
    public static unsafe TaskCompletionSource<int> LoreFileDiffAsync(
        in LoreGlobalArgs globals,
        in LoreFileDiffArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_diff_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_diff_async(
        in LoreGlobalArgs globals,
        in LoreFileDiffArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileHash(
        in LoreGlobalArgs globals,
        in LoreFileHashArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_hash(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_hash(
        in LoreGlobalArgs globals,
        in LoreFileHashArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_hash`.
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
    public static unsafe TaskCompletionSource<int> LoreFileHashAsync(
        in LoreGlobalArgs globals,
        in LoreFileHashArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_hash_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_hash_async(
        in LoreGlobalArgs globals,
        in LoreFileHashArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileHistory(
        in LoreGlobalArgs globals,
        in LoreFileHistoryArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_history(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_history(
        in LoreGlobalArgs globals,
        in LoreFileHistoryArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_history`.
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
    public static unsafe TaskCompletionSource<int> LoreFileHistoryAsync(
        in LoreGlobalArgs globals,
        in LoreFileHistoryArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_history_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_history_async(
        in LoreGlobalArgs globals,
        in LoreFileHistoryArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileMetadataClear(
        in LoreGlobalArgs globals,
        in LoreFileMetadataClearArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_metadata_clear(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_metadata_clear(
        in LoreGlobalArgs globals,
        in LoreFileMetadataClearArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_metadata_clear`.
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
    public static unsafe TaskCompletionSource<int> LoreFileMetadataClearAsync(
        in LoreGlobalArgs globals,
        in LoreFileMetadataClearArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_metadata_clear_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_metadata_clear_async(
        in LoreGlobalArgs globals,
        in LoreFileMetadataClearArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileMetadataGet(
        in LoreGlobalArgs globals,
        in LoreFileMetadataGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_metadata_get(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_metadata_get(
        in LoreGlobalArgs globals,
        in LoreFileMetadataGetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_metadata_get`.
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
    public static unsafe TaskCompletionSource<int> LoreFileMetadataGetAsync(
        in LoreGlobalArgs globals,
        in LoreFileMetadataGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_metadata_get_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_metadata_get_async(
        in LoreGlobalArgs globals,
        in LoreFileMetadataGetArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileMetadataList(
        in LoreGlobalArgs globals,
        in LoreFileMetadataListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_metadata_list(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_metadata_list(
        in LoreGlobalArgs globals,
        in LoreFileMetadataListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_metadata_list`.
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
    public static unsafe TaskCompletionSource<int> LoreFileMetadataListAsync(
        in LoreGlobalArgs globals,
        in LoreFileMetadataListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_metadata_list_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_metadata_list_async(
        in LoreGlobalArgs globals,
        in LoreFileMetadataListArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileMetadataSet(
        in LoreGlobalArgs globals,
        in LoreFileMetadataSetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_metadata_set(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_metadata_set(
        in LoreGlobalArgs globals,
        in LoreFileMetadataSetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_metadata_set`.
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
    public static unsafe TaskCompletionSource<int> LoreFileMetadataSetAsync(
        in LoreGlobalArgs globals,
        in LoreFileMetadataSetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_metadata_set_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_metadata_set_async(
        in LoreGlobalArgs globals,
        in LoreFileMetadataSetArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileReset(
        in LoreGlobalArgs globals,
        in LoreFileResetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_reset(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_reset(
        in LoreGlobalArgs globals,
        in LoreFileResetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_reset`.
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
    public static unsafe TaskCompletionSource<int> LoreFileResetAsync(
        in LoreGlobalArgs globals,
        in LoreFileResetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_reset_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_reset_async(
        in LoreGlobalArgs globals,
        in LoreFileResetArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileResetToLastMerged(
        in LoreGlobalArgs globals,
        in LoreFileResetToLastMergedArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_reset_to_last_merged(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_reset_to_last_merged(
        in LoreGlobalArgs globals,
        in LoreFileResetToLastMergedArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_reset_to_last_merged`.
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
    public static unsafe TaskCompletionSource<int> LoreFileResetToLastMergedAsync(
        in LoreGlobalArgs globals,
        in LoreFileResetToLastMergedArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_reset_to_last_merged_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_reset_to_last_merged_async(
        in LoreGlobalArgs globals,
        in LoreFileResetToLastMergedArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileStage(
        in LoreGlobalArgs globals,
        in LoreFileStageArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_stage(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_stage(
        in LoreGlobalArgs globals,
        in LoreFileStageArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_stage`.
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
    public static unsafe TaskCompletionSource<int> LoreFileStageAsync(
        in LoreGlobalArgs globals,
        in LoreFileStageArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_stage_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_stage_async(
        in LoreGlobalArgs globals,
        in LoreFileStageArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileStageMerge(
        in LoreGlobalArgs globals,
        in LoreFileStageMergeArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_stage_merge(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_stage_merge(
        in LoreGlobalArgs globals,
        in LoreFileStageMergeArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_stage_merge`.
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
    public static unsafe TaskCompletionSource<int> LoreFileStageMergeAsync(
        in LoreGlobalArgs globals,
        in LoreFileStageMergeArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_stage_merge_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_stage_merge_async(
        in LoreGlobalArgs globals,
        in LoreFileStageMergeArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileStageMove(
        in LoreGlobalArgs globals,
        in LoreFileStageMoveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_stage_move(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_stage_move(
        in LoreGlobalArgs globals,
        in LoreFileStageMoveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_stage_move`.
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
    public static unsafe TaskCompletionSource<int> LoreFileStageMoveAsync(
        in LoreGlobalArgs globals,
        in LoreFileStageMoveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_stage_move_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_stage_move_async(
        in LoreGlobalArgs globals,
        in LoreFileStageMoveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileDirty(
        in LoreGlobalArgs globals,
        in LoreFileDirtyArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_dirty(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_dirty(
        in LoreGlobalArgs globals,
        in LoreFileDirtyArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_dirty`.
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
    public static unsafe TaskCompletionSource<int> LoreFileDirtyAsync(
        in LoreGlobalArgs globals,
        in LoreFileDirtyArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_dirty_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_dirty_async(
        in LoreGlobalArgs globals,
        in LoreFileDirtyArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileDirtyMove(
        in LoreGlobalArgs globals,
        in LoreFileDirtyMoveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_dirty_move(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_dirty_move(
        in LoreGlobalArgs globals,
        in LoreFileDirtyMoveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_dirty_move`.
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
    public static unsafe TaskCompletionSource<int> LoreFileDirtyMoveAsync(
        in LoreGlobalArgs globals,
        in LoreFileDirtyMoveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_dirty_move_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_dirty_move_async(
        in LoreGlobalArgs globals,
        in LoreFileDirtyMoveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileDirtyCopy(
        in LoreGlobalArgs globals,
        in LoreFileDirtyCopyArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_dirty_copy(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_dirty_copy(
        in LoreGlobalArgs globals,
        in LoreFileDirtyCopyArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_dirty_copy`.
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
    public static unsafe TaskCompletionSource<int> LoreFileDirtyCopyAsync(
        in LoreGlobalArgs globals,
        in LoreFileDirtyCopyArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_dirty_copy_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_dirty_copy_async(
        in LoreGlobalArgs globals,
        in LoreFileDirtyCopyArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileUnstage(
        in LoreGlobalArgs globals,
        in LoreFileUnstageArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_unstage(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_unstage(
        in LoreGlobalArgs globals,
        in LoreFileUnstageArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_unstage`.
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
    public static unsafe TaskCompletionSource<int> LoreFileUnstageAsync(
        in LoreGlobalArgs globals,
        in LoreFileUnstageArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_unstage_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_unstage_async(
        in LoreGlobalArgs globals,
        in LoreFileUnstageArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileWrite(
        in LoreGlobalArgs globals,
        in LoreFileWriteArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_write(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_write(
        in LoreGlobalArgs globals,
        in LoreFileWriteArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_write`.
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
    public static unsafe TaskCompletionSource<int> LoreFileWriteAsync(
        in LoreGlobalArgs globals,
        in LoreFileWriteArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_write_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_write_async(
        in LoreGlobalArgs globals,
        in LoreFileWriteArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileObliterate(
        in LoreGlobalArgs globals,
        in LoreFileObliterateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_obliterate(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_obliterate(
        in LoreGlobalArgs globals,
        in LoreFileObliterateArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_obliterate`.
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
    public static unsafe TaskCompletionSource<int> LoreFileObliterateAsync(
        in LoreGlobalArgs globals,
        in LoreFileObliterateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_obliterate_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_obliterate_async(
        in LoreGlobalArgs globals,
        in LoreFileObliterateArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileDump(
        in LoreGlobalArgs globals,
        in LoreFileDumpArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_dump(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_dump(
        in LoreGlobalArgs globals,
        in LoreFileDumpArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_dump`.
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
    public static unsafe TaskCompletionSource<int> LoreFileDumpAsync(
        in LoreGlobalArgs globals,
        in LoreFileDumpArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_dump_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_dump_async(
        in LoreGlobalArgs globals,
        in LoreFileDumpArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileDependencyAdd(
        in LoreGlobalArgs globals,
        in LoreFileDependencyAddArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_dependency_add(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_dependency_add(
        in LoreGlobalArgs globals,
        in LoreFileDependencyAddArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_dependency_add`.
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
    public static unsafe TaskCompletionSource<int> LoreFileDependencyAddAsync(
        in LoreGlobalArgs globals,
        in LoreFileDependencyAddArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_dependency_add_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_dependency_add_async(
        in LoreGlobalArgs globals,
        in LoreFileDependencyAddArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileDependencyRemove(
        in LoreGlobalArgs globals,
        in LoreFileDependencyRemoveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_dependency_remove(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_dependency_remove(
        in LoreGlobalArgs globals,
        in LoreFileDependencyRemoveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_dependency_remove`.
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
    public static unsafe TaskCompletionSource<int> LoreFileDependencyRemoveAsync(
        in LoreGlobalArgs globals,
        in LoreFileDependencyRemoveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_dependency_remove_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_dependency_remove_async(
        in LoreGlobalArgs globals,
        in LoreFileDependencyRemoveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreFileDependencyList(
        in LoreGlobalArgs globals,
        in LoreFileDependencyListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_file_dependency_list(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_file_dependency_list(
        in LoreGlobalArgs globals,
        in LoreFileDependencyListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_file_dependency_list`.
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
    public static unsafe TaskCompletionSource<int> LoreFileDependencyListAsync(
        in LoreGlobalArgs globals,
        in LoreFileDependencyListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_file_dependency_list_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_file_dependency_list_async(
        in LoreGlobalArgs globals,
        in LoreFileDependencyListArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLockFileAcquire(
        in LoreGlobalArgs globals,
        in LoreLockFileAcquireArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_lock_file_acquire(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_lock_file_acquire(
        in LoreGlobalArgs globals,
        in LoreLockFileAcquireArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_lock_file_acquire`.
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
    public static unsafe TaskCompletionSource<int> LoreLockFileAcquireAsync(
        in LoreGlobalArgs globals,
        in LoreLockFileAcquireArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_lock_file_acquire_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_lock_file_acquire_async(
        in LoreGlobalArgs globals,
        in LoreLockFileAcquireArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLockFileStatus(
        in LoreGlobalArgs globals,
        in LoreLockFileStatusArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_lock_file_status(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_lock_file_status(
        in LoreGlobalArgs globals,
        in LoreLockFileStatusArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_lock_file_status`.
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
    public static unsafe TaskCompletionSource<int> LoreLockFileStatusAsync(
        in LoreGlobalArgs globals,
        in LoreLockFileStatusArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_lock_file_status_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_lock_file_status_async(
        in LoreGlobalArgs globals,
        in LoreLockFileStatusArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLockFileQuery(
        in LoreGlobalArgs globals,
        in LoreLockFileQueryArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_lock_file_query(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_lock_file_query(
        in LoreGlobalArgs globals,
        in LoreLockFileQueryArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_lock_file_query`.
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
    public static unsafe TaskCompletionSource<int> LoreLockFileQueryAsync(
        in LoreGlobalArgs globals,
        in LoreLockFileQueryArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_lock_file_query_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_lock_file_query_async(
        in LoreGlobalArgs globals,
        in LoreLockFileQueryArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLockFileRelease(
        in LoreGlobalArgs globals,
        in LoreLockFileReleaseArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_lock_file_release(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_lock_file_release(
        in LoreGlobalArgs globals,
        in LoreLockFileReleaseArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_lock_file_release`.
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
    public static unsafe TaskCompletionSource<int> LoreLockFileReleaseAsync(
        in LoreGlobalArgs globals,
        in LoreLockFileReleaseArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_lock_file_release_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_lock_file_release_async(
        in LoreGlobalArgs globals,
        in LoreLockFileReleaseArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLinkAdd(
        in LoreGlobalArgs globals,
        in LoreLinkAddArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_link_add(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_link_add(
        in LoreGlobalArgs globals,
        in LoreLinkAddArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_link_add`.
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
    public static unsafe TaskCompletionSource<int> LoreLinkAddAsync(
        in LoreGlobalArgs globals,
        in LoreLinkAddArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_link_add_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_link_add_async(
        in LoreGlobalArgs globals,
        in LoreLinkAddArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLinkRemove(
        in LoreGlobalArgs globals,
        in LoreLinkRemoveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_link_remove(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_link_remove(
        in LoreGlobalArgs globals,
        in LoreLinkRemoveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_link_remove`.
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
    public static unsafe TaskCompletionSource<int> LoreLinkRemoveAsync(
        in LoreGlobalArgs globals,
        in LoreLinkRemoveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_link_remove_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_link_remove_async(
        in LoreGlobalArgs globals,
        in LoreLinkRemoveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLinkList(
        in LoreGlobalArgs globals,
        in LoreLinkListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_link_list(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_link_list(
        in LoreGlobalArgs globals,
        in LoreLinkListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_link_list`.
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
    public static unsafe TaskCompletionSource<int> LoreLinkListAsync(
        in LoreGlobalArgs globals,
        in LoreLinkListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_link_list_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_link_list_async(
        in LoreGlobalArgs globals,
        in LoreLinkListArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLinkUpdate(
        in LoreGlobalArgs globals,
        in LoreLinkUpdateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_link_update(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_link_update(
        in LoreGlobalArgs globals,
        in LoreLinkUpdateArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_link_update`.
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
    public static unsafe TaskCompletionSource<int> LoreLinkUpdateAsync(
        in LoreGlobalArgs globals,
        in LoreLinkUpdateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_link_update_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_link_update_async(
        in LoreGlobalArgs globals,
        in LoreLinkUpdateArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryClone(
        in LoreGlobalArgs globals,
        in LoreRepositoryCloneArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_clone(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_clone(
        in LoreGlobalArgs globals,
        in LoreRepositoryCloneArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_clone`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryCloneAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryCloneArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_clone_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_clone_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryCloneArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryInfo(
        in LoreGlobalArgs globals,
        in LoreRepositoryInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_info(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_info(
        in LoreGlobalArgs globals,
        in LoreRepositoryInfoArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_info`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryInfoAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_info_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_info_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryInfoArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryDump(
        in LoreGlobalArgs globals,
        in LoreRepositoryDumpArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_dump(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_dump(
        in LoreGlobalArgs globals,
        in LoreRepositoryDumpArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_dump`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryDumpAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryDumpArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_dump_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_dump_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryDumpArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryCreate(
        in LoreGlobalArgs globals,
        in LoreRepositoryCreateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_create(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_create(
        in LoreGlobalArgs globals,
        in LoreRepositoryCreateArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_create`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryCreateAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryCreateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_create_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_create_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryCreateArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryFlush(
        in LoreGlobalArgs globals,
        in LoreRepositoryFlushArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_flush(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_flush(
        in LoreGlobalArgs globals,
        in LoreRepositoryFlushArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_flush`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryFlushAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryFlushArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_flush_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_flush_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryFlushArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryGc(
        in LoreGlobalArgs globals,
        in LoreRepositoryGcArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_gc(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_gc(
        in LoreGlobalArgs globals,
        in LoreRepositoryGcArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_gc`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryGcAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryGcArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_gc_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_gc_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryGcArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryRelease(
        in LoreGlobalArgs globals,
        in LoreRepositoryReleaseArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_release(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_release(
        in LoreGlobalArgs globals,
        in LoreRepositoryReleaseArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_release`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryReleaseAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryReleaseArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_release_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_release_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryReleaseArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLayerAdd(
        in LoreGlobalArgs globals,
        in LoreLayerAddArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_layer_add(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_layer_add(
        in LoreGlobalArgs globals,
        in LoreLayerAddArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_layer_add`.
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
    public static unsafe TaskCompletionSource<int> LoreLayerAddAsync(
        in LoreGlobalArgs globals,
        in LoreLayerAddArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_layer_add_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_layer_add_async(
        in LoreGlobalArgs globals,
        in LoreLayerAddArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLayerRemove(
        in LoreGlobalArgs globals,
        in LoreLayerRemoveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_layer_remove(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_layer_remove(
        in LoreGlobalArgs globals,
        in LoreLayerRemoveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_layer_remove`.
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
    public static unsafe TaskCompletionSource<int> LoreLayerRemoveAsync(
        in LoreGlobalArgs globals,
        in LoreLayerRemoveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_layer_remove_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_layer_remove_async(
        in LoreGlobalArgs globals,
        in LoreLayerRemoveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreLayerList(
        in LoreGlobalArgs globals,
        in LoreLayerListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_layer_list(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_layer_list(
        in LoreGlobalArgs globals,
        in LoreLayerListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_layer_list`.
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
    public static unsafe TaskCompletionSource<int> LoreLayerListAsync(
        in LoreGlobalArgs globals,
        in LoreLayerListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_layer_list_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_layer_list_async(
        in LoreGlobalArgs globals,
        in LoreLayerListArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryList(
        in LoreGlobalArgs globals,
        in LoreRepositoryListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_list(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_list(
        in LoreGlobalArgs globals,
        in LoreRepositoryListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_list`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryListAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_list_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_list_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryListArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryStatus(
        in LoreGlobalArgs globals,
        in LoreRepositoryStatusArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_status(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_status(
        in LoreGlobalArgs globals,
        in LoreRepositoryStatusArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_status`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryStatusAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryStatusArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_status_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_status_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryStatusArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryStoreImmutableQuery(
        in LoreGlobalArgs globals,
        in LoreRepositoryStoreImmutableQueryArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_store_immutable_query(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_store_immutable_query(
        in LoreGlobalArgs globals,
        in LoreRepositoryStoreImmutableQueryArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_store_immutable_query`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryStoreImmutableQueryAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryStoreImmutableQueryArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_store_immutable_query_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_store_immutable_query_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryStoreImmutableQueryArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRepositoryVerifyState(
        in LoreGlobalArgs globals,
        in LoreRepositoryVerifyStateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_verify_state(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_verify_state(
        in LoreGlobalArgs globals,
        in LoreRepositoryVerifyStateArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_verify_state`.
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
    public static unsafe TaskCompletionSource<int> LoreRepositoryVerifyStateAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryVerifyStateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_verify_state_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_verify_state_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryVerifyStateArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionCommit(
        in LoreGlobalArgs globals,
        in LoreRevisionCommitArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_commit(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_commit(
        in LoreGlobalArgs globals,
        in LoreRevisionCommitArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_commit`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionCommitAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionCommitArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_commit_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_commit_async(
        in LoreGlobalArgs globals,
        in LoreRevisionCommitArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionAmend(
        in LoreGlobalArgs globals,
        in LoreRevisionAmendArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_amend(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_amend(
        in LoreGlobalArgs globals,
        in LoreRevisionAmendArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_amend`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionAmendAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionAmendArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_amend_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_amend_async(
        in LoreGlobalArgs globals,
        in LoreRevisionAmendArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionInfo(
        in LoreGlobalArgs globals,
        in LoreRevisionInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_info(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_info(
        in LoreGlobalArgs globals,
        in LoreRevisionInfoArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_info`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionInfoAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_info_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_info_async(
        in LoreGlobalArgs globals,
        in LoreRevisionInfoArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionDiff(
        in LoreGlobalArgs globals,
        in LoreRevisionDiffArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_diff(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_diff(
        in LoreGlobalArgs globals,
        in LoreRevisionDiffArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_diff`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionDiffAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionDiffArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_diff_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_diff_async(
        in LoreGlobalArgs globals,
        in LoreRevisionDiffArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionFind(
        in LoreGlobalArgs globals,
        in LoreRevisionFindArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_find(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_find(
        in LoreGlobalArgs globals,
        in LoreRevisionFindArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_find`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionFindAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionFindArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_find_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_find_async(
        in LoreGlobalArgs globals,
        in LoreRevisionFindArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionHistory(
        in LoreGlobalArgs globals,
        in LoreRevisionHistoryArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_history(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_history(
        in LoreGlobalArgs globals,
        in LoreRevisionHistoryArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_history`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionHistoryAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionHistoryArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_history_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_history_async(
        in LoreGlobalArgs globals,
        in LoreRevisionHistoryArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionRestore(
        in LoreGlobalArgs globals,
        in LoreRevisionRestoreArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_restore(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_restore(
        in LoreGlobalArgs globals,
        in LoreRevisionRestoreArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_restore`.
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
    * | `LORE_EVENT_REVISION_RESTORE_SYNC_BEGIN` | `lore_revision_restore_sync_begin_event_data_t` | Emitted when sync begins |
    * | `LORE_EVENT_REVISION_RESTORE_SYNC_END` | `lore_revision_restore_sync_end_event_data_t` | Emitted when sync completes |
    * | `LORE_EVENT_REVISION_COMMIT_BEGIN` | `lore_revision_commit_begin_event_data_t` | Emitted when auto-commit of restored revision starts |
    * | `LORE_EVENT_REVISION_COMMIT_PROGRESS` | `lore_revision_commit_progress_event_data_t` | Emitted during auto-commit |
    * | `LORE_EVENT_REVISION_COMMIT_END` | `lore_revision_commit_end_event_data_t` | Emitted when auto-commit completes |
    * | `LORE_EVENT_REVISION_COMMIT_REVISION` | `lore_revision_commit_revision_event_data_t` | Emitted with the committed restored revision |
    * | `LORE_EVENT_REVISION_SYNC_PROGRESS` | `lore_revision_sync_progress_event_data_t` | Emitted during changes realization |
    * | `LORE_EVENT_METADATA` | `lore_metadata_event_data_t` | Emitted for metadata of the restored revision |
    * | `LORE_EVENT_FRAGMENT_WRITE` | `lore_fragment_write_event_data_t` | Emitted for fragments written during restore commit |
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRevisionRestoreAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionRestoreArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_restore_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_restore_async(
        in LoreGlobalArgs globals,
        in LoreRevisionRestoreArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionMetadataClear(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataClearArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_metadata_clear(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_metadata_clear(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataClearArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_metadata_clear`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionMetadataClearAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataClearArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_metadata_clear_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_metadata_clear_async(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataClearArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionMetadataGet(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_metadata_get(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_metadata_get(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataGetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_metadata_get`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionMetadataGetAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_metadata_get_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_metadata_get_async(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataGetArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionMetadataList(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_metadata_list(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_metadata_list(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_metadata_list`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionMetadataListAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_metadata_list_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_metadata_list_async(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataListArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionMetadataSet(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataSetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_metadata_set(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_metadata_set(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataSetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_metadata_set`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionMetadataSetAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataSetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_metadata_set_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_metadata_set_async(
        in LoreGlobalArgs globals,
        in LoreRevisionMetadataSetArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionSync(
        in LoreGlobalArgs globals,
        in LoreRevisionSyncArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_sync(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_sync(
        in LoreGlobalArgs globals,
        in LoreRevisionSyncArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_sync`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionSyncAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionSyncArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_sync_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_sync_async(
        in LoreGlobalArgs globals,
        in LoreRevisionSyncArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionRevert(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_revert(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_revert(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_revert`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionRevertAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_revert_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_revert_async(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionRevertAbort(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertAbortArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_revert_abort(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_revert_abort(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertAbortArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_revert_abort`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionRevertAbortAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertAbortArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_revert_abort_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_revert_abort_async(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertAbortArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionRevertUnresolve(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertUnresolveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_revert_unresolve(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_revert_unresolve(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertUnresolveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_revert_unresolve`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionRevertUnresolveAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertUnresolveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_revert_unresolve_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_revert_unresolve_async(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertUnresolveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionRevertRestart(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertRestartArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_revert_restart(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_revert_restart(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertRestartArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_revert_restart`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionRevertRestartAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertRestartArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_revert_restart_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_revert_restart_async(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertRestartArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionRevertResolve(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_revert_resolve(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_revert_resolve(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_revert_resolve`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionRevertResolveAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_revert_resolve_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_revert_resolve_async(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionRevertResolveMine(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveMineArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_revert_resolve_mine(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_revert_resolve_mine(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveMineArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_revert_resolve_mine`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionRevertResolveMineAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveMineArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_revert_resolve_mine_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_revert_resolve_mine_async(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveMineArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionRevertResolveTheirs(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveTheirsArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_revert_resolve_theirs(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_revert_resolve_theirs(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveTheirsArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_revision_revert_resolve_theirs`.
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
    public static unsafe TaskCompletionSource<int> LoreRevisionRevertResolveTheirsAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveTheirsArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_revert_resolve_theirs_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_revert_resolve_theirs_async(
        in LoreGlobalArgs globals,
        in LoreRevisionRevertResolveTheirsArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreSharedStoreCreate(
        in LoreGlobalArgs globals,
        in LoreSharedStoreCreateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_shared_store_create(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_shared_store_create(
        in LoreGlobalArgs globals,
        in LoreSharedStoreCreateArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Create a new shared store at the specified path (async).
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
    public static unsafe TaskCompletionSource<int> LoreSharedStoreCreateAsync(
        in LoreGlobalArgs globals,
        in LoreSharedStoreCreateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_shared_store_create_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_shared_store_create_async(
        in LoreGlobalArgs globals,
        in LoreSharedStoreCreateArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreSharedStoreInfo(
        in LoreGlobalArgs globals,
        in LoreSharedStoreInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_shared_store_info(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_shared_store_info(
        in LoreGlobalArgs globals,
        in LoreSharedStoreInfoArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Retrieve the path of the configured default shared store (async).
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
    public static unsafe TaskCompletionSource<int> LoreSharedStoreInfoAsync(
        in LoreGlobalArgs globals,
        in LoreSharedStoreInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_shared_store_info_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_shared_store_info_async(
        in LoreGlobalArgs globals,
        in LoreSharedStoreInfoArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreSharedStoreSetUseAutomatically(
        in LoreGlobalArgs globals,
        in LoreSharedStoreSetUseAutomaticallyArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_shared_store_set_use_automatically(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_shared_store_set_use_automatically(
        in LoreGlobalArgs globals,
        in LoreSharedStoreSetUseAutomaticallyArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Set whether to automatically use the shared store (async).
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
    public static unsafe TaskCompletionSource<int> LoreSharedStoreSetUseAutomaticallyAsync(
        in LoreGlobalArgs globals,
        in LoreSharedStoreSetUseAutomaticallyArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_shared_store_set_use_automatically_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_shared_store_set_use_automatically_async(
        in LoreGlobalArgs globals,
        in LoreSharedStoreSetUseAutomaticallyArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreStorageOpen(
        in LoreGlobalArgs globals,
        in LoreStorageOpenArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_open(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_open(
        in LoreGlobalArgs globals,
        in LoreStorageOpenArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Open a content-addressed storage handle (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageOpenAsync(
        in LoreGlobalArgs globals,
        in LoreStorageOpenArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_open_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_open_async(
        in LoreGlobalArgs globals,
        in LoreStorageOpenArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreStoragePut(
        in LoreGlobalArgs globals,
        in LoreStoragePutArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_put(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_put(
        in LoreGlobalArgs globals,
        in LoreStoragePutArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Store one or more content-addressed buffers (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStoragePutAsync(
        in LoreGlobalArgs globals,
        in LoreStoragePutArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_put_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_put_async(
        in LoreGlobalArgs globals,
        in LoreStoragePutArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreStorageGet(
        in LoreGlobalArgs globals,
        in LoreStorageGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_get(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_get(
        in LoreGlobalArgs globals,
        in LoreStorageGetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Read one or more content-addressed buffers (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageGetAsync(
        in LoreGlobalArgs globals,
        in LoreStorageGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_get_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_get_async(
        in LoreGlobalArgs globals,
        in LoreStorageGetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Release a content-addressed storage handle.
    *
    * Subsequent calls against the same handle return `InvalidArguments`.
    * Close does not block on the flush it spawns — `Complete` fires after
    * the in-flight counter drains, not after the flush finishes.
    * </summary>
    */
    public static unsafe int LoreStorageClose(
        in LoreGlobalArgs globals,
        in LoreStorageCloseArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_close(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_close(
        in LoreGlobalArgs globals,
        in LoreStorageCloseArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Release a content-addressed storage handle (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageCloseAsync(
        in LoreGlobalArgs globals,
        in LoreStorageCloseArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_close_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_close_async(
        in LoreGlobalArgs globals,
        in LoreStorageCloseArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Flush pending writes through the handle's stores.
    *
    * On disk-backed stores this performs an fsync honoring `globals.sync_data`.
    * On in-memory stores the underlying flush is a no-op and the call still
    * completes with `status: 0`.
    * </summary>
    */
    public static unsafe int LoreStorageFlush(
        in LoreGlobalArgs globals,
        in LoreStorageFlushArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_flush(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_flush(
        in LoreGlobalArgs globals,
        in LoreStorageFlushArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Flush pending writes through the handle's stores (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageFlushAsync(
        in LoreGlobalArgs globals,
        in LoreStorageFlushArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_flush_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_flush_async(
        in LoreGlobalArgs globals,
        in LoreStorageFlushArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreStorageGetMetadata(
        in LoreGlobalArgs globals,
        in LoreStorageGetMetadataArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_get_metadata(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_get_metadata(
        in LoreGlobalArgs globals,
        in LoreStorageGetMetadataArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Fetch fragment metadata for one or more addresses (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageGetMetadataAsync(
        in LoreGlobalArgs globals,
        in LoreStorageGetMetadataArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_get_metadata_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_get_metadata_async(
        in LoreGlobalArgs globals,
        in LoreStorageGetMetadataArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Delete one or more `(partition, address)` entries from the store.
    *
    * Idempotent on absent items; emits one `OBLITERATE_ITEM_COMPLETE` event
    * per item carrying `local_success` / `remote_success` / `error_code`.
    * </summary>
    */
    public static unsafe int LoreStorageObliterate(
        in LoreGlobalArgs globals,
        in LoreStorageObliterateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_obliterate(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_obliterate(
        in LoreGlobalArgs globals,
        in LoreStorageObliterateArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Delete content (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageObliterateAsync(
        in LoreGlobalArgs globals,
        in LoreStorageObliterateArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_obliterate_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_obliterate_async(
        in LoreGlobalArgs globals,
        in LoreStorageObliterateArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreStorageMutableLoad(
        in LoreGlobalArgs globals,
        in LoreStorageMutableLoadArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_mutable_load(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_mutable_load(
        in LoreGlobalArgs globals,
        in LoreStorageMutableLoadArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Read one or more mutable key values (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageMutableLoadAsync(
        in LoreGlobalArgs globals,
        in LoreStorageMutableLoadArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_mutable_load_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_mutable_load_async(
        in LoreGlobalArgs globals,
        in LoreStorageMutableLoadArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreStorageMutableStore(
        in LoreGlobalArgs globals,
        in LoreStorageMutableStoreArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_mutable_store(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_mutable_store(
        in LoreGlobalArgs globals,
        in LoreStorageMutableStoreArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Write one or more mutable key-value pairs (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageMutableStoreAsync(
        in LoreGlobalArgs globals,
        in LoreStorageMutableStoreArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_mutable_store_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_mutable_store_async(
        in LoreGlobalArgs globals,
        in LoreStorageMutableStoreArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreStorageMutableCompareAndSwap(
        in LoreGlobalArgs globals,
        in LoreStorageMutableCompareAndSwapArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_mutable_compare_and_swap(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_mutable_compare_and_swap(
        in LoreGlobalArgs globals,
        in LoreStorageMutableCompareAndSwapArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Conditionally swap one or more mutable key values (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageMutableCompareAndSwapAsync(
        in LoreGlobalArgs globals,
        in LoreStorageMutableCompareAndSwapArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_mutable_compare_and_swap_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_mutable_compare_and_swap_async(
        in LoreGlobalArgs globals,
        in LoreStorageMutableCompareAndSwapArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreStorageMutableList(
        in LoreGlobalArgs globals,
        in LoreStorageMutableListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_mutable_list(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_mutable_list(
        in LoreGlobalArgs globals,
        in LoreStorageMutableListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * List mutable key-value pairs (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageMutableListAsync(
        in LoreGlobalArgs globals,
        in LoreStorageMutableListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_mutable_list_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_mutable_list_async(
        in LoreGlobalArgs globals,
        in LoreStorageMutableListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Copy content from one partition to another within the same store.
    *
    * Same-partition source/target rejects with `INVALID_ARGUMENTS`. The
    * item's content hash is preserved; only the source address is carried
    * in the per-item event.
    * </summary>
    */
    public static unsafe int LoreStorageCopy(
        in LoreGlobalArgs globals,
        in LoreStorageCopyArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_copy(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_copy(
        in LoreGlobalArgs globals,
        in LoreStorageCopyArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Copy content (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageCopyAsync(
        in LoreGlobalArgs globals,
        in LoreStorageCopyArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_copy_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_copy_async(
        in LoreGlobalArgs globals,
        in LoreStorageCopyArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Read one or more files into the content-addressed store.
    *
    * Each item emits `LORE_EVENT_STORAGE_PUT_ITEM_COMPLETE` carrying the
    * computed address. Empty files short-circuit to the zero-hash address
    * without opening for read.
    * </summary>
    */
    public static unsafe int LoreStoragePutFile(
        in LoreGlobalArgs globals,
        in LoreStoragePutFileArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_put_file(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_put_file(
        in LoreGlobalArgs globals,
        in LoreStoragePutFileArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Read files into the store (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStoragePutFileAsync(
        in LoreGlobalArgs globals,
        in LoreStoragePutFileArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_put_file_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_put_file_async(
        in LoreGlobalArgs globals,
        in LoreStoragePutFileArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreStorageGetFile(
        in LoreGlobalArgs globals,
        in LoreStorageGetFileArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_get_file(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_get_file(
        in LoreGlobalArgs globals,
        in LoreStorageGetFileArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Write content to file (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageGetFileAsync(
        in LoreGlobalArgs globals,
        in LoreStorageGetFileArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_get_file_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_get_file_async(
        in LoreGlobalArgs globals,
        in LoreStorageGetFileArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreStorageUpload(
        in LoreGlobalArgs globals,
        in LoreStorageUploadArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_storage_upload(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_storage_upload(
        in LoreGlobalArgs globals,
        in LoreStorageUploadArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Upload deferred content (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreStorageUploadAsync(
        in LoreGlobalArgs globals,
        in LoreStorageUploadArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_storage_upload_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_storage_upload_async(
        in LoreGlobalArgs globals,
        in LoreStorageUploadArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreServiceStart(
        in LoreGlobalArgs globals,
        in LoreServiceStartArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_service_start(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_service_start(
        in LoreGlobalArgs globals,
        in LoreServiceStartArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_service_start`.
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
    public static unsafe TaskCompletionSource<int> LoreServiceStartAsync(
        in LoreGlobalArgs globals,
        in LoreServiceStartArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_service_start_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_service_start_async(
        in LoreGlobalArgs globals,
        in LoreServiceStartArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreServiceStop(
        in LoreGlobalArgs globals,
        in LoreServiceStopArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_service_stop(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_service_stop(
        in LoreGlobalArgs globals,
        in LoreServiceStopArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_service_stop`.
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
    public static unsafe TaskCompletionSource<int> LoreServiceStopAsync(
        in LoreGlobalArgs globals,
        in LoreServiceStopArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_service_stop_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_service_stop_async(
        in LoreGlobalArgs globals,
        in LoreServiceStopArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreNotificationSubscribe(
        in LoreGlobalArgs globals,
        in LoreNotificationSubscribeArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_notification_subscribe(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_notification_subscribe(
        in LoreGlobalArgs globals,
        in LoreNotificationSubscribeArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_notification_subscribe`.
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
    public static unsafe TaskCompletionSource<int> LoreNotificationSubscribeAsync(
        in LoreGlobalArgs globals,
        in LoreNotificationSubscribeArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_notification_subscribe_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_notification_subscribe_async(
        in LoreGlobalArgs globals,
        in LoreNotificationSubscribeArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreNotificationUnsubscribe(
        in LoreGlobalArgs globals,
        in LoreNotificationUnsubscribeArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_notification_unsubscribe(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_notification_unsubscribe(
        in LoreGlobalArgs globals,
        in LoreNotificationUnsubscribeArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_notification_unsubscribe`.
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
    public static unsafe TaskCompletionSource<int> LoreNotificationUnsubscribeAsync(
        in LoreGlobalArgs globals,
        in LoreNotificationUnsubscribeArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_notification_unsubscribe_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_notification_unsubscribe_async(
        in LoreGlobalArgs globals,
        in LoreNotificationUnsubscribeArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Retrieve repository metadata. Reads a single key, or all entries when no
    * key is given.
    * </summary>
    */
    public static unsafe int LoreRepositoryMetadataGet(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_metadata_get(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_metadata_get(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataGetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_metadata_get`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRepositoryMetadataGetAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_metadata_get_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_metadata_get_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataGetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Set repository metadata key-value pairs.
    * </summary>
    */
    public static unsafe int LoreRepositoryMetadataSet(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataSetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_metadata_set(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_metadata_set(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataSetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_metadata_set`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRepositoryMetadataSetAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataSetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_metadata_set_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_metadata_set_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataSetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Clear repository metadata keys. Clears all user-defined keys when none are
    * given.
    * </summary>
    */
    public static unsafe int LoreRepositoryMetadataClear(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataClearArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_metadata_clear(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_metadata_clear(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataClearArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_metadata_clear`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRepositoryMetadataClearAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataClearArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_metadata_clear_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_metadata_clear_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryMetadataClearArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * List the tracked instances of the repository.
    * </summary>
    */
    public static unsafe int LoreRepositoryInstanceList(
        in LoreGlobalArgs globals,
        in LoreRepositoryInstanceListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_instance_list(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_instance_list(
        in LoreGlobalArgs globals,
        in LoreRepositoryInstanceListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_instance_list`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRepositoryInstanceListAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryInstanceListArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_instance_list_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_instance_list_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryInstanceListArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Remove stale instances of the repository that are no longer present.
    * </summary>
    */
    public static unsafe int LoreRepositoryInstancePrune(
        in LoreGlobalArgs globals,
        in LoreRepositoryInstancePruneArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_instance_prune(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_instance_prune(
        in LoreGlobalArgs globals,
        in LoreRepositoryInstancePruneArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_instance_prune`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRepositoryInstancePruneAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryInstancePruneArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_instance_prune_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_instance_prune_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryInstancePruneArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Update the recorded path of the current repository instance to its present
    * location.
    * </summary>
    */
    public static unsafe int LoreRepositoryUpdatePath(
        in LoreGlobalArgs globals,
        in LoreRepositoryUpdatePathArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_update_path(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_update_path(
        in LoreGlobalArgs globals,
        in LoreRepositoryUpdatePathArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_update_path`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRepositoryUpdatePathAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryUpdatePathArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_update_path_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_update_path_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryUpdatePathArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Read a configuration value of the current repository by key.
    * </summary>
    */
    public static unsafe int LoreRepositoryConfigGet(
        in LoreGlobalArgs globals,
        in LoreRepositoryConfigGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_repository_config_get(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_repository_config_get(
        in LoreGlobalArgs globals,
        in LoreRepositoryConfigGetArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Asynchronous version of `lore_repository_config_get`.
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRepositoryConfigGetAsync(
        in LoreGlobalArgs globals,
        in LoreRepositoryConfigGetArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_repository_config_get_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_repository_config_get_async(
        in LoreGlobalArgs globals,
        in LoreRepositoryConfigGetArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionTreeLoad(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeLoadArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_tree_load(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_tree_load(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeLoadArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Open a memory-based revision tree handle (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRevisionTreeLoadAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeLoadArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_tree_load_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_tree_load_async(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeLoadArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionTreeClose(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeCloseArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_tree_close(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_tree_close(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeCloseArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Release a memory-based revision tree handle (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRevisionTreeCloseAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeCloseArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_tree_close_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_tree_close_async(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeCloseArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionTreeResolvePath(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeResolvePathArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_tree_resolve_path(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_tree_resolve_path(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeResolvePathArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Resolve a UTF-8 path against a loaded revision tree (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRevisionTreeResolvePathAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeResolvePathArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_tree_resolve_path_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_tree_resolve_path_async(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeResolvePathArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Stream the children of a directory node in a loaded revision tree.
    *
    * | Terminal event                       | Payload                                | Notes                                                          |
    * |--------------------------------------|----------------------------------------|----------------------------------------------------------------|
    * | `LORE_EVENT_REVISION_TREE_CHILD`     | `lore_revision_tree_child_event_data_t` | One per child; an empty directory emits none before `Complete` |
    * </summary>
    */
    public static unsafe int LoreRevisionTreeListChildren(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeListChildrenArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_tree_list_children(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_tree_list_children(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeListChildrenArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Stream the children of a directory node (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRevisionTreeListChildrenAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeListChildrenArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_tree_list_children_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_tree_list_children_async(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeListChildrenArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Fetch the per-node record for a single node id in a loaded revision tree.
    *
    * | Terminal event                          | Payload                                     | Notes                                                          |
    * |-----------------------------------------|---------------------------------------------|----------------------------------------------------------------|
    * | `LORE_EVENT_REVISION_TREE_NODE_INFO`    | `lore_revision_tree_node_info_event_data_t` | Carries the node record, uniform across every node id (revision metadata: `lore_revision_tree_info`) |
    * </summary>
    */
    public static unsafe int LoreRevisionTreeNodeInfo(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeNodeInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_tree_node_info(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_tree_node_info(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeNodeInfoArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Fetch the per-node record for a single node id (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRevisionTreeNodeInfoAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeNodeInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_tree_node_info_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_tree_node_info_async(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeNodeInfoArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionTreeInfo(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_tree_info(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_tree_info(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeInfoArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Fetch the loaded revision's record-level metadata (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRevisionTreeInfoAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeInfoArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_tree_info_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_tree_info_async(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeInfoArgs args,
        _LoreEventCallbackConfig callback
    );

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
    public static unsafe int LoreRevisionTreeNodePath(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeNodePathArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());

        if (!handles.TryAdd(handleId, (callback.UserContext, null)))
        {
            Console.Error.WriteLine("Colliding callback handle.");
            callbackHandle.Free();
            return 4;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        return lore_revision_tree_node_path(globals, args, internalCallback);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_revision_tree_node_path(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeNodePathArgs args,
        _LoreEventCallbackConfig callback
    );

    /**
    * <summary>
    * Reconstruct the full UTF-8 path for a node id (async variant).
    * </summary>
    */
    public static unsafe TaskCompletionSource<int> LoreRevisionTreeNodePathAsync(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeNodePathArgs args,
        LoreEventCallbackConfig callback
    )
    {
        var callbackHandle = GCHandle.Alloc(callback.Func);
        var handleId = unchecked((ulong)GCHandle.ToIntPtr(callbackHandle).ToInt64());
        var taskCompletionSource = new TaskCompletionSource<int>();

        if (!handles.TryAdd(handleId, (callback.UserContext, taskCompletionSource)))
        {
            taskCompletionSource.SetException(
                new InvalidOperationException("Colliding callback handle.")
            );
            callbackHandle.Free();
            return taskCompletionSource;
        }

        var internalCallback = new _LoreEventCallbackConfig
        {
            userContext = handleId,
            func = InternalEventHandler,
        };

        lore_revision_tree_node_path_async(globals, args, internalCallback);
        return taskCompletionSource;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void lore_revision_tree_node_path_async(
        in LoreGlobalArgs globals,
        in LoreRevisionTreeNodePathArgs args,
        _LoreEventCallbackConfig callback
    );

    public static unsafe int LoreLogConfigure(in LoreLogConfig logConfig)
    {
        return lore_log_configure(logConfig);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_log_configure(in LoreLogConfig logConfig);

    public static unsafe int LoreSetThreadLimit(nuint count)
    {
        return lore_set_thread_limit(count);
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_set_thread_limit(nuint count);

    public static unsafe int LoreShutdown()
    {
        return lore_shutdown();
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int lore_shutdown();

    public static string LoreVersion()
    {
        var ptr = lore_version();
        var version = Marshal.PtrToStringUTF8(ptr);
        return version ?? string.Empty;
    }

    [DllImport(LORELIB, CallingConvention = CallingConvention.Cdecl)]
    internal static extern IntPtr lore_version();
}
}
