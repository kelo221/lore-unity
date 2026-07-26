using System;
using System.Collections.Generic;

namespace LoreVcs.Unity.Editor.UI
{
    internal enum LoreOperationKind
    {
        Read,
        Mutation
    }

    internal sealed class LoreRepositorySnapshot
    {
        public string RepositoryPath { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string Revision { get; set; } = string.Empty;
        public ulong RevisionNumber { get; set; }
        public bool LocalAhead { get; set; }
        public bool RemoteAhead { get; set; }
        public bool RemoteAvailable { get; set; }
        public bool RemoteAuthorized { get; set; }
        public List<LoreFileStatusItem> Files { get; } = new List<LoreFileStatusItem>();

        public bool HasDirtyFiles
        {
            get
            {
                for (var i = 0; i < Files.Count; i++)
                {
                    if (Files[i].Dirty || Files[i].Staged || Files[i].Conflict)
                        return true;
                }
                return false;
            }
        }
    }

    internal sealed class LoreFileStatusItem
    {
        public string Path { get; set; } = string.Empty;
        public string FromPath { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public ulong Size { get; set; }
        public bool Staged { get; set; }
        public bool Dirty { get; set; }
        public bool Conflict { get; set; }
        public bool Unresolved { get; set; }

        public string State
        {
            get
            {
                if (Unresolved)
                    return "Conflict";
                if (Staged && Dirty)
                    return "Staged + dirty";
                if (Staged)
                    return "Staged";
                return Dirty ? "Dirty" : "Tracked";
            }
        }
    }

    internal sealed class LoreBranchItem
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Latest { get; set; } = string.Empty;
        public string Creator { get; set; } = string.Empty;
        public DateTime CreatedUtc { get; set; }
        public bool IsCurrent { get; set; }
        public bool Archived { get; set; }
    }

    internal sealed class LoreBranchComparison
    {
        public string Source { get; set; } = string.Empty;
        public string Target { get; set; } = string.Empty;
        public List<LoreBranchChangeItem> Changes { get; } =
            new List<LoreBranchChangeItem>();
        public List<LoreBranchConflictItem> Conflicts { get; } =
            new List<LoreBranchConflictItem>();
    }

    internal sealed class LoreBranchChangeItem
    {
        public string Path { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public bool AutoMerged { get; set; }
    }

    internal sealed class LoreBranchConflictItem
    {
        public string Path { get; set; } = string.Empty;
        public string SourceAction { get; set; } = string.Empty;
        public string TargetAction { get; set; } = string.Empty;
    }

    internal sealed class LoreRevisionItem
    {
        public string Revision { get; set; } = string.Empty;
        public ulong Number { get; set; }
        public string Parent { get; set; } = string.Empty;
    }

    internal sealed class LoreRevisionDetails
    {
        public string Revision { get; set; } = string.Empty;
        public ulong Number { get; set; }
        public string Diff { get; set; } = string.Empty;
        public List<LoreRevisionChangeItem> Changes { get; } =
            new List<LoreRevisionChangeItem>();
        public List<LoreMetadataItem> Metadata { get; } = new List<LoreMetadataItem>();
    }

    internal sealed class LoreRevisionChangeItem
    {
        public string Path { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public ulong Size { get; set; }
        public bool Merged { get; set; }
    }

    internal sealed class LoreMetadataItem
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    internal sealed class LoreLockItem
    {
        public string Path { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public DateTime LockedAtUtc { get; set; }
    }

    [Serializable]
    internal sealed class LoreServerProfile
    {
        public string Id = Guid.NewGuid().ToString("N");
        public string Name = "Local Lore";
        public string Endpoint = "lore://127.0.0.1:41337";
        public string BrokerAuthUrl = string.Empty;
        public string SelectedUserId = string.Empty;
        public string TrustedLoginHost = string.Empty;
    }

    [Serializable]
    internal sealed class LoreEditorSettingsData
    {
        public List<LoreServerProfile> Profiles = new List<LoreServerProfile>();
        public string ActiveProfileId = string.Empty;
    }

    internal enum LoreConnectionState
    {
        Unreachable,
        ReachableAuthenticationNotConfigured,
        ReachableSignedOut,
        AccountSelectionRequired,
        AuthenticatedUnauthorized,
        Ready
    }

    internal sealed class LoreConnectionResult
    {
        public string Endpoint { get; set; } = string.Empty;
        public LoreConnectionState State { get; set; }
        public string BrokerAuthUrl { get; set; } = string.Empty;
        public string BrokerHost { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string LoginHost { get; set; } = string.Empty;
        public string CorrelationId { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public bool Reachable => State != LoreConnectionState.Unreachable;
        public bool Authenticated =>
            State == LoreConnectionState.AuthenticatedUnauthorized ||
            State == LoreConnectionState.Ready;
    }

    internal sealed class LoreAccountItem
    {
        public string BrokerAuthUrl { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string AuthorizedDomains { get; set; } = string.Empty;
        public DateTime ExpiresUtc { get; set; }

        public string Label
        {
            get
            {
                var name = string.IsNullOrWhiteSpace(DisplayName)
                    ? UserId
                    : DisplayName;
                var account = string.IsNullOrWhiteSpace(UserId)
                    ? string.Empty
                    : "  ·  " + (UserId.Length <= 8
                        ? UserId
                        : UserId.Substring(0, 8));
                return (string.IsNullOrWhiteSpace(BrokerAuthUrl)
                    ? name
                    : name + "  ·  " + LoreConnectionClassifier.BrokerHost(
                        BrokerAuthUrl)) + account;
            }
        }
    }

    internal enum LoreExternalTokenKind
    {
        EntraWorkload,
        TestBroker
    }

    internal sealed class LoreRemoteRepository
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    internal sealed class LoreOperationException : Exception
    {
        public string UserMessage { get; }
        public int ErrorCode { get; }
        public uint ErrorCategory { get; }
        public IReadOnlyList<string> Details { get; }
        public string CorrelationId { get; }

        public LoreOperationException(string userMessage, Exception inner)
            : this(
                userMessage,
                inner,
                0,
                0,
                Array.Empty<string>(),
                string.Empty)
        {
        }

        public LoreOperationException(
            string userMessage,
            Exception inner,
            int errorCode,
            uint errorCategory,
            IReadOnlyList<string> details,
            string correlationId)
            : base(userMessage, inner)
        {
            UserMessage = userMessage;
            ErrorCode = errorCode;
            ErrorCategory = errorCategory;
            Details = details ?? Array.Empty<string>();
            CorrelationId = correlationId ?? string.Empty;
        }
    }
}
