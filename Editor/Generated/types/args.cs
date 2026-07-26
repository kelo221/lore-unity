// Copyright Epic Games, Inc. All Rights Reserved.
// This file is generated, do not modify it here, it may be overwritten

namespace LoreVcs.Types.Args
{

using System;
using System.Runtime.InteropServices;
using LoreVcs.Types;
using LoreVcs.Types.Enums;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreGlobalArgs : IDisposable
{
    private LoreString repository_path;

    private LoreString correlation_id;

    private LoreString identity;

    private byte force;

    private byte offline;

    private byte local;

    private byte remote;

    private byte dry_run;

    private byte no_atime;

    private uint max_connections;

    private uint search_limit;

    private byte search_nearest;

    private byte no_gc;

    private byte in_memory;

    private ulong file_count_limit;

    private ulong file_size_limit;

    private ulong compress_task_limit;

    private byte store_keep_alive;

    private ulong store_keep_alive_seconds;

    private byte sync_data;

    private byte cache;

    /**
    * <summary>
    * Repository path
    * </summary>
    */
    public string RepositoryPath
    {
        set
        {
            repository_path.Dispose();
            repository_path = value;
        }
        get => LoreString.ToNative(repository_path);
    }

    /**
    * <summary>
    * Correlation ID
    * </summary>
    */
    public string CorrelationId
    {
        set
        {
            correlation_id.Dispose();
            correlation_id = value;
        }
        get => LoreString.ToNative(correlation_id);
    }

    /**
    * <summary>
    * Identity to use
    * </summary>
    */
    public string Identity
    {
        set
        {
            identity.Dispose();
            identity = value;
        }
        get => LoreString.ToNative(identity);
    }

    /**
    * <summary>
    * Force the operation if possible
    * </summary>
    */
    public bool Force
    {
        set => force = Convert.ToByte(value);
        get => Convert.ToBoolean(force);
    }

    /**
    * <summary>
    * Run operation without connecting to server
    * </summary>
    */
    public bool Offline
    {
        set => offline = Convert.ToByte(value);
        get => Convert.ToBoolean(offline);
    }

    /**
    * <summary>
    * Use only local data
    * </summary>
    */
    public bool Local
    {
        set => local = Convert.ToByte(value);
        get => Convert.ToBoolean(local);
    }

    /**
    * <summary>
    * Use only remote data
    * </summary>
    */
    public bool Remote
    {
        set => remote = Convert.ToByte(value);
        get => Convert.ToBoolean(remote);
    }

    /**
    * <summary>
    * Dry run mode, only report what would have been changed and perform no changes to local file system
    * </summary>
    */
    public bool DryRun
    {
        set => dry_run = Convert.ToByte(value);
        get => Convert.ToBoolean(dry_run);
    }

    /**
    * <summary>
    * Avoid recording last access timestamps in the data stores
    * </summary>
    */
    public bool NoAtime
    {
        set => no_atime = Convert.ToByte(value);
        get => Convert.ToBoolean(no_atime);
    }

    /**
    * <summary>
    * Maximum number of parallel connections for bulk data transfer
    * </summary>
    */
    public uint MaxConnections
    {
        set => max_connections = value;
        get => max_connections;
    }

    /**
    * <summary>
    * Search limit when iterating revisions
    * </summary>
    */
    public uint SearchLimit
    {
        set => search_limit = value;
        get => search_limit;
    }

    /**
    * <summary>
    * Allow matching to the nearest matching revision when a perfect match is not available
    * </summary>
    */
    public bool SearchNearest
    {
        set => search_nearest = Convert.ToByte(value);
        get => Convert.ToBoolean(search_nearest);
    }

    /**
    * <summary>
    * Prevent the automatic incremental/step GC for this operation; it otherwise runs in the background on write operations. `repository gc` always runs a full pass regardless
    * </summary>
    */
    public bool NoGc
    {
        set => no_gc = Convert.ToByte(value);
        get => Convert.ToBoolean(no_gc);
    }

    /**
    * <summary>
    * Use in-memory stores instead of file-backed stores. No store data is
* read from or written to the .urc/immutable/ and .urc/mutable/ directories.
    * </summary>
    */
    public bool InMemory
    {
        set => in_memory = Convert.ToByte(value);
        get => Convert.ToBoolean(in_memory);
    }

    /**
    * <summary>
    * Maximum number of files being processed in parallel
    * </summary>
    */
    public ulong FileCountLimit
    {
        set => file_count_limit = value;
        get => file_count_limit;
    }

    /**
    * <summary>
    * Maximum total size of all files being processed in parallel
    * </summary>
    */
    public ulong FileSizeLimit
    {
        set => file_size_limit = value;
        get => file_size_limit;
    }

    /**
    * <summary>
    * Maximum number of parallel compression tasks
    * </summary>
    */
    public ulong CompressTaskLimit
    {
        set => compress_task_limit = value;
        get => compress_task_limit;
    }

    /**
    * <summary>
    * Keep store references alive after a repository call completes to avoid
* repeated store open/close cycles for consecutive API calls in the same process.
    * </summary>
    */
    public bool StoreKeepAlive
    {
        set => store_keep_alive = Convert.ToByte(value);
        get => Convert.ToBoolean(store_keep_alive);
    }

    /**
    * <summary>
    * Duration in seconds to keep store references alive. Only used when
* `store_keep_alive` is set. 0 means use the default (10 seconds).
    * </summary>
    */
    public ulong StoreKeepAliveSeconds
    {
        set => store_keep_alive_seconds = value;
        get => store_keep_alive_seconds;
    }

    /**
    * <summary>
    * Force sync data to storage media during store flush
    * </summary>
    */
    public bool SyncData
    {
        set => sync_data = Convert.ToByte(value);
        get => Convert.ToBoolean(sync_data);
    }

    /**
    * <summary>
    * Cache fragment payloads fetched from remote in the local store. Without
* this only state fragments and fragments flagged for local cache priority
* are retained
    * </summary>
    */
    public bool Cache
    {
        set => cache = Convert.ToByte(value);
        get => Convert.ToBoolean(cache);
    }

    public void Dispose()
    {
        repository_path.Dispose();
        correlation_id.Dispose();
        identity.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreAuthUserInfoArgs : IDisposable
{
    private LoreStringArray user_ids;

    /**
    * <summary>
    * User IDs to resolve; empty resolves the current user locally
    * </summary>
    */
    public string[] UserIds
    {
        set
        {
            user_ids.Dispose();
            user_ids = value;
        }
        get => LoreStringArray.ToNative(user_ids);
    }

    public void Dispose()
    {
        user_ids.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreAuthLoginWithTokenArgs : IDisposable
{
    private LoreString remote_url;

    private LoreString token;

    private LoreString token_type;

    private LoreString auth_url;

    /**
    * <summary>
    * Remote URL; empty resolves from the repository config
    * </summary>
    */
    public string RemoteUrl
    {
        set
        {
            remote_url.Dispose();
            remote_url = value;
        }
        get => LoreString.ToNative(remote_url);
    }

    /**
    * <summary>
    * Authentication token
    * </summary>
    */
    public string Token
    {
        set
        {
            token.Dispose();
            token = value;
        }
        get => LoreString.ToNative(token);
    }

    /**
    * <summary>
    * Token type
    * </summary>
    */
    public string TokenType
    {
        set
        {
            token_type.Dispose();
            token_type = value;
        }
        get => LoreString.ToNative(token_type);
    }

    /**
    * <summary>
    * Auth service URL with scheme (e.g. `ucs-auth://auth.example.com`); used
* directly when non-empty, required when no remote URL is available
    * </summary>
    */
    public string AuthUrl
    {
        set
        {
            auth_url.Dispose();
            auth_url = value;
        }
        get => LoreString.ToNative(auth_url);
    }

    public void Dispose()
    {
        remote_url.Dispose();
        token.Dispose();
        token_type.Dispose();
        auth_url.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreAuthListArgs : IDisposable
{
    private byte with_token;

    /**
    * <summary>
    * Include the decrypted cached token in each identity
    * </summary>
    */
    public bool WithToken
    {
        set => with_token = Convert.ToByte(value);
        get => Convert.ToBoolean(with_token);
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreAuthLogoutArgs : IDisposable
{
    private LoreString auth_url;

    private LoreString resource;

    private LoreString user_id;

    /**
    * <summary>
    * Auth service URL; empty resolves from the repository
    * </summary>
    */
    public string AuthUrl
    {
        set
        {
            auth_url.Dispose();
            auth_url = value;
        }
        get => LoreString.ToNative(auth_url);
    }

    /**
    * <summary>
    * Resource ID (e.g. `urc-{id}`); empty removes all tokens for the auth URL
    * </summary>
    */
    public string Resource
    {
        set
        {
            resource.Dispose();
            resource = value;
        }
        get => LoreString.ToNative(resource);
    }

    /**
    * <summary>
    * User identity to remove; empty removes all identities
    * </summary>
    */
    public string UserId
    {
        set
        {
            user_id.Dispose();
            user_id = value;
        }
        get => LoreString.ToNative(user_id);
    }

    public void Dispose()
    {
        auth_url.Dispose();
        resource.Dispose();
        user_id.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreAuthClearArgs : IDisposable
{
    private byte _unused;

    public bool Unused
    {
        set => _unused = Convert.ToByte(value);
        get => Convert.ToBoolean(_unused);
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreAuthLocalUserInfoArgs : IDisposable
{
    private LoreString auth_endpoint;

    private LoreStringArray user_ids;

    private byte with_token;

    /**
    * <summary>
    * Auth service remote URL; empty resolves from the repository's remote environment
    * </summary>
    */
    public string AuthEndpoint
    {
        set
        {
            auth_endpoint.Dispose();
            auth_endpoint = value;
        }
        get => LoreString.ToNative(auth_endpoint);
    }

    /**
    * <summary>
    * User identities to resolve; empty resolves the current user
    * </summary>
    */
    public string[] UserIds
    {
        set
        {
            user_ids.Dispose();
            user_ids = value;
        }
        get => LoreStringArray.ToNative(user_ids);
    }

    /**
    * <summary>
    * Emit cached token details for identities with a local token
    * </summary>
    */
    public bool WithToken
    {
        set => with_token = Convert.ToByte(value);
        get => Convert.ToBoolean(with_token);
    }

    public void Dispose()
    {
        auth_endpoint.Dispose();
        user_ids.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreAuthLoginInteractiveArgs : IDisposable
{
    private LoreString remote_url;

    private byte no_browser;

    /**
    * <summary>
    * Remote URL; empty resolves from the repository config
    * </summary>
    */
    public string RemoteUrl
    {
        set
        {
            remote_url.Dispose();
            remote_url = value;
        }
        get => LoreString.ToNative(remote_url);
    }

    /**
    * <summary>
    * Emit the login URL instead of opening a browser
    * </summary>
    */
    public bool NoBrowser
    {
        set => no_browser = Convert.ToByte(value);
        get => Convert.ToBoolean(no_browser);
    }

    public void Dispose()
    {
        remote_url.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchCreateArgs : IDisposable
{
    private LoreString branch;

    private LoreString category;

    private LoreString id;

    /**
    * <summary>
    * Name of the branch
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Category of the branch
    * </summary>
    */
    public string Category
    {
        set
        {
            category.Dispose();
            category = value;
        }
        get => LoreString.ToNative(category);
    }

    /**
    * <summary>
    * Optional explicit branch ID (hex-encoded 16-byte context)
    * </summary>
    */
    public string Id
    {
        set
        {
            id.Dispose();
            id = value;
        }
        get => LoreString.ToNative(id);
    }

    public void Dispose()
    {
        branch.Dispose();
        category.Dispose();
        id.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchInfoArgs : IDisposable
{
    private LoreString branch;

    /**
    * <summary>
    * Name of the branch
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    public void Dispose()
    {
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchDiffArgs : IDisposable
{
    private LoreString source;

    private LoreString target;

    private LoreString path;

    private byte auto_resolve;

    /**
    * <summary>
    * Source branch name
    * </summary>
    */
    public string Source
    {
        set
        {
            source.Dispose();
            source = value;
        }
        get => LoreString.ToNative(source);
    }

    /**
    * <summary>
    * Target branch name
    * </summary>
    */
    public string Target
    {
        set
        {
            target.Dispose();
            target = value;
        }
        get => LoreString.ToNative(target);
    }

    /**
    * <summary>
    * Optional path in the repository to limit the diff to
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Attempt to auto resolve conflicts
    * </summary>
    */
    public bool AutoResolve
    {
        set => auto_resolve = Convert.ToByte(value);
        get => Convert.ToBoolean(auto_resolve);
    }

    public void Dispose()
    {
        source.Dispose();
        target.Dispose();
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchProtectArgs : IDisposable
{
    private LoreString branch;

    /**
    * <summary>
    * Name of the branch
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    public void Dispose()
    {
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchUnprotectArgs : IDisposable
{
    private LoreString branch;

    /**
    * <summary>
    * Name of the branch
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    public void Dispose()
    {
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchArchiveArgs : IDisposable
{
    private LoreString branch;

    /**
    * <summary>
    * Name of the branch
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    public void Dispose()
    {
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchListArgs : IDisposable
{
    private byte archived;

    /**
    * <summary>
    * Include archived local branches in listing
    * </summary>
    */
    public bool Archived
    {
        set => archived = Convert.ToByte(value);
        get => Convert.ToBoolean(archived);
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMergeAbortArgs : IDisposable
{
    private LoreString link;

    private byte ignore_links;

    /**
    * <summary>
    * Optional link path for link-scoped abort
    * </summary>
    */
    public string Link
    {
        set
        {
            link.Dispose();
            link = value;
        }
        get => LoreString.ToNative(link);
    }

    /**
    * <summary>
    * Abort only the main repository merge, keeping link pin updates
    * </summary>
    */
    public bool IgnoreLinks
    {
        set => ignore_links = Convert.ToByte(value);
        get => Convert.ToBoolean(ignore_links);
    }

    public void Dispose()
    {
        link.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMergeUnresolveArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Paths to mark unresolved
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMergeIntoArgs : IDisposable
{
    private LoreString branch;

    private LoreContext branch_id;

    private LoreString message;

    private LoreString link;

    private byte ignore_links;

    /**
    * <summary>
    * Name of the target branch to merge into
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * ID of the target branch to merge into
    * </summary>
    */
    public LoreContext BranchId
    {
        set => branch_id = value;
        get => branch_id;
    }

    /**
    * <summary>
    * Commit message for the auto-commit
    * </summary>
    */
    public string Message
    {
        set
        {
            message.Dispose();
            message = value;
        }
        get => LoreString.ToNative(message);
    }

    /**
    * <summary>
    * Optional link path for link-scoped merge into
    * </summary>
    */
    public string Link
    {
        set
        {
            link.Dispose();
            link = value;
        }
        get => LoreString.ToNative(link);
    }

    /**
    * <summary>
    * Merge only the main repository, skipping all linked repositories
    * </summary>
    */
    public bool IgnoreLinks
    {
        set => ignore_links = Convert.ToByte(value);
        get => Convert.ToBoolean(ignore_links);
    }

    public void Dispose()
    {
        branch.Dispose();
        branch_id.Dispose();
        message.Dispose();
        link.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMergeResolveArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Paths to mark resolved
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMergeResolveMineArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Paths to resolve as "mine"
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMergeResolveTheirsArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Paths to resolve as "theirs"
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMergeRestartArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Paths to re-materialize
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMergeStartArgs : IDisposable
{
    private LoreString branch;

    private LoreString message;

    private byte no_commit;

    private LoreString link;

    private byte ignore_links;

    /**
    * <summary>
    * Name of the source branch to merge into the current branch
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Message to use for an auto commit if no conflicts arise
    * </summary>
    */
    public string Message
    {
        set
        {
            message.Dispose();
            message = value;
        }
        get => LoreString.ToNative(message);
    }

    /**
    * <summary>
    * Disable auto commit even if no conflicts arise
    * </summary>
    */
    public bool NoCommit
    {
        set => no_commit = Convert.ToByte(value);
        get => Convert.ToBoolean(no_commit);
    }

    /**
    * <summary>
    * Optional link path for link-scoped merge
    * </summary>
    */
    public string Link
    {
        set
        {
            link.Dispose();
            link = value;
        }
        get => LoreString.ToNative(link);
    }

    /**
    * <summary>
    * Merge only the main repository, skipping all linked repositories
    * </summary>
    */
    public bool IgnoreLinks
    {
        set => ignore_links = Convert.ToByte(value);
        get => Convert.ToBoolean(ignore_links);
    }

    public void Dispose()
    {
        branch.Dispose();
        message.Dispose();
        link.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchSwitchArgs : IDisposable
{
    private LoreString branch;

    private LoreString revision;

    private byte reset;

    private byte bare;

    /**
    * <summary>
    * Name of the branch
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Hash of the revision
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Reset local modified files to match the incoming revision
    * </summary>
    */
    public bool Reset
    {
        set => reset = Convert.ToByte(value);
        get => Convert.ToBoolean(reset);
    }

    /**
    * <summary>
    * Only update anchor tracking without modifying or verifying files
    * </summary>
    */
    public bool Bare
    {
        set => bare = Convert.ToByte(value);
        get => Convert.ToBoolean(bare);
    }

    public void Dispose()
    {
        branch.Dispose();
        revision.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchResetArgs : IDisposable
{
    private LoreString revision;

    private LoreString branch;

    /**
    * <summary>
    * Revision to reset the local LATEST pointer to
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Branch to reset, current branch if empty
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    public void Dispose()
    {
        revision.Dispose();
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchPushArgs : IDisposable
{
    private LoreString branch;

    private byte fast_forward_merge;

    /**
    * <summary>
    * Optional branch to push, current branch if not given
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Allow the server to fast-forward merge if the target branch head has moved
    * </summary>
    */
    public bool FastForwardMerge
    {
        set => fast_forward_merge = Convert.ToByte(value);
        get => Convert.ToBoolean(fast_forward_merge);
    }

    public void Dispose()
    {
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMetadataGetArgs : IDisposable
{
    private LoreString branch;

    private LoreString key;

    /**
    * <summary>
    * Branch name or identifier
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Metadata key (empty string lists all)
    * </summary>
    */
    public string Key
    {
        set
        {
            key.Dispose();
            key = value;
        }
        get => LoreString.ToNative(key);
    }

    public void Dispose()
    {
        branch.Dispose();
        key.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMetadataSetArgs : IDisposable
{
    private LoreString branch;

    private LoreStringArray keys;

    private LoreStringArray values;

    private LoreMetadataTypeArray formats;

    /**
    * <summary>
    * Branch name or identifier
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Metadata keys to set (parallel with `values`/`formats`)
    * </summary>
    */
    public string[] Keys
    {
        set
        {
            keys.Dispose();
            keys = value;
        }
        get => LoreStringArray.ToNative(keys);
    }

    /**
    * <summary>
    * Values to set, one per key (decoded per the matching `formats` entry)
    * </summary>
    */
    public string[] Values
    {
        set
        {
            values.Dispose();
            values = value;
        }
        get => LoreStringArray.ToNative(values);
    }

    /**
    * <summary>
    * Value type for each key, one per key
    * </summary>
    */
    public LoreMetadataType[] Formats
    {
        set
        {
            formats.Dispose();
            formats = value;
        }
        get => LoreMetadataTypeArray.ToNative(formats);
    }

    public void Dispose()
    {
        branch.Dispose();
        keys.Dispose();
        values.Dispose();
        formats.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreBranchMetadataClearArgs : IDisposable
{
    private LoreString branch;

    private LoreStringArray keys;

    /**
    * <summary>
    * Branch name or identifier
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Keys to clear (empty array clears all user-defined keys)
    * </summary>
    */
    public string[] Keys
    {
        set
        {
            keys.Dispose();
            keys = value;
        }
        get => LoreStringArray.ToNative(keys);
    }

    public void Dispose()
    {
        branch.Dispose();
        keys.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileInfoArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreString revision;

    private byte local;

    private byte filtered;

    /**
    * <summary>
    * Array of paths
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Revision to get info for
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Calculate the filtered local filesystem hash and size
    * </summary>
    */
    public bool Local
    {
        set => local = Convert.ToByte(value);
        get => Convert.ToBoolean(local);
    }

    /**
    * <summary>
    * Calculate the filtered repository size
    * </summary>
    */
    public bool Filtered
    {
        set => filtered = Convert.ToByte(value);
        get => Convert.ToBoolean(filtered);
    }

    public void Dispose()
    {
        paths.Dispose();
        revision.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileDiffArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreString source_revision;

    private LoreString target_revision;

    private byte diff3;

    private uint context_lines;

    private byte ignore_whitespace_eol;

    private byte ignore_whitespace_inline;

    /**
    * <summary>
    * An array of paths
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Source revision
    * </summary>
    */
    public string SourceRevision
    {
        set
        {
            source_revision.Dispose();
            source_revision = value;
        }
        get => LoreString.ToNative(source_revision);
    }

    /**
    * <summary>
    * Target revision
    * </summary>
    */
    public string TargetRevision
    {
        set
        {
            target_revision.Dispose();
            target_revision = value;
        }
        get => LoreString.ToNative(target_revision);
    }

    /**
    * <summary>
    * Produce three-way merge output with conflict markers
    * </summary>
    */
    public bool Diff3
    {
        set => diff3 = Convert.ToByte(value);
        get => Convert.ToBoolean(diff3);
    }

    /**
    * <summary>
    * Number of unchanged context lines per unified-diff hunk
    * </summary>
    */
    public uint ContextLines
    {
        set => context_lines = value;
        get => context_lines;
    }

    /**
    * <summary>
    * Treat lines that differ only in trailing whitespace as equal
    * </summary>
    */
    public bool IgnoreWhitespaceEol
    {
        set => ignore_whitespace_eol = Convert.ToByte(value);
        get => Convert.ToBoolean(ignore_whitespace_eol);
    }

    /**
    * <summary>
    * Collapse runs of internal whitespace to a single space for comparison
    * </summary>
    */
    public bool IgnoreWhitespaceInline
    {
        set => ignore_whitespace_inline = Convert.ToByte(value);
        get => Convert.ToBoolean(ignore_whitespace_inline);
    }

    public void Dispose()
    {
        paths.Dispose();
        source_revision.Dispose();
        target_revision.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileHashArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * An array of paths
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileHistoryArgs : IDisposable
{
    private LoreString path;

    private LoreString revision;

    private LoreString branch;

    private uint length;

    private uint depth;

    /**
    * <summary>
    * A path to a file
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Optional revision specifier to start from
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Restrict history to revisions on this branch
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Number of revisions to list
    * </summary>
    */
    public uint Length
    {
        set => length = value;
        get => length;
    }

    /**
    * <summary>
    * Number of revisions to search initially
    * </summary>
    */
    public uint Depth
    {
        set => depth = value;
        get => depth;
    }

    public void Dispose()
    {
        path.Dispose();
        revision.Dispose();
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileMetadataClearArgs : IDisposable
{
    private LoreString path;

    /**
    * <summary>
    * Which file to clear metadata for
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    public void Dispose()
    {
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileMetadataGetArgs : IDisposable
{
    private LoreString revision;

    private LoreString path;

    private LoreString key;

    /**
    * <summary>
    * Revision to get metadata for
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Where to get metadata for
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Metadata key
    * </summary>
    */
    public string Key
    {
        set
        {
            key.Dispose();
            key = value;
        }
        get => LoreString.ToNative(key);
    }

    public void Dispose()
    {
        revision.Dispose();
        path.Dispose();
        key.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileMetadataListArgs : IDisposable
{
    private LoreString path;

    private LoreString revision;

    /**
    * <summary>
    * What to list metadata for
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Revision to list metadata for
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    public void Dispose()
    {
        path.Dispose();
        revision.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileMetadataSetArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreStringArray keys;

    private LoreStringArray values;

    private LoreMetadataTypeArray formats;

    private LoreUint32Array entries;

    /**
    * <summary>
    * An array of paths
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * An array of keys
    * </summary>
    */
    public string[] Keys
    {
        set
        {
            keys.Dispose();
            keys = value;
        }
        get => LoreStringArray.ToNative(keys);
    }

    /**
    * <summary>
    * An array of values
    * </summary>
    */
    public string[] Values
    {
        set
        {
            values.Dispose();
            values = value;
        }
        get => LoreStringArray.ToNative(values);
    }

    /**
    * <summary>
    * Pointer to an array of formats
    * </summary>
    */
    public LoreMetadataType[] Formats
    {
        set
        {
            formats.Dispose();
            formats = value;
        }
        get => LoreMetadataTypeArray.ToNative(formats);
    }

    /**
    * <summary>
    * Pointer to an array of entry counts per path
    * </summary>
    */
    public uint[] Entries
    {
        set
        {
            entries.Dispose();
            entries = value;
        }
        get => LoreUint32Array.ToNative(entries);
    }

    public void Dispose()
    {
        paths.Dispose();
        keys.Dispose();
        values.Dispose();
        formats.Dispose();
        entries.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileResetArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreString revision;

    private byte purge;

    /**
    * <summary>
    * Pointer to an array of paths
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Revision to reset files into
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Purge untracked files
    * </summary>
    */
    public bool Purge
    {
        set => purge = Convert.ToByte(value);
        get => Convert.ToBoolean(purge);
    }

    public void Dispose()
    {
        paths.Dispose();
        revision.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileResetToLastMergedArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreString branch;

    private byte purge;

    /**
    * <summary>
    * Pointer to an array of paths
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Branch whose last merged revision to reset to
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Purge untracked files
    * </summary>
    */
    public bool Purge
    {
        set => purge = Convert.ToByte(value);
        get => Convert.ToBoolean(purge);
    }

    public void Dispose()
    {
        paths.Dispose();
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileStageArgs : IDisposable
{
    private LoreStringArray paths;

    private uint case_change;

    private byte scan;

    /**
    * <summary>
    * An array of paths
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Case change handling, 0 = error, 1 = update filesystem (keep), 2 = update repository (rename)
    * </summary>
    */
    public uint CaseChange
    {
        set => case_change = value;
        get => case_change;
    }

    /**
    * <summary>
    * Force a recursive filesystem scan of directory paths (no effect on file paths)
    * </summary>
    */
    public bool Scan
    {
        set => scan = Convert.ToByte(value);
        get => Convert.ToBoolean(scan);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileStageMergeArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Paths to files to stage as merge
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileStageMoveArgs : IDisposable
{
    private LoreString from_path;

    private LoreString to_path;

    /**
    * <summary>
    * Original path of file
    * </summary>
    */
    public string FromPath
    {
        set
        {
            from_path.Dispose();
            from_path = value;
        }
        get => LoreString.ToNative(from_path);
    }

    /**
    * <summary>
    * New path of file
    * </summary>
    */
    public string ToPath
    {
        set
        {
            to_path.Dispose();
            to_path = value;
        }
        get => LoreString.ToNative(to_path);
    }

    public void Dispose()
    {
        from_path.Dispose();
        to_path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileDirtyArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * An array of paths
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileDirtyMoveArgs : IDisposable
{
    private LoreString from_path;

    private LoreString to_path;

    /**
    * <summary>
    * Original path of file
    * </summary>
    */
    public string FromPath
    {
        set
        {
            from_path.Dispose();
            from_path = value;
        }
        get => LoreString.ToNative(from_path);
    }

    /**
    * <summary>
    * New path of file
    * </summary>
    */
    public string ToPath
    {
        set
        {
            to_path.Dispose();
            to_path = value;
        }
        get => LoreString.ToNative(to_path);
    }

    public void Dispose()
    {
        from_path.Dispose();
        to_path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileDirtyCopyArgs : IDisposable
{
    private LoreString from_path;

    private LoreString to_path;

    /**
    * <summary>
    * Source path of file
    * </summary>
    */
    public string FromPath
    {
        set
        {
            from_path.Dispose();
            from_path = value;
        }
        get => LoreString.ToNative(from_path);
    }

    /**
    * <summary>
    * Destination path of copy
    * </summary>
    */
    public string ToPath
    {
        set
        {
            to_path.Dispose();
            to_path = value;
        }
        get => LoreString.ToNative(to_path);
    }

    public void Dispose()
    {
        from_path.Dispose();
        to_path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileUnstageArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * An array of paths
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileWriteArgs : IDisposable
{
    private LoreString address;

    private LoreString path;

    private LoreString revision;

    private LoreString output;

    /**
    * <summary>
    * Address of data to write; takes precedence over `path` when non-empty
    * </summary>
    */
    public string Address
    {
        set
        {
            address.Dispose();
            address = value;
        }
        get => LoreString.ToNative(address);
    }

    /**
    * <summary>
    * Repository path to the file; used when `address` is empty
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Revision of the file to write (used with `path`)
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Destination filesystem path to write to
    * </summary>
    */
    public string Output
    {
        set
        {
            output.Dispose();
            output = value;
        }
        get => LoreString.ToNative(output);
    }

    public void Dispose()
    {
        address.Dispose();
        path.Dispose();
        revision.Dispose();
        output.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileObliterateArgs : IDisposable
{
    private LoreString address;

    private LoreString path;

    /**
    * <summary>
    * Address of data to obliterate; takes precedence over `path` when non-empty
    * </summary>
    */
    public string Address
    {
        set
        {
            address.Dispose();
            address = value;
        }
        get => LoreString.ToNative(address);
    }

    /**
    * <summary>
    * Repository path to obliterate; used when `address` is empty
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    public void Dispose()
    {
        address.Dispose();
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileDumpArgs : IDisposable
{
    private LoreString address;

    private LoreString path;

    /**
    * <summary>
    * Address of data to dump; takes precedence over `path` when non-empty
    * </summary>
    */
    public string Address
    {
        set
        {
            address.Dispose();
            address = value;
        }
        get => LoreString.ToNative(address);
    }

    /**
    * <summary>
    * Repository path to dump; used when `address` is empty
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    public void Dispose()
    {
        address.Dispose();
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileDependencyAddArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreStringArray dependencies;

    private LoreStringArray tags;

    private LoreUint32Array dep_counts;

    private LoreUint32Array tag_counts;

    private byte force;

    /**
    * <summary>
    * Source file paths that will have dependencies added.
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Dependency target file paths (flat array).
    * </summary>
    */
    public string[] Dependencies
    {
        set
        {
            dependencies.Dispose();
            dependencies = value;
        }
        get => LoreStringArray.ToNative(dependencies);
    }

    /**
    * <summary>
    * Tags to apply to the added dependencies (flat array).
    * </summary>
    */
    public string[] Tags
    {
        set
        {
            tags.Dispose();
            tags = value;
        }
        get => LoreStringArray.ToNative(tags);
    }

    /**
    * <summary>
    * Number of dependencies per source file path.
    * </summary>
    */
    public uint[] DepCounts
    {
        set
        {
            dep_counts.Dispose();
            dep_counts = value;
        }
        get => LoreUint32Array.ToNative(dep_counts);
    }

    /**
    * <summary>
    * Number of tags per dependency entry.
    * </summary>
    */
    public uint[] TagCounts
    {
        set
        {
            tag_counts.Dispose();
            tag_counts = value;
        }
        get => LoreUint32Array.ToNative(tag_counts);
    }

    /**
    * <summary>
    * Skip cycle detection.
    * </summary>
    */
    public bool Force
    {
        set => force = Convert.ToByte(value);
        get => Convert.ToBoolean(force);
    }

    public void Dispose()
    {
        paths.Dispose();
        dependencies.Dispose();
        tags.Dispose();
        dep_counts.Dispose();
        tag_counts.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileDependencyRemoveArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreStringArray dependencies;

    private LoreStringArray tags;

    private LoreUint32Array dep_counts;

    private LoreUint32Array tag_counts;

    /**
    * <summary>
    * Source file paths to remove dependencies from.
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Dependency target paths to remove (flat array).
    * </summary>
    */
    public string[] Dependencies
    {
        set
        {
            dependencies.Dispose();
            dependencies = value;
        }
        get => LoreStringArray.ToNative(dependencies);
    }

    /**
    * <summary>
    * Tags to remove.
    * </summary>
    */
    public string[] Tags
    {
        set
        {
            tags.Dispose();
            tags = value;
        }
        get => LoreStringArray.ToNative(tags);
    }

    /**
    * <summary>
    * Number of dependencies per source file.
    * </summary>
    */
    public uint[] DepCounts
    {
        set
        {
            dep_counts.Dispose();
            dep_counts = value;
        }
        get => LoreUint32Array.ToNative(dep_counts);
    }

    /**
    * <summary>
    * Number of tags per dependency entry.
    * </summary>
    */
    public uint[] TagCounts
    {
        set
        {
            tag_counts.Dispose();
            tag_counts = value;
        }
        get => LoreUint32Array.ToNative(tag_counts);
    }

    public void Dispose()
    {
        paths.Dispose();
        dependencies.Dispose();
        tags.Dispose();
        dep_counts.Dispose();
        tag_counts.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreFileDependencyListArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreString revision;

    private byte recursive;

    private byte reverse;

    private LoreStringArray tags;

    private uint depth_limit;

    /**
    * <summary>
    * Files to query.
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Revision to query at.
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Follow transitive dependencies recursively.
    * </summary>
    */
    public bool Recursive
    {
        set => recursive = Convert.ToByte(value);
        get => Convert.ToBoolean(recursive);
    }

    /**
    * <summary>
    * Return dependents instead of dependencies.
    * </summary>
    */
    public bool Reverse
    {
        set => reverse = Convert.ToByte(value);
        get => Convert.ToBoolean(reverse);
    }

    /**
    * <summary>
    * Filter results by tags.
    * </summary>
    */
    public string[] Tags
    {
        set
        {
            tags.Dispose();
            tags = value;
        }
        get => LoreStringArray.ToNative(tags);
    }

    /**
    * <summary>
    * Maximum recursion depth (0 = unlimited).
    * </summary>
    */
    public uint DepthLimit
    {
        set => depth_limit = value;
        get => depth_limit;
    }

    public void Dispose()
    {
        paths.Dispose();
        revision.Dispose();
        tags.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLockFileAcquireArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreString branch;

    /**
    * <summary>
    * Paths to acquire locks on
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Branch the locks are acquired on
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    public void Dispose()
    {
        paths.Dispose();
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLockFileStatusArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreString branch;

    /**
    * <summary>
    * Paths to get the lock status of
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Branch the locks were acquired on
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    public void Dispose()
    {
        paths.Dispose();
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLockFileQueryArgs : IDisposable
{
    private LoreString branch;

    private LoreString owner;

    private LoreString path;

    /**
    * <summary>
    * Branch to query locks on
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Owner filter; empty matches any owner
    * </summary>
    */
    public string Owner
    {
        set
        {
            owner.Dispose();
            owner = value;
        }
        get => LoreString.ToNative(owner);
    }

    /**
    * <summary>
    * Path filter; empty matches any path
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    public void Dispose()
    {
        branch.Dispose();
        owner.Dispose();
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLockFileReleaseArgs : IDisposable
{
    private LoreStringArray paths;

    private LoreString branch;

    private LoreString owner;

    private LoreString owner_id;

    /**
    * <summary>
    * Paths to release locks on
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Branch the locks were acquired on
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Owner of the lock
    * </summary>
    */
    public string Owner
    {
        set
        {
            owner.Dispose();
            owner = value;
        }
        get => LoreString.ToNative(owner);
    }

    /**
    * <summary>
    * Owner id of the lock
    * </summary>
    */
    public string OwnerId
    {
        set
        {
            owner_id.Dispose();
            owner_id = value;
        }
        get => LoreString.ToNative(owner_id);
    }

    public void Dispose()
    {
        paths.Dispose();
        branch.Dispose();
        owner.Dispose();
        owner_id.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLinkAddArgs : IDisposable
{
    private LoreString link;

    private LoreString link_path;

    private LoreString source_path;

    private LoreString pin;

    private byte disable_branching;

    /**
    * <summary>
    * Link repository URL
    * </summary>
    */
    public string Link
    {
        set
        {
            link.Dispose();
            link = value;
        }
        get => LoreString.ToNative(link);
    }

    /**
    * <summary>
    * Path within this repository where the link is added
    * </summary>
    */
    public string LinkPath
    {
        set
        {
            link_path.Dispose();
            link_path = value;
        }
        get => LoreString.ToNative(link_path);
    }

    /**
    * <summary>
    * Source path within the linked repository; `/` or `\` means the root
    * </summary>
    */
    public string SourcePath
    {
        set
        {
            source_path.Dispose();
            source_path = value;
        }
        get => LoreString.ToNative(source_path);
    }

    /**
    * <summary>
    * Branch or revision to set the link pin at
    * </summary>
    */
    public string Pin
    {
        set
        {
            pin.Dispose();
            pin = value;
        }
        get => LoreString.ToNative(pin);
    }

    /**
    * <summary>
    * Disable automatic branch creation in the linked repository
    * </summary>
    */
    public bool DisableBranching
    {
        set => disable_branching = Convert.ToByte(value);
        get => Convert.ToBoolean(disable_branching);
    }

    public void Dispose()
    {
        link.Dispose();
        link_path.Dispose();
        source_path.Dispose();
        pin.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLinkRemoveArgs : IDisposable
{
    private LoreString link_path;

    /**
    * <summary>
    * Path within this repository where the link is removed
    * </summary>
    */
    public string LinkPath
    {
        set
        {
            link_path.Dispose();
            link_path = value;
        }
        get => LoreString.ToNative(link_path);
    }

    public void Dispose()
    {
        link_path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLinkListArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLinkUpdateArgs : IDisposable
{
    private LoreString link_path;

    private LoreString pin;

    /**
    * <summary>
    * Path within this repository of the link to update
    * </summary>
    */
    public string LinkPath
    {
        set
        {
            link_path.Dispose();
            link_path = value;
        }
        get => LoreString.ToNative(link_path);
    }

    /**
    * <summary>
    * Branch or specific revision to pin the link to
    * </summary>
    */
    public string Pin
    {
        set
        {
            pin.Dispose();
            pin = value;
        }
        get => LoreString.ToNative(pin);
    }

    public void Dispose()
    {
        link_path.Dispose();
        pin.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryCloneArgs : IDisposable
{
    private LoreString repository_url;

    private LoreString revision;

    private LoreString view;

    private byte bare;

    private byte virtually;

    private byte direct_file_write;

    private byte direct_file_io;

    private LoreString layer;

    private LoreString layer_metadata;

    private LoreString prefetch;

    private byte use_shared_store;

    private LoreString shared_store_path;

    private byte no_tracking;

    private LoreStringArray root_files;

    private LoreStringArray dependency_tags;

    private byte dependency_recursive;

    private uint dependency_depth_limit;

    /**
    * <summary>
    * URL to the repository
    * </summary>
    */
    public string RepositoryUrl
    {
        set
        {
            repository_url.Dispose();
            repository_url = value;
        }
        get => LoreString.ToNative(repository_url);
    }

    /**
    * <summary>
    * [Optional] Revision to clone
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * [Optional] Client side view filter to use
    * </summary>
    */
    public string View
    {
        set
        {
            view.Dispose();
            view = value;
        }
        get => LoreString.ToNative(view);
    }

    /**
    * <summary>
    * Clone without any files
    * </summary>
    */
    public bool Bare
    {
        set => bare = Convert.ToByte(value);
        get => Convert.ToBoolean(bare);
    }

    /**
    * <summary>
    * Clone virtually using split-write filesystem
    * </summary>
    */
    public bool Virtually
    {
        set => virtually = Convert.ToByte(value);
        get => Convert.ToBoolean(virtually);
    }

    /**
    * <summary>
    * Use direct file write
    * </summary>
    */
    public bool DirectFileWrite
    {
        set => direct_file_write = Convert.ToByte(value);
        get => Convert.ToBoolean(direct_file_write);
    }

    /**
    * <summary>
    * Use direct file I/O instead of memory mapping files
    * </summary>
    */
    public bool DirectFileIo
    {
        set => direct_file_io = Convert.ToByte(value);
        get => Convert.ToBoolean(direct_file_io);
    }

    /**
    * <summary>
    * (Optional) Layer module
    * </summary>
    */
    public string Layer
    {
        set
        {
            layer.Dispose();
            layer = value;
        }
        get => LoreString.ToNative(layer);
    }

    /**
    * <summary>
    * (Optional) Layer metadata key to link revisions with
    * </summary>
    */
    public string LayerMetadata
    {
        set
        {
            layer_metadata.Dispose();
            layer_metadata = value;
        }
        get => LoreString.ToNative(layer_metadata);
    }

    /**
    * <summary>
    * (Optional) File containing list of files to prefetch
    * </summary>
    */
    public string Prefetch
    {
        set
        {
            prefetch.Dispose();
            prefetch = value;
        }
        get => LoreString.ToNative(prefetch);
    }

    /**
    * <summary>
    * Use the shared store instead of a local immutable store
    * </summary>
    */
    public bool UseSharedStore
    {
        set => use_shared_store = Convert.ToByte(value);
        get => Convert.ToBoolean(use_shared_store);
    }

    /**
    * <summary>
    * [Optional] Path to use for the shared store, an empty string means to use the default
    * </summary>
    */
    public string SharedStorePath
    {
        set
        {
            shared_store_path.Dispose();
            shared_store_path = value;
        }
        get => LoreString.ToNative(shared_store_path);
    }

    /**
    * <summary>
    * Clone without local repository tracking (memory-only stores)
    * </summary>
    */
    public bool NoTracking
    {
        set => no_tracking = Convert.ToByte(value);
        get => Convert.ToBoolean(no_tracking);
    }

    /**
    * <summary>
    * Root files for dependency-based selective clone
    * </summary>
    */
    public string[] RootFiles
    {
        set
        {
            root_files.Dispose();
            root_files = value;
        }
        get => LoreStringArray.ToNative(root_files);
    }

    /**
    * <summary>
    * Tags to filter dependencies by during resolution
    * </summary>
    */
    public string[] DependencyTags
    {
        set
        {
            dependency_tags.Dispose();
            dependency_tags = value;
        }
        get => LoreStringArray.ToNative(dependency_tags);
    }

    /**
    * <summary>
    * Follow transitive dependencies recursively
    * </summary>
    */
    public bool DependencyRecursive
    {
        set => dependency_recursive = Convert.ToByte(value);
        get => Convert.ToBoolean(dependency_recursive);
    }

    /**
    * <summary>
    * Maximum dependency traversal depth. 0 means unlimited.
    * </summary>
    */
    public uint DependencyDepthLimit
    {
        set => dependency_depth_limit = value;
        get => dependency_depth_limit;
    }

    public void Dispose()
    {
        repository_url.Dispose();
        revision.Dispose();
        view.Dispose();
        layer.Dispose();
        layer_metadata.Dispose();
        prefetch.Dispose();
        shared_store_path.Dispose();
        root_files.Dispose();
        dependency_tags.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryInfoArgs : IDisposable
{
    private LoreString repository_url;

    /**
    * <summary>
    * URL of the remote repository to query
    * </summary>
    */
    public string RepositoryUrl
    {
        set
        {
            repository_url.Dispose();
            repository_url = value;
        }
        get => LoreString.ToNative(repository_url);
    }

    public void Dispose()
    {
        repository_url.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryDumpArgs : IDisposable
{
    private LoreString revision;

    private LoreString path;

    private nuint max_depth;

    /**
    * <summary>
    * Revision to dump; empty string uses the current revision
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Repository-relative path to start dumping from; empty dumps the root
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Maximum tree traversal depth
    * </summary>
    */
    public nuint MaxDepth
    {
        set => max_depth = value;
        get => max_depth;
    }

    public void Dispose()
    {
        revision.Dispose();
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryCreateArgs : IDisposable
{
    private LoreString repository_url;

    private LoreString description;

    private LoreString id;

    private byte use_shared_store;

    private LoreString shared_store_path;

    /**
    * <summary>
    * URL to the repository
    * </summary>
    */
    public string RepositoryUrl
    {
        set
        {
            repository_url.Dispose();
            repository_url = value;
        }
        get => LoreString.ToNative(repository_url);
    }

    /**
    * <summary>
    * Optional repository description
    * </summary>
    */
    public string Description
    {
        set
        {
            description.Dispose();
            description = value;
        }
        get => LoreString.ToNative(description);
    }

    /**
    * <summary>
    * Optional repository ID, set to empty string to generate a new ID
    * </summary>
    */
    public string Id
    {
        set
        {
            id.Dispose();
            id = value;
        }
        get => LoreString.ToNative(id);
    }

    /**
    * <summary>
    * Use the shared store instead of a local immutable store
    * </summary>
    */
    public bool UseSharedStore
    {
        set => use_shared_store = Convert.ToByte(value);
        get => Convert.ToBoolean(use_shared_store);
    }

    /**
    * <summary>
    * [Optional] Path to use for the shared store, an empty string means to use the default
    * </summary>
    */
    public string SharedStorePath
    {
        set
        {
            shared_store_path.Dispose();
            shared_store_path = value;
        }
        get => LoreString.ToNative(shared_store_path);
    }

    public void Dispose()
    {
        repository_url.Dispose();
        description.Dispose();
        id.Dispose();
        shared_store_path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryFlushArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryGcArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryReleaseArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLayerAddArgs : IDisposable
{
    private LoreString target_path;

    private LoreString source_repository;

    private LoreString source_path;

    private LoreString metadata;

    /**
    * <summary>
    * Path in the current repository where the layer should be placed
    * </summary>
    */
    public string TargetPath
    {
        set
        {
            target_path.Dispose();
            target_path = value;
        }
        get => LoreString.ToNative(target_path);
    }

    /**
    * <summary>
    * Repository to add as a layer
    * </summary>
    */
    public string SourceRepository
    {
        set
        {
            source_repository.Dispose();
            source_repository = value;
        }
        get => LoreString.ToNative(source_repository);
    }

    /**
    * <summary>
    * Path in the layer repository where the layer should start
    * </summary>
    */
    public string SourcePath
    {
        set
        {
            source_path.Dispose();
            source_path = value;
        }
        get => LoreString.ToNative(source_path);
    }

    /**
    * <summary>
    * Metadata key to use to match revisions
    * </summary>
    */
    public string Metadata
    {
        set
        {
            metadata.Dispose();
            metadata = value;
        }
        get => LoreString.ToNative(metadata);
    }

    public void Dispose()
    {
        target_path.Dispose();
        source_repository.Dispose();
        source_path.Dispose();
        metadata.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLayerRemoveArgs : IDisposable
{
    private LoreString target_path;

    private LoreString source_repository;

    private byte purge;

    /**
    * <summary>
    * Path in the current repository where the layer is placed
    * </summary>
    */
    public string TargetPath
    {
        set
        {
            target_path.Dispose();
            target_path = value;
        }
        get => LoreString.ToNative(target_path);
    }

    /**
    * <summary>
    * Repository added as a layer at the given path
    * </summary>
    */
    public string SourceRepository
    {
        set
        {
            source_repository.Dispose();
            source_repository = value;
        }
        get => LoreString.ToNative(source_repository);
    }

    /**
    * <summary>
    * Remove all untracked files and directories inside the layer mount
    * </summary>
    */
    public bool Purge
    {
        set => purge = Convert.ToByte(value);
        get => Convert.ToBoolean(purge);
    }

    public void Dispose()
    {
        target_path.Dispose();
        source_repository.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreLayerListArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryListArgs : IDisposable
{
    private LoreString url;

    /**
    * <summary>
    * Remote URL to list repositories from
    * </summary>
    */
    public string Url
    {
        set
        {
            url.Dispose();
            url = value;
        }
        get => LoreString.ToNative(url);
    }

    public void Dispose()
    {
        url.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryStatusArgs : IDisposable
{
    private byte staged;

    private byte scan;

    private byte check_dirty;

    private byte reset;

    private byte sync_point;

    private byte revision_only;

    private byte count;

    private LoreStringArray paths;

    /**
    * <summary>
    * Include staged state in the report
    * </summary>
    */
    public bool Staged
    {
        set => staged = Convert.ToByte(value);
        get => Convert.ToBoolean(staged);
    }

    /**
    * <summary>
    * Reconcile against the filesystem and refresh dirty tracking.
*
* By default, status reports the currently tracked state: the
* staged revision (if any) plus any files and directories already
* marked dirty. No filesystem reads are performed beyond the existing
* dirty flags — clean or unmarked files on disk are not inspected even
* if they differ from the current revision.
*
* When enabled, the filesystem is walked under each requested path, every
* file is reconciled against the current revision, and dirty flags are
* set or cleared accordingly. The refreshed flags are persisted in the
* staged state so subsequent operations (commit, stage, status) see an
* accurate picture without rescanning.
    * </summary>
    */
    public bool Scan
    {
        set => scan = Convert.ToByte(value);
        get => Convert.ToBoolean(scan);
    }

    /**
    * <summary>
    * Verify dirty flags against the filesystem without a full scan.
*
* When enabled, files already marked dirty are re-examined individually: a
* dirty file whose on-disk content matches its tracked node (same size,
* and same content when the modification time differs) has its dirty flag
* cleared and is omitted from the report, unless it is also staged.
* Structural dirty actions (add/move/copy/delete) are always reported.
* The refreshed flags are persisted in the staged state.
    * </summary>
    */
    public bool CheckDirty
    {
        set => check_dirty = Convert.ToByte(value);
        get => Convert.ToBoolean(check_dirty);
    }

    /**
    * <summary>
    * Reset the tracked state before computing status
    * </summary>
    */
    public bool Reset
    {
        set => reset = Convert.ToByte(value);
        get => Convert.ToBoolean(reset);
    }

    /**
    * <summary>
    * Include the sync point in the report
    * </summary>
    */
    public bool SyncPoint
    {
        set => sync_point = Convert.ToByte(value);
        get => Convert.ToBoolean(sync_point);
    }

    /**
    * <summary>
    * Only emit revision info, skipping all diffs
    * </summary>
    */
    public bool RevisionOnly
    {
        set => revision_only = Convert.ToByte(value);
        get => Convert.ToBoolean(revision_only);
    }

    /**
    * <summary>
    * Count directories and files (view-filtered) in the staged state if
* present, otherwise the current revision
    * </summary>
    */
    public bool Count
    {
        set => count = Convert.ToByte(value);
        get => Convert.ToBoolean(count);
    }

    /**
    * <summary>
    * Repository-relative paths to limit the status check to; empty checks all
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryStoreImmutableQueryArgs : IDisposable
{
    private LoreString address;

    private byte recurse;

    /**
    * <summary>
    * Fragment address to query
    * </summary>
    */
    public string Address
    {
        set
        {
            address.Dispose();
            address = value;
        }
        get => LoreString.ToNative(address);
    }

    /**
    * <summary>
    * Recurse into and query subfragments
    * </summary>
    */
    public bool Recurse
    {
        set => recurse = Convert.ToByte(value);
        get => Convert.ToBoolean(recurse);
    }

    public void Dispose()
    {
        address.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryVerifyStateArgs : IDisposable
{
    private LoreString path;

    private byte heal;

    /**
    * <summary>
    * Repository-relative path to verify; empty verifies the whole repository
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Heal detected inconsistencies
    * </summary>
    */
    public bool Heal
    {
        set => heal = Convert.ToByte(value);
        get => Convert.ToBoolean(heal);
    }

    public void Dispose()
    {
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionCommitArgs : IDisposable
{
    private LoreString message;

    private LoreString link;

    private LoreStringArray link_paths;

    private LoreStringArray link_messages;

    private LoreString layer;

    private LoreStringArray layer_paths;

    private LoreStringArray layer_messages;

    private byte stats;

    /**
    * <summary>
    * Commit message
    * </summary>
    */
    public string Message
    {
        set
        {
            message.Dispose();
            message = value;
        }
        get => LoreString.ToNative(message);
    }

    /**
    * <summary>
    * If set, commit only this linked repository (mount path relative to repo root)
    * </summary>
    */
    public string Link
    {
        set
        {
            link.Dispose();
            link = value;
        }
        get => LoreString.ToNative(link);
    }

    /**
    * <summary>
    * Array of link relative paths that have specific messages
    * </summary>
    */
    public string[] LinkPaths
    {
        set
        {
            link_paths.Dispose();
            link_paths = value;
        }
        get => LoreStringArray.ToNative(link_paths);
    }

    /**
    * <summary>
    * Array of messages corresponding to each link path (parallel array with `link_paths`)
    * </summary>
    */
    public string[] LinkMessages
    {
        set
        {
            link_messages.Dispose();
            link_messages = value;
        }
        get => LoreStringArray.ToNative(link_messages);
    }

    /**
    * <summary>
    * If set, commit only this layer (mount path relative to repo root)
    * </summary>
    */
    public string Layer
    {
        set
        {
            layer.Dispose();
            layer = value;
        }
        get => LoreString.ToNative(layer);
    }

    /**
    * <summary>
    * Array of layer mount paths that have specific messages
    * </summary>
    */
    public string[] LayerPaths
    {
        set
        {
            layer_paths.Dispose();
            layer_paths = value;
        }
        get => LoreStringArray.ToNative(layer_paths);
    }

    /**
    * <summary>
    * Array of messages corresponding to each layer path (parallel array with `layer_paths`)
    * </summary>
    */
    public string[] LayerMessages
    {
        set
        {
            layer_messages.Dispose();
            layer_messages = value;
        }
        get => LoreStringArray.ToNative(layer_messages);
    }

    /**
    * <summary>
    * Emit per-fragment write stats during the commit
    * </summary>
    */
    public bool Stats
    {
        set => stats = Convert.ToByte(value);
        get => Convert.ToBoolean(stats);
    }

    public void Dispose()
    {
        message.Dispose();
        link.Dispose();
        link_paths.Dispose();
        link_messages.Dispose();
        layer.Dispose();
        layer_paths.Dispose();
        layer_messages.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionAmendArgs : IDisposable
{
    private LoreString message;

    /**
    * <summary>
    * New commit message
    * </summary>
    */
    public string Message
    {
        set
        {
            message.Dispose();
            message = value;
        }
        get => LoreString.ToNative(message);
    }

    public void Dispose()
    {
        message.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionInfoArgs : IDisposable
{
    private LoreString revision;

    private byte delta;

    private byte metadata;

    /**
    * <summary>
    * Revision to get info for; empty for current
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Include delta against parent
    * </summary>
    */
    public bool Delta
    {
        set => delta = Convert.ToByte(value);
        get => Convert.ToBoolean(delta);
    }

    /**
    * <summary>
    * Include file metadata entries
    * </summary>
    */
    public bool Metadata
    {
        set => metadata = Convert.ToByte(value);
        get => Convert.ToBoolean(metadata);
    }

    public void Dispose()
    {
        revision.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionDiffArgs : IDisposable
{
    private LoreString revision_source;

    private LoreString revision_target;

    private LoreStringArray paths;

    /**
    * <summary>
    * Source revision to diff from
    * </summary>
    */
    public string RevisionSource
    {
        set
        {
            revision_source.Dispose();
            revision_source = value;
        }
        get => LoreString.ToNative(revision_source);
    }

    /**
    * <summary>
    * Target revision to diff to; empty for current
    * </summary>
    */
    public string RevisionTarget
    {
        set
        {
            revision_target.Dispose();
            revision_target = value;
        }
        get => LoreString.ToNative(revision_target);
    }

    /**
    * <summary>
    * Repository-relative paths to restrict the diff to; empty for all
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        revision_source.Dispose();
        revision_target.Dispose();
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionFindArgs : IDisposable
{
    private LoreString key;

    private LoreString _value;

    private ulong number;

    /**
    * <summary>
    * Metadata key to search for; non-empty selects key/value search
    * </summary>
    */
    public string Key
    {
        set
        {
            key.Dispose();
            key = value;
        }
        get => LoreString.ToNative(key);
    }

    /**
    * <summary>
    * Metadata value to match against `key`
    * </summary>
    */
    public string Value
    {
        set
        {
            _value.Dispose();
            _value = value;
        }
        get => LoreString.ToNative(_value);
    }

    /**
    * <summary>
    * Revision number to search for when `key` is empty; 0 disables
    * </summary>
    */
    public ulong Number
    {
        set => number = value;
        get => number;
    }

    public void Dispose()
    {
        key.Dispose();
        _value.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionHistoryArgs : IDisposable
{
    private LoreString revision;

    private LoreString branch;

    private ulong date;

    private uint length;

    private byte only_branch;

    /**
    * <summary>
    * Start from this revision; empty for current
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Restrict to this branch; empty for current
    * </summary>
    */
    public string Branch
    {
        set
        {
            branch.Dispose();
            branch = value;
        }
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Stop at revisions created before this date (Unix timestamp; 0 disables)
    * </summary>
    */
    public ulong Date
    {
        set => date = value;
        get => date;
    }

    /**
    * <summary>
    * Maximum number of revisions to return; 0 for unlimited
    * </summary>
    */
    public uint Length
    {
        set => length = value;
        get => length;
    }

    /**
    * <summary>
    * Stop when reaching a different branch
    * </summary>
    */
    public bool OnlyBranch
    {
        set => only_branch = Convert.ToByte(value);
        get => Convert.ToBoolean(only_branch);
    }

    public void Dispose()
    {
        revision.Dispose();
        branch.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionRestoreArgs : IDisposable
{
    private LoreString message;

    /**
    * <summary>
    * Commit message for the restored revision
    * </summary>
    */
    public string Message
    {
        set
        {
            message.Dispose();
            message = value;
        }
        get => LoreString.ToNative(message);
    }

    public void Dispose()
    {
        message.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionMetadataClearArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionMetadataGetArgs : IDisposable
{
    private LoreString key;

    private LoreString revision;

    /**
    * <summary>
    * Metadata key to look up
    * </summary>
    */
    public string Key
    {
        set
        {
            key.Dispose();
            key = value;
        }
        get => LoreString.ToNative(key);
    }

    /**
    * <summary>
    * Revision to get metadata for; empty for current
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    public void Dispose()
    {
        key.Dispose();
        revision.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionMetadataListArgs : IDisposable
{
    private LoreString revision;

    /**
    * <summary>
    * Revision to list metadata for; empty for current
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    public void Dispose()
    {
        revision.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionMetadataSetArgs : IDisposable
{
    private LoreStringArray keys;

    private LoreStringArray values;

    private LoreMetadataTypeArray formats;

    /**
    * <summary>
    * Metadata keys (parallel with `values` and `formats`)
    * </summary>
    */
    public string[] Keys
    {
        set
        {
            keys.Dispose();
            keys = value;
        }
        get => LoreStringArray.ToNative(keys);
    }

    /**
    * <summary>
    * Metadata values, decoded per the matching format
    * </summary>
    */
    public string[] Values
    {
        set
        {
            values.Dispose();
            values = value;
        }
        get => LoreStringArray.ToNative(values);
    }

    /**
    * <summary>
    * Value type for each entry
    * </summary>
    */
    public LoreMetadataType[] Formats
    {
        set
        {
            formats.Dispose();
            formats = value;
        }
        get => LoreMetadataTypeArray.ToNative(formats);
    }

    public void Dispose()
    {
        keys.Dispose();
        values.Dispose();
        formats.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionSyncArgs : IDisposable
{
    private LoreString revision;

    private byte forward_changes;

    private byte reset;

    private LoreStringArray root_files;

    private LoreStringArray dependency_tags;

    private byte dependency_recursive;

    private uint dependency_depth_limit;

    /**
    * <summary>
    * Revision to synchronize to; empty for branch tip
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Fast forward and keep local changes when syncing to a local revision
    * </summary>
    */
    public bool ForwardChanges
    {
        set => forward_changes = Convert.ToByte(value);
        get => Convert.ToBoolean(forward_changes);
    }

    /**
    * <summary>
    * Reset local modified files to match the incoming revision
    * </summary>
    */
    public bool Reset
    {
        set => reset = Convert.ToByte(value);
        get => Convert.ToBoolean(reset);
    }

    /**
    * <summary>
    * Root files for dependency-based selective sync
    * </summary>
    */
    public string[] RootFiles
    {
        set
        {
            root_files.Dispose();
            root_files = value;
        }
        get => LoreStringArray.ToNative(root_files);
    }

    /**
    * <summary>
    * Tags to filter dependencies by during resolution
    * </summary>
    */
    public string[] DependencyTags
    {
        set
        {
            dependency_tags.Dispose();
            dependency_tags = value;
        }
        get => LoreStringArray.ToNative(dependency_tags);
    }

    /**
    * <summary>
    * Follow transitive dependencies recursively
    * </summary>
    */
    public bool DependencyRecursive
    {
        set => dependency_recursive = Convert.ToByte(value);
        get => Convert.ToBoolean(dependency_recursive);
    }

    /**
    * <summary>
    * Maximum dependency traversal depth; 0 means unlimited
    * </summary>
    */
    public uint DependencyDepthLimit
    {
        set => dependency_depth_limit = value;
        get => dependency_depth_limit;
    }

    public void Dispose()
    {
        revision.Dispose();
        root_files.Dispose();
        dependency_tags.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionRevertArgs : IDisposable
{
    private LoreString revision;

    private LoreString message;

    private byte no_commit;

    /**
    * <summary>
    * Revision to revert
    * </summary>
    */
    public string Revision
    {
        set
        {
            revision.Dispose();
            revision = value;
        }
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * Message to use for an auto-commit if no conflicts arise
    * </summary>
    */
    public string Message
    {
        set
        {
            message.Dispose();
            message = value;
        }
        get => LoreString.ToNative(message);
    }

    /**
    * <summary>
    * Disable auto-commit even if no conflicts arise
    * </summary>
    */
    public bool NoCommit
    {
        set => no_commit = Convert.ToByte(value);
        get => Convert.ToBoolean(no_commit);
    }

    public void Dispose()
    {
        revision.Dispose();
        message.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionRevertAbortArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionRevertUnresolveArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Repository-relative paths to mark unresolved
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionRevertRestartArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Repository-relative paths to re-materialize for resolution
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionRevertResolveArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Repository-relative paths to mark resolved
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionRevertResolveMineArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Repository-relative paths to resolve in favor of "mine"
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionRevertResolveTheirsArgs : IDisposable
{
    private LoreStringArray paths;

    /**
    * <summary>
    * Repository-relative paths to resolve in favor of "theirs"
    * </summary>
    */
    public string[] Paths
    {
        set
        {
            paths.Dispose();
            paths = value;
        }
        get => LoreStringArray.ToNative(paths);
    }

    public void Dispose()
    {
        paths.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreSharedStoreCreateArgs : IDisposable
{
    private LoreString remote_url;

    private LoreString path;

    private byte make_default;

    /**
    * <summary>
    * Remote URL backing the store
    * </summary>
    */
    public string RemoteUrl
    {
        set
        {
            remote_url.Dispose();
            remote_url = value;
        }
        get => LoreString.ToNative(remote_url);
    }

    /**
    * <summary>
    * Path where the store will be created; empty string uses the default location
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Set this as the default shared store in the global config
    * </summary>
    */
    public bool MakeDefault
    {
        set => make_default = Convert.ToByte(value);
        get => Convert.ToBoolean(make_default);
    }

    public void Dispose()
    {
        remote_url.Dispose();
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreSharedStoreInfoArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreSharedStoreSetUseAutomaticallyArgs : IDisposable
{
    private byte enabled;

    /**
    * <summary>
    * Automatically use the shared store
    * </summary>
    */
    public bool Enabled
    {
        set => enabled = Convert.ToByte(value);
        get => Convert.ToBoolean(enabled);
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageOpenArgs : IDisposable
{
    private LoreString repository_path;

    private byte in_memory;

    private LoreStorageRemoteConfig remote_config;

    private byte has_remote_config;

    private ulong cache_target_bytes;

    private ulong cache_target_fragments;

    /**
    * <summary>
    * Path to an existing lore repository; must be empty when `in_memory` is set
    * </summary>
    */
    public string RepositoryPath
    {
        set
        {
            repository_path.Dispose();
            repository_path = value;
        }
        get => LoreString.ToNative(repository_path);
    }

    /**
    * <summary>
    * Open a fresh in-memory store; `repository_path` must then be empty
    * </summary>
    */
    public bool InMemory
    {
        set => in_memory = Convert.ToByte(value);
        get => Convert.ToBoolean(in_memory);
    }

    /**
    * <summary>
    * Remote endpoint binding for ops that consult a peer; honored only when `has_remote_config` is set
    * </summary>
    */
    public LoreStorageRemoteConfig RemoteConfig
    {
        set => remote_config = value;
        get => remote_config;
    }

    /**
    * <summary>
    * Activate `remote_config`; otherwise the handle has no remote
    * </summary>
    */
    public bool HasRemoteConfig
    {
        set => has_remote_config = Convert.ToByte(value);
        get => Convert.ToBoolean(has_remote_config);
    }

    /**
    * <summary>
    * Soft cap on total immutable-store bytes (compactor target). A non-zero cache target enables
* incremental background GC for the handle; `0` then selects the default. Shared disk backends
* inherit the first opener's value
    * </summary>
    */
    public ulong CacheTargetBytes
    {
        set => cache_target_bytes = value;
        get => cache_target_bytes;
    }

    /**
    * <summary>
    * Soft cap on immutable-store fragment count (evictor target). A non-zero cache target enables
* incremental background GC for the handle; `0` then selects the default
    * </summary>
    */
    public ulong CacheTargetFragments
    {
        set => cache_target_fragments = value;
        get => cache_target_fragments;
    }

    public void Dispose()
    {
        repository_path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStoragePutArgs : IDisposable
{
    private LoreStore handle;

    private LoreStoragePutItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Buffers to store; each runs independently and emits its own `PUT_ITEM_COMPLETE`
    * </summary>
    */
    public LoreStoragePutItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStoragePutItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageGetArgs : IDisposable
{
    private LoreStore handle;

    private LoreStorageGetItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Addresses to read; each runs independently and emits its own event sequence
    * </summary>
    */
    public LoreStorageGetItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStorageGetItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageCloseArgs : IDisposable
{
    private LoreStore handle;

    /**
    * <summary>
    * Handle to release; from `LORE_EVENT_STORAGE_OPENED`
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageFlushArgs : IDisposable
{
    private LoreStore handle;

    /**
    * <summary>
    * Open handle whose pending writes to flush
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageGetMetadataArgs : IDisposable
{
    private LoreStore handle;

    private LoreStorageGetMetadataItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Addresses to look up; each runs independently and emits its own `GET_METADATA_ITEM_COMPLETE`
    * </summary>
    */
    public LoreStorageGetMetadataItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStorageGetMetadataItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageObliterateArgs : IDisposable
{
    private LoreStore handle;

    private LoreStorageObliterateItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Addresses to delete; each runs independently and emits its own `OBLITERATE_ITEM_COMPLETE`
    * </summary>
    */
    public LoreStorageObliterateItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStorageObliterateItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableLoadArgs : IDisposable
{
    private LoreStore handle;

    private LoreStorageMutableLoadItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Keys to read; each runs independently and emits its own `MUTABLE_LOAD_ITEM_COMPLETE`
    * </summary>
    */
    public LoreStorageMutableLoadItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStorageMutableLoadItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableStoreArgs : IDisposable
{
    private LoreStore handle;

    private LoreStorageMutableStoreItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Key-value pairs to write; each runs independently and emits its own `MUTABLE_STORE_ITEM_COMPLETE`
    * </summary>
    */
    public LoreStorageMutableStoreItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStorageMutableStoreItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableCompareAndSwapArgs : IDisposable
{
    private LoreStore handle;

    private LoreStorageMutableCompareAndSwapItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Swaps to perform; each runs independently and emits its own `MUTABLE_COMPARE_AND_SWAP_ITEM_COMPLETE`
    * </summary>
    */
    public LoreStorageMutableCompareAndSwapItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStorageMutableCompareAndSwapItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageMutableListArgs : IDisposable
{
    private LoreStore handle;

    private LoreStorageMutableListItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Listings to perform; each runs independently and emits its own entries and terminal event
    * </summary>
    */
    public LoreStorageMutableListItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStorageMutableListItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageCopyArgs : IDisposable
{
    private LoreStore handle;

    private LoreStorageCopyItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Copy requests; each runs independently and emits its own `COPY_ITEM_COMPLETE`
    * </summary>
    */
    public LoreStorageCopyItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStorageCopyItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStoragePutFileArgs : IDisposable
{
    private LoreStore handle;

    private LoreStoragePutFileItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Files to store; each runs independently and emits its own `PUT_ITEM_COMPLETE`
    * </summary>
    */
    public LoreStoragePutFileItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStoragePutFileItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageGetFileArgs : IDisposable
{
    private LoreStore handle;

    private LoreStorageGetFileItemArray items;

    /**
    * <summary>
    * Open storage handle
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Addresses and destination paths; each runs independently
    * </summary>
    */
    public LoreStorageGetFileItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStorageGetFileItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreStorageUploadArgs : IDisposable
{
    private LoreStore handle;

    private LoreStorageUploadItemArray items;

    /**
    * <summary>
    * Open storage handle; must have been opened with `remote_config`
    * </summary>
    */
    public LoreStore Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Addresses to push to remote; each runs independently and emits its own `UPLOAD_ITEM_COMPLETE`
    * </summary>
    */
    public LoreStorageUploadItem[] Items
    {
        set
        {
            items.Dispose();
            items = value;
        }
        get => LoreStorageUploadItemArray.ToNative(items);
    }

    public void Dispose()
    {
        items.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreServiceStartArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreServiceStopArgs : IDisposable
{
    private byte all;

    /**
    * <summary>
    * Stop all repositories rather than just the current one
    * </summary>
    */
    public bool All
    {
        set => all = Convert.ToByte(value);
        get => Convert.ToBoolean(all);
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreNotificationSubscribeArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreNotificationUnsubscribeArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryMetadataGetArgs : IDisposable
{
    private LoreString key;

    /**
    * <summary>
    * Metadata key to fetch; empty string lists all entries
    * </summary>
    */
    public string Key
    {
        set
        {
            key.Dispose();
            key = value;
        }
        get => LoreString.ToNative(key);
    }

    public void Dispose()
    {
        key.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryMetadataSetArgs : IDisposable
{
    private LoreStringArray keys;

    private LoreStringArray values;

    private LoreMetadataTypeArray formats;

    /**
    * <summary>
    * Metadata keys to set, positionally aligned with `values` and `formats`
    * </summary>
    */
    public string[] Keys
    {
        set
        {
            keys.Dispose();
            keys = value;
        }
        get => LoreStringArray.ToNative(keys);
    }

    /**
    * <summary>
    * Values to set, one per key, encoded per the matching `formats` entry
    * </summary>
    */
    public string[] Values
    {
        set
        {
            values.Dispose();
            values = value;
        }
        get => LoreStringArray.ToNative(values);
    }

    /**
    * <summary>
    * Value format/type for each key-value pair
    * </summary>
    */
    public LoreMetadataType[] Formats
    {
        set
        {
            formats.Dispose();
            formats = value;
        }
        get => LoreMetadataTypeArray.ToNative(formats);
    }

    public void Dispose()
    {
        keys.Dispose();
        values.Dispose();
        formats.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryMetadataClearArgs : IDisposable
{
    private LoreStringArray keys;

    /**
    * <summary>
    * Keys to clear; empty array clears all user-defined keys
    * </summary>
    */
    public string[] Keys
    {
        set
        {
            keys.Dispose();
            keys = value;
        }
        get => LoreStringArray.ToNative(keys);
    }

    public void Dispose()
    {
        keys.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryInstanceListArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryInstancePruneArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryUpdatePathArgs : IDisposable
{
    private int _unused;

    public int Unused
    {
        set => _unused = value;
        get => _unused;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRepositoryConfigGetArgs : IDisposable
{
    private LoreString key;

    /**
    * <summary>
    * Config key to read (`remote_url` or `identity`)
    * </summary>
    */
    public string Key
    {
        set
        {
            key.Dispose();
            key = value;
        }
        get => LoreString.ToNative(key);
    }

    public void Dispose()
    {
        key.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeLoadArgs : IDisposable
{
    private LoreStore store;

    private LorePartition repository;

    private LoreHash revision_hash;

    /**
    * <summary>
    * Open storage handle the revision tree is loaded against
    * </summary>
    */
    public LoreStore Store
    {
        set => store = value;
        get => store;
    }

    /**
    * <summary>
    * Repository partition the loaded revision belongs to
    * </summary>
    */
    public LorePartition Repository
    {
        set => repository = value;
        get => repository;
    }

    /**
    * <summary>
    * Revision to open; `0` opens an empty tree for an initial commit
    * </summary>
    */
    public LoreHash RevisionHash
    {
        set => revision_hash = value;
        get => revision_hash;
    }

    public void Dispose()
    {
        repository.Dispose();
        revision_hash.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeCloseArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Revision-tree handle to release
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeResolvePathArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private LoreString path;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to resolve against
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * UTF-8 path relative to the tree root; empty resolves to the root node
    * </summary>
    */
    public string Path
    {
        set
        {
            path.Dispose();
            path = value;
        }
        get => LoreString.ToNative(path);
    }

    public void Dispose()
    {
        path.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeListChildrenArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private uint parent_node_id;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to read from
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Directory node whose children are streamed
    * </summary>
    */
    public uint ParentNodeId
    {
        set => parent_node_id = value;
        get => parent_node_id;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeNodeInfoArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private uint node_id;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to read from
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Node whose record is fetched
    * </summary>
    */
    public uint NodeId
    {
        set => node_id = value;
        get => node_id;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeInfoArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle whose revision metadata is fetched
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeNodePathArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private uint node_id;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to read from
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Node whose full UTF-8 path is reconstructed by walking parents
    * </summary>
    */
    public uint NodeId
    {
        set => node_id = value;
        get => node_id;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeAddArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private uint parent_node_id;

    private LoreString name;

    private uint kind;

    private short mode;

    private ulong size;

    private LoreAddress address;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to mutate
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Parent node the new child is added under
    * </summary>
    */
    public uint ParentNodeId
    {
        set => parent_node_id = value;
        get => parent_node_id;
    }

    /**
    * <summary>
    * UTF-8 name of the new child within its parent
    * </summary>
    */
    public string Name
    {
        set
        {
            name.Dispose();
            name = value;
        }
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * `NodeKind` encoding: FILE=1, DIRECTORY=2, LINK=3
    * </summary>
    */
    public uint Kind
    {
        set => kind = value;
        get => kind;
    }

    /**
    * <summary>
    * POSIX permission bits for the new node
    * </summary>
    */
    public short Mode
    {
        set => mode = value;
        get => mode;
    }

    /**
    * <summary>
    * Content size in bytes (leaf nodes)
    * </summary>
    */
    public ulong Size
    {
        set => size = value;
        get => size;
    }

    /**
    * <summary>
    * Content address `(hash, file_id context)` of the new node
    * </summary>
    */
    public LoreAddress Address
    {
        set => address = value;
        get => address;
    }

    public void Dispose()
    {
        name.Dispose();
        address.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeDeleteArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private uint node_id;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to mutate
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Subtree root to mark deleted, including its transitive children
    * </summary>
    */
    public uint NodeId
    {
        set => node_id = value;
        get => node_id;
    }

    public void Dispose() { }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeModifyArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private uint node_id;

    private short mode;

    private ulong size;

    private LoreAddress address;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to mutate
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Leaf node to update; non-leaf targets are rejected
    * </summary>
    */
    public uint NodeId
    {
        set => node_id = value;
        get => node_id;
    }

    /**
    * <summary>
    * New POSIX permission bits
    * </summary>
    */
    public short Mode
    {
        set => mode = value;
        get => mode;
    }

    /**
    * <summary>
    * New content size in bytes
    * </summary>
    */
    public ulong Size
    {
        set => size = value;
        get => size;
    }

    /**
    * <summary>
    * New content address; the existing `file_id` context is preserved
    * </summary>
    */
    public LoreAddress Address
    {
        set => address = value;
        get => address;
    }

    public void Dispose()
    {
        address.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeMoveArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private uint node_id;

    private uint destination_parent_id;

    private LoreString dst_name;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to mutate
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Node to move; its `file_id` is preserved across the move
    * </summary>
    */
    public uint NodeId
    {
        set => node_id = value;
        get => node_id;
    }

    /**
    * <summary>
    * Parent node the moved node is reparented under
    * </summary>
    */
    public uint DestinationParentId
    {
        set => destination_parent_id = value;
        get => destination_parent_id;
    }

    /**
    * <summary>
    * UTF-8 name the moved node takes at the destination
    * </summary>
    */
    public string DstName
    {
        set
        {
            dst_name.Dispose();
            dst_name = value;
        }
        get => LoreString.ToNative(dst_name);
    }

    public void Dispose()
    {
        dst_name.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeMetadataSetArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private LoreString key;

    private LoreString _value;

    private uint format;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to mutate
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Metadata key; re-setting it overwrites the pending value
    * </summary>
    */
    public string Key
    {
        set
        {
            key.Dispose();
            key = value;
        }
        get => LoreString.ToNative(key);
    }

    /**
    * <summary>
    * Value stored under the key
    * </summary>
    */
    public string Value
    {
        set
        {
            _value.Dispose();
            _value = value;
        }
        get => LoreString.ToNative(_value);
    }

    /**
    * <summary>
    * Value encoding, matching `LoreRevisionMetadataSetArgs::formats`
    * </summary>
    */
    public uint Format
    {
        set => format = value;
        get => format;
    }

    public void Dispose()
    {
        key.Dispose();
        _value.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeMetadataGetArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private LoreString key;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to read from
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Metadata key to read; pending edits take precedence over the revision
    * </summary>
    */
    public string Key
    {
        set
        {
            key.Dispose();
            key = value;
        }
        get => LoreString.ToNative(key);
    }

    public void Dispose()
    {
        key.Dispose();
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct LoreRevisionTreeCommitArgs : IDisposable
{
    private ulong id;

    private LoreRevisionTree handle;

    private LoreBranchId branch;

    private LoreRevisionTreeCommitOptions options;

    /**
    * <summary>
    * Per-call correlation id echoed back in events
    * </summary>
    */
    public ulong Id
    {
        set => id = value;
        get => id;
    }

    /**
    * <summary>
    * Loaded revision-tree handle to freeze and commit
    * </summary>
    */
    public LoreRevisionTree Handle
    {
        set => handle = value;
        get => handle;
    }

    /**
    * <summary>
    * Branch whose tip is atomically advanced to the new revision
    * </summary>
    */
    public LoreBranchId Branch
    {
        set => branch = value;
        get => branch;
    }

    /**
    * <summary>
    * Commit tuneables (local-only vs remote-uploading)
    * </summary>
    */
    public LoreRevisionTreeCommitOptions Options
    {
        set => options = value;
        get => options;
    }

    public void Dispose()
    {
        branch.Dispose();
    }
}
}
