// Copyright Epic Games, Inc. All Rights Reserved.

namespace LoreVcs.Types.Events
{

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using LoreVcs.Types;
using LoreVcs.Types.Enums;

#pragma warning disable CS9084

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreProgressEventData
{
    private uint _unused;

    /**
    * <summary>
    * Placeholder field; carries no meaningful value.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreProgressEventDataFFI : IDisposable
{
    private _LoreProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreProgressEventDataFFI(_LoreProgressEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreProgressEventDataFFI From(_LoreProgressEventData* input) =>
        new LoreProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreProgressEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreProgressEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreProgressEventData()
        : base(LoreEventTag.PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreErrorEventData
{
    private uint error_type;

    private LoreString error_inner;

    /**
    * <summary>
    * The error code, matching one of the error codes.
    * </summary>
    */
    public uint ErrorType
    {
        get => error_type;
    }

    /**
    * <summary>
    * The underlying error message.
    * </summary>
    */
    public string ErrorInner
    {
        get => LoreString.ToNative(error_inner);
    }
}

public sealed unsafe class LoreErrorEventDataFFI : IDisposable
{
    private _LoreErrorEventData* loreEvent;
    private bool disposed = false;

    private LoreErrorEventDataFFI(_LoreErrorEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreErrorEventDataFFI From(_LoreErrorEventData* input) =>
        new LoreErrorEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint ErrorType
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorType;
        }
    }

    public string ErrorInner
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorInner;
        }
    }

    public LoreErrorEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreErrorEventData
        {
            ErrorType = ErrorType,

            ErrorInner = ErrorInner,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreErrorEventData : LoreEvent
{
    public uint ErrorType { get; set; }

    public string ErrorInner { get; set; } = string.Empty;

    public LoreErrorEventData()
        : base(LoreEventTag.ERROR) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCompleteEventData
{
    private int status;

    private LoreErrorDetail error;

    /**
    * <summary>
    * The completion status code of the operation.
    * </summary>
    */
    public int Status
    {
        get => status;
    }

    /**
    * <summary>
    * The error detail for the operation. The empty default detail on
* success; the populated detail on failure. `#[serde(default)]` lets an
* older payload that lacks this field deserialize: the detail then reads
* back as the empty default with an empty trace list.
    * </summary>
    */
    public LoreErrorDetail Error
    {
        get => error;
    }
}

public sealed unsafe class LoreCompleteEventDataFFI : IDisposable
{
    private _LoreCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreCompleteEventDataFFI(_LoreCompleteEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCompleteEventDataFFI From(_LoreCompleteEventData* input) =>
        new LoreCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public int Status
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Status;
        }
    }

    public LoreErrorDetail Error
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Error;
        }
    }

    public LoreCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCompleteEventData
        {
            Status = Status,

            Error = Error,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCompleteEventData : LoreEvent
{
    public int Status { get; set; }

    public LoreErrorDetail Error { get; set; } = new();

    public LoreCompleteEventData()
        : base(LoreEventTag.COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreMetadataEventData
{
    private LoreString key;

    private LoreMetadata value;

    /**
    * <summary>
    * The metadata key.
    * </summary>
    */
    public string Key
    {
        get => LoreString.ToNative(key);
    }

    /**
    * <summary>
    * The metadata value.
    * </summary>
    */
    public LoreMetadata Value
    {
        get => value;
    }
}

public sealed unsafe class LoreMetadataEventDataFFI : IDisposable
{
    private _LoreMetadataEventData* loreEvent;
    private bool disposed = false;

    private LoreMetadataEventDataFFI(_LoreMetadataEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreMetadataEventDataFFI From(_LoreMetadataEventData* input) =>
        new LoreMetadataEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Key
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Key;
        }
    }

    public LoreMetadata Value
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Value;
        }
    }

    public LoreMetadataEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreMetadataEventData
        {
            Key = Key,

            Value = Value.Clone(),
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreMetadataEventData : LoreEvent
{
    public string Key { get; set; } = string.Empty;

    public LoreMetadata Value { get; set; }

    public LoreMetadataEventData()
        : base(LoreEventTag.METADATA) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLogEventData
{
    private LoreLogLevel level;

    private uint category;

    private ulong timestamp;

    private LoreString location;

    private LoreString message;

    /**
    * <summary>
    * The severity level of the log message.
    * </summary>
    */
    public LoreLogLevel Level
    {
        get => level;
    }

    /**
    * <summary>
    * The category of the log message.
    * </summary>
    */
    public uint Category
    {
        get => category;
    }

    /**
    * <summary>
    * The time the message was produced.
    * </summary>
    */
    public ulong Timestamp
    {
        get => timestamp;
    }

    /**
    * <summary>
    * The source location that produced the message.
    * </summary>
    */
    public string Location
    {
        get => LoreString.ToNative(location);
    }

    /**
    * <summary>
    * The log message text.
    * </summary>
    */
    public string Message
    {
        get => LoreString.ToNative(message);
    }
}

public sealed unsafe class LoreLogEventDataFFI : IDisposable
{
    private _LoreLogEventData* loreEvent;
    private bool disposed = false;

    private LoreLogEventDataFFI(_LoreLogEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLogEventDataFFI From(_LoreLogEventData* input) =>
        new LoreLogEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreLogLevel Level
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Level;
        }
    }

    public uint Category
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Category;
        }
    }

    public ulong Timestamp
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Timestamp;
        }
    }

    public string Location
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Location;
        }
    }

    public string Message
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Message;
        }
    }

    public LoreLogEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLogEventData
        {
            Level = Level,

            Category = Category,

            Timestamp = Timestamp,

            Location = Location,

            Message = Message,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLogEventData : LoreEvent
{
    public LoreLogLevel Level { get; set; } = LoreLogLevel.NONE;

    public uint Category { get; set; }

    public ulong Timestamp { get; set; }

    public string Location { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public LoreLogEventData()
        : base(LoreEventTag.LOG) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreEndEventData
{
    private uint unused;

    /**
    * <summary>
    * Placeholder field; carries no meaningful value.
    * </summary>
    */
    public uint Unused
    {
        get => unused;
    }
}

public sealed unsafe class LoreEndEventDataFFI : IDisposable
{
    private _LoreEndEventData* loreEvent;
    private bool disposed = false;

    private LoreEndEventDataFFI(_LoreEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreEndEventDataFFI From(_LoreEndEventData* input) =>
        new LoreEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreEndEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreEndEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreEndEventData()
        : base(LoreEventTag.END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreMaintenanceEventData
{
    private LoreString message;

    /**
    * <summary>
    * The maintenance message text.
    * </summary>
    */
    public string Message
    {
        get => LoreString.ToNative(message);
    }
}

public sealed unsafe class LoreMaintenanceEventDataFFI : IDisposable
{
    private _LoreMaintenanceEventData* loreEvent;
    private bool disposed = false;

    private LoreMaintenanceEventDataFFI(_LoreMaintenanceEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreMaintenanceEventDataFFI From(_LoreMaintenanceEventData* input) =>
        new LoreMaintenanceEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Message
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Message;
        }
    }

    public LoreMaintenanceEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreMaintenanceEventData { Message = Message };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreMaintenanceEventData : LoreEvent
{
    public string Message { get; set; } = string.Empty;

    public LoreMaintenanceEventData()
        : base(LoreEventTag.MAINTENANCE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreAuthUrlEventData
{
    private LoreString url;

    /**
    * <summary>
    * Authentication URL
    * </summary>
    */
    public string Url
    {
        get => LoreString.ToNative(url);
    }
}

public sealed unsafe class LoreAuthUrlEventDataFFI : IDisposable
{
    private _LoreAuthUrlEventData* loreEvent;
    private bool disposed = false;

    private LoreAuthUrlEventDataFFI(_LoreAuthUrlEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreAuthUrlEventDataFFI From(_LoreAuthUrlEventData* input) =>
        new LoreAuthUrlEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Url
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Url;
        }
    }

    public LoreAuthUrlEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreAuthUrlEventData { Url = Url };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreAuthUrlEventData : LoreEvent
{
    public string Url { get; set; } = string.Empty;

    public LoreAuthUrlEventData()
        : base(LoreEventTag.AUTH_URL) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreAuthUserInfoEventData
{
    private LoreString id;

    private LoreString name;

    /**
    * <summary>
    * User identity
    * </summary>
    */
    public string Id
    {
        get => LoreString.ToNative(id);
    }

    /**
    * <summary>
    * Display name for the user
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }
}

public sealed unsafe class LoreAuthUserInfoEventDataFFI : IDisposable
{
    private _LoreAuthUserInfoEventData* loreEvent;
    private bool disposed = false;

    private LoreAuthUserInfoEventDataFFI(_LoreAuthUserInfoEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreAuthUserInfoEventDataFFI From(_LoreAuthUserInfoEventData* input) =>
        new LoreAuthUserInfoEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public LoreAuthUserInfoEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreAuthUserInfoEventData
        {
            Id = Id,

            Name = Name,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreAuthUserInfoEventData : LoreEvent
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public LoreAuthUserInfoEventData()
        : base(LoreEventTag.AUTH_USER_INFO) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreAuthUserTokenEventData
{
    private LoreString id;

    private LoreString name;

    private LoreString token;

    private LoreString preferred_username;

    private byte flag_service_account;

    private ulong expires;

    /**
    * <summary>
    * User identity
    * </summary>
    */
    public string Id
    {
        get => LoreString.ToNative(id);
    }

    /**
    * <summary>
    * Display name for the user
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * The token string
    * </summary>
    */
    public string Token
    {
        get => LoreString.ToNative(token);
    }

    /**
    * <summary>
    * Preferred username from the token
    * </summary>
    */
    public string PreferredUsername
    {
        get => LoreString.ToNative(preferred_username);
    }

    /**
    * <summary>
    * Non-zero if the identity is a service account
    * </summary>
    */
    public bool FlagServiceAccount
    {
        get => Convert.ToBoolean(flag_service_account);
    }

    /**
    * <summary>
    * Expiry time in milliseconds since UNIX epoch, or 0 if unavailable
    * </summary>
    */
    public ulong Expires
    {
        get => expires;
    }
}

public sealed unsafe class LoreAuthUserTokenEventDataFFI : IDisposable
{
    private _LoreAuthUserTokenEventData* loreEvent;
    private bool disposed = false;

    private LoreAuthUserTokenEventDataFFI(_LoreAuthUserTokenEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreAuthUserTokenEventDataFFI From(_LoreAuthUserTokenEventData* input) =>
        new LoreAuthUserTokenEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public string Token
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Token;
        }
    }

    public string PreferredUsername
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->PreferredUsername;
        }
    }

    public bool FlagServiceAccount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagServiceAccount;
        }
    }

    public ulong Expires
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Expires;
        }
    }

    public LoreAuthUserTokenEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreAuthUserTokenEventData
        {
            Id = Id,

            Name = Name,

            Token = Token,

            PreferredUsername = PreferredUsername,

            FlagServiceAccount = FlagServiceAccount,

            Expires = Expires,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreAuthUserTokenEventData : LoreEvent
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Token { get; set; } = string.Empty;

    public string PreferredUsername { get; set; } = string.Empty;

    public bool FlagServiceAccount { get; set; }

    public ulong Expires { get; set; }

    public LoreAuthUserTokenEventData()
        : base(LoreEventTag.AUTH_USER_TOKEN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreAuthIdentityEventData
{
    private LoreString auth_url;

    private LoreString resource;

    private LoreString user_id;

    private LoreString authorized_domains;

    private ulong expires;

    private LoreString token;

    /**
    * <summary>
    * Auth service URL
    * </summary>
    */
    public string AuthUrl
    {
        get => LoreString.ToNative(auth_url);
    }

    /**
    * <summary>
    * Resource ID (empty for authentication tokens)
    * </summary>
    */
    public string Resource
    {
        get => LoreString.ToNative(resource);
    }

    /**
    * <summary>
    * User identity
    * </summary>
    */
    public string UserId
    {
        get => LoreString.ToNative(user_id);
    }

    /**
    * <summary>
    * Comma-separated list of authorized root domains
    * </summary>
    */
    public string AuthorizedDomains
    {
        get => LoreString.ToNative(authorized_domains);
    }

    /**
    * <summary>
    * Expiry time in milliseconds since UNIX epoch, or 0 if unavailable
    * </summary>
    */
    public ulong Expires
    {
        get => expires;
    }

    /**
    * <summary>
    * Cached token (only populated when requested)
    * </summary>
    */
    public string Token
    {
        get => LoreString.ToNative(token);
    }
}

public sealed unsafe class LoreAuthIdentityEventDataFFI : IDisposable
{
    private _LoreAuthIdentityEventData* loreEvent;
    private bool disposed = false;

    private LoreAuthIdentityEventDataFFI(_LoreAuthIdentityEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreAuthIdentityEventDataFFI From(_LoreAuthIdentityEventData* input) =>
        new LoreAuthIdentityEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string AuthUrl
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->AuthUrl;
        }
    }

    public string Resource
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Resource;
        }
    }

    public string UserId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->UserId;
        }
    }

    public string AuthorizedDomains
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->AuthorizedDomains;
        }
    }

    public ulong Expires
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Expires;
        }
    }

    public string Token
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Token;
        }
    }

    public LoreAuthIdentityEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreAuthIdentityEventData
        {
            AuthUrl = AuthUrl,

            Resource = Resource,

            UserId = UserId,

            AuthorizedDomains = AuthorizedDomains,

            Expires = Expires,

            Token = Token,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreAuthIdentityEventData : LoreEvent
{
    public string AuthUrl { get; set; } = string.Empty;

    public string Resource { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public string AuthorizedDomains { get; set; } = string.Empty;

    public ulong Expires { get; set; }

    public string Token { get; set; } = string.Empty;

    public LoreAuthIdentityEventData()
        : base(LoreEventTag.AUTH_IDENTITY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchCreateEventData
{
    private LoreString name;

    private LoreHash latest;

    private byte is_commit;

    /**
    * <summary>
    * Name of the created branch.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * Latest revision the new branch points at.
    * </summary>
    */
    public LoreHash Latest
    {
        get => latest;
    }

    /**
    * <summary>
    * Set when creating the branch also produced a new commit.
    * </summary>
    */
    public bool IsCommit
    {
        get => Convert.ToBoolean(is_commit);
    }
}

public sealed unsafe class LoreBranchCreateEventDataFFI : IDisposable
{
    private _LoreBranchCreateEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchCreateEventDataFFI(_LoreBranchCreateEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchCreateEventDataFFI From(_LoreBranchCreateEventData* input) =>
        new LoreBranchCreateEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public LoreHash Latest
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Latest;
        }
    }

    public bool IsCommit
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsCommit;
        }
    }

    public LoreBranchCreateEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchCreateEventData
        {
            Name = Name,

            Latest = Latest.Data,

            IsCommit = IsCommit,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchCreateEventData : LoreEvent
{
    public string Name { get; set; } = string.Empty;

    public byte[] Latest { get; set; } = Array.Empty<byte>();

    public bool IsCommit { get; set; }

    public LoreBranchCreateEventData()
        : base(LoreEventTag.BRANCH_CREATE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMultipleInstanceEventData
{
    private LoreBranchId branch;

    private LoreInstanceIdArray instance_ids;

    private LoreStringArray instance_paths;

    /**
    * <summary>
    * The branch checked out by more than one instance
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Identifiers of the other instances on the branch
    * </summary>
    */
    public byte[][] InstanceIds
    {
        get => LoreInstanceIdArray.ToNative(instance_ids);
    }

    /**
    * <summary>
    * Filesystem paths of the other instances on the branch
    * </summary>
    */
    public string[] InstancePaths
    {
        get => LoreStringArray.ToNative(instance_paths);
    }
}

public sealed unsafe class LoreBranchMultipleInstanceEventDataFFI : IDisposable
{
    private _LoreBranchMultipleInstanceEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMultipleInstanceEventDataFFI(_LoreBranchMultipleInstanceEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMultipleInstanceEventDataFFI From(
        _LoreBranchMultipleInstanceEventData* input
    ) => new LoreBranchMultipleInstanceEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public byte[][] InstanceIds
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->InstanceIds;
        }
    }

    public string[] InstancePaths
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->InstancePaths;
        }
    }

    public LoreBranchMultipleInstanceEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMultipleInstanceEventData
        {
            Branch = Branch.Data,

            InstanceIds = InstanceIds,

            InstancePaths = InstancePaths,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMultipleInstanceEventData : LoreEvent
{
    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public byte[][] InstanceIds { get; set; } = Array.Empty<byte[]>();

    public string[] InstancePaths { get; set; } = Array.Empty<string>();

    public LoreBranchMultipleInstanceEventData()
        : base(LoreEventTag.BRANCH_MULTIPLE_INSTANCE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchArchiveEventData
{
    private LoreString name;

    /**
    * <summary>
    * Name of the archived branch.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }
}

public sealed unsafe class LoreBranchArchiveEventDataFFI : IDisposable
{
    private _LoreBranchArchiveEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchArchiveEventDataFFI(_LoreBranchArchiveEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchArchiveEventDataFFI From(_LoreBranchArchiveEventData* input) =>
        new LoreBranchArchiveEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public LoreBranchArchiveEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchArchiveEventData { Name = Name };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchArchiveEventData : LoreEvent
{
    public string Name { get; set; } = string.Empty;

    public LoreBranchArchiveEventData()
        : base(LoreEventTag.BRANCH_ARCHIVE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchListBeginEventData
{
    private LoreBranchLocation location;

    /**
    * <summary>
    * Location the listed branches come from.
    * </summary>
    */
    public LoreBranchLocation Location
    {
        get => location;
    }
}

public sealed unsafe class LoreBranchListBeginEventDataFFI : IDisposable
{
    private _LoreBranchListBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchListBeginEventDataFFI(_LoreBranchListBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchListBeginEventDataFFI From(_LoreBranchListBeginEventData* input) =>
        new LoreBranchListBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchLocation Location
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Location;
        }
    }

    public LoreBranchListBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchListBeginEventData { Location = Location };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchListBeginEventData : LoreEvent
{
    public LoreBranchLocation Location { get; set; } = LoreBranchLocation.LOCAL;

    public LoreBranchListBeginEventData()
        : base(LoreEventTag.BRANCH_LIST_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchListEntryEventData
{
    private LoreBranchLocation location;

    private LoreBranchId id;

    private LoreString name;

    private LoreString category;

    private LoreHash latest;

    private LoreBranchPointArray stack;

    private LoreString creator;

    private ulong created;

    private byte is_current;

    private byte archived;

    /**
    * <summary>
    * Location this branch comes from.
    * </summary>
    */
    public LoreBranchLocation Location
    {
        get => location;
    }

    /**
    * <summary>
    * Branch identifier.
    * </summary>
    */
    public LoreBranchId Id
    {
        get => id;
    }

    /**
    * <summary>
    * Branch name.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * Branch category.
    * </summary>
    */
    public string Category
    {
        get => LoreString.ToNative(category);
    }

    /**
    * <summary>
    * Latest revision the branch points at.
    * </summary>
    */
    public LoreHash Latest
    {
        get => latest;
    }

    /**
    * <summary>
    * Stack of branch points this branch was created from.
    * </summary>
    */
    public LoreBranchPoint[] Stack
    {
        get => LoreBranchPointArray.ToNative(stack);
    }

    /**
    * <summary>
    * Identifier of the user who created the branch.
    * </summary>
    */
    public string Creator
    {
        get => LoreString.ToNative(creator);
    }

    /**
    * <summary>
    * Creation time of the branch as a timestamp.
    * </summary>
    */
    public ulong Created
    {
        get => created;
    }

    /**
    * <summary>
    * Set when this branch is the current branch.
    * </summary>
    */
    public bool IsCurrent
    {
        get => Convert.ToBoolean(is_current);
    }

    /**
    * <summary>
    * Set when this branch has been archived.
    * </summary>
    */
    public bool Archived
    {
        get => Convert.ToBoolean(archived);
    }
}

public sealed unsafe class LoreBranchListEntryEventDataFFI : IDisposable
{
    private _LoreBranchListEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchListEntryEventDataFFI(_LoreBranchListEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchListEntryEventDataFFI From(_LoreBranchListEntryEventData* input) =>
        new LoreBranchListEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchLocation Location
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Location;
        }
    }

    public LoreBranchId Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public string Category
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Category;
        }
    }

    public LoreHash Latest
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Latest;
        }
    }

    public LoreBranchPoint[] Stack
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Stack;
        }
    }

    public string Creator
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Creator;
        }
    }

    public ulong Created
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Created;
        }
    }

    public bool IsCurrent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsCurrent;
        }
    }

    public bool Archived
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Archived;
        }
    }

    public LoreBranchListEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchListEntryEventData
        {
            Location = Location,

            Id = Id.Data,

            Name = Name,

            Category = Category,

            Latest = Latest.Data,

            Stack = Stack,

            Creator = Creator,

            Created = Created,

            IsCurrent = IsCurrent,

            Archived = Archived,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchListEntryEventData : LoreEvent
{
    public LoreBranchLocation Location { get; set; } = LoreBranchLocation.LOCAL;

    public byte[] Id { get; set; } = Array.Empty<byte>();

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public byte[] Latest { get; set; } = Array.Empty<byte>();

    public LoreBranchPoint[] Stack { get; set; } = Array.Empty<LoreBranchPoint>();

    public string Creator { get; set; } = string.Empty;

    public ulong Created { get; set; }

    public bool IsCurrent { get; set; }

    public bool Archived { get; set; }

    public LoreBranchListEntryEventData()
        : base(LoreEventTag.BRANCH_LIST_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchListEndEventData
{
    private LoreBranchLocation location;

    private ulong count;

    /**
    * <summary>
    * Location the listed branches came from.
    * </summary>
    */
    public LoreBranchLocation Location
    {
        get => location;
    }

    /**
    * <summary>
    * Number of branches that were listed.
    * </summary>
    */
    public ulong Count
    {
        get => count;
    }
}

public sealed unsafe class LoreBranchListEndEventDataFFI : IDisposable
{
    private _LoreBranchListEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchListEndEventDataFFI(_LoreBranchListEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchListEndEventDataFFI From(_LoreBranchListEndEventData* input) =>
        new LoreBranchListEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchLocation Location
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Location;
        }
    }

    public ulong Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreBranchListEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchListEndEventData
        {
            Location = Location,

            Count = Count,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchListEndEventData : LoreEvent
{
    public LoreBranchLocation Location { get; set; } = LoreBranchLocation.LOCAL;

    public ulong Count { get; set; }

    public LoreBranchListEndEventData()
        : base(LoreEventTag.BRANCH_LIST_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeAbortBeginEventData
{
    private LoreHash state_staged_revision;

    private LoreHash state_current_revision;

    /**
    * <summary>
    * The staged revision being discarded.
    * </summary>
    */
    public LoreHash StateStagedRevision
    {
        get => state_staged_revision;
    }

    /**
    * <summary>
    * The current revision the working state returns to.
    * </summary>
    */
    public LoreHash StateCurrentRevision
    {
        get => state_current_revision;
    }
}

public sealed unsafe class LoreBranchMergeAbortBeginEventDataFFI : IDisposable
{
    private _LoreBranchMergeAbortBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeAbortBeginEventDataFFI(_LoreBranchMergeAbortBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeAbortBeginEventDataFFI From(
        _LoreBranchMergeAbortBeginEventData* input
    ) => new LoreBranchMergeAbortBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash StateStagedRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->StateStagedRevision;
        }
    }

    public LoreHash StateCurrentRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->StateCurrentRevision;
        }
    }

    public LoreBranchMergeAbortBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeAbortBeginEventData
        {
            StateStagedRevision = StateStagedRevision.Data,

            StateCurrentRevision = StateCurrentRevision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeAbortBeginEventData : LoreEvent
{
    public byte[] StateStagedRevision { get; set; } = Array.Empty<byte>();

    public byte[] StateCurrentRevision { get; set; } = Array.Empty<byte>();

    public LoreBranchMergeAbortBeginEventData()
        : base(LoreEventTag.BRANCH_MERGE_ABORT_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeAbortEndEventData
{
    private uint _unused;

    /**
    * <summary>
    * Placeholder field. The event carries no payload.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreBranchMergeAbortEndEventDataFFI : IDisposable
{
    private _LoreBranchMergeAbortEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeAbortEndEventDataFFI(_LoreBranchMergeAbortEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeAbortEndEventDataFFI From(
        _LoreBranchMergeAbortEndEventData* input
    ) => new LoreBranchMergeAbortEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreBranchMergeAbortEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeAbortEndEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeAbortEndEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreBranchMergeAbortEndEventData()
        : base(LoreEventTag.BRANCH_MERGE_ABORT_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchInfoEventData
{
    private LoreBranchId id;

    private LoreString name;

    private LoreString category;

    private LoreHash latest;

    private LoreHash latest_remote;

    private LoreBranchId parent;

    private LoreHash branch_point;

    private LoreString creator;

    private ulong created;

    private LoreBranchPointArray stack;

    private byte archived;

    /**
    * <summary>
    * Branch identifier.
    * </summary>
    */
    public LoreBranchId Id
    {
        get => id;
    }

    /**
    * <summary>
    * Branch name.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * Branch category.
    * </summary>
    */
    public string Category
    {
        get => LoreString.ToNative(category);
    }

    /**
    * <summary>
    * Latest revision known locally for the branch.
    * </summary>
    */
    public LoreHash Latest
    {
        get => latest;
    }

    /**
    * <summary>
    * Latest revision known on the remote for the branch.
    * </summary>
    */
    public LoreHash LatestRemote
    {
        get => latest_remote;
    }

    /**
    * <summary>
    * Identifier of the parent branch.
    * </summary>
    */
    public LoreBranchId Parent
    {
        get => parent;
    }

    /**
    * <summary>
    * Revision on the parent branch where this branch was created.
    * </summary>
    */
    public LoreHash BranchPoint
    {
        get => branch_point;
    }

    /**
    * <summary>
    * Identifier of the user who created the branch.
    * </summary>
    */
    public string Creator
    {
        get => LoreString.ToNative(creator);
    }

    /**
    * <summary>
    * Creation time of the branch as a timestamp.
    * </summary>
    */
    public ulong Created
    {
        get => created;
    }

    /**
    * <summary>
    * Stack of branch points this branch was created from.
    * </summary>
    */
    public LoreBranchPoint[] Stack
    {
        get => LoreBranchPointArray.ToNative(stack);
    }

    /**
    * <summary>
    * Set when the branch has been archived.
    * </summary>
    */
    public bool Archived
    {
        get => Convert.ToBoolean(archived);
    }
}

public sealed unsafe class LoreBranchInfoEventDataFFI : IDisposable
{
    private _LoreBranchInfoEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchInfoEventDataFFI(_LoreBranchInfoEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchInfoEventDataFFI From(_LoreBranchInfoEventData* input) =>
        new LoreBranchInfoEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchId Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public string Category
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Category;
        }
    }

    public LoreHash Latest
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Latest;
        }
    }

    public LoreHash LatestRemote
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LatestRemote;
        }
    }

    public LoreBranchId Parent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Parent;
        }
    }

    public LoreHash BranchPoint
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BranchPoint;
        }
    }

    public string Creator
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Creator;
        }
    }

    public ulong Created
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Created;
        }
    }

    public LoreBranchPoint[] Stack
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Stack;
        }
    }

    public bool Archived
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Archived;
        }
    }

    public LoreBranchInfoEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchInfoEventData
        {
            Id = Id.Data,

            Name = Name,

            Category = Category,

            Latest = Latest.Data,

            LatestRemote = LatestRemote.Data,

            Parent = Parent.Data,

            BranchPoint = BranchPoint.Data,

            Creator = Creator,

            Created = Created,

            Stack = Stack,

            Archived = Archived,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchInfoEventData : LoreEvent
{
    public byte[] Id { get; set; } = Array.Empty<byte>();

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public byte[] Latest { get; set; } = Array.Empty<byte>();

    public byte[] LatestRemote { get; set; } = Array.Empty<byte>();

    public byte[] Parent { get; set; } = Array.Empty<byte>();

    public byte[] BranchPoint { get; set; } = Array.Empty<byte>();

    public string Creator { get; set; } = string.Empty;

    public ulong Created { get; set; }

    public LoreBranchPoint[] Stack { get; set; } = Array.Empty<LoreBranchPoint>();

    public bool Archived { get; set; }

    public LoreBranchInfoEventData()
        : base(LoreEventTag.BRANCH_INFO) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchDiffBeginEventData
{
    private uint _unused;

    /**
    * <summary>
    * Unused placeholder field.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreBranchDiffBeginEventDataFFI : IDisposable
{
    private _LoreBranchDiffBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchDiffBeginEventDataFFI(_LoreBranchDiffBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchDiffBeginEventDataFFI From(_LoreBranchDiffBeginEventData* input) =>
        new LoreBranchDiffBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreBranchDiffBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchDiffBeginEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchDiffBeginEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreBranchDiffBeginEventData()
        : base(LoreEventTag.BRANCH_DIFF_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchDiffChangeBeginEventData
{
    private nuint changes_count;

    /**
    * <summary>
    * Number of changes that follow.
    * </summary>
    */
    public nuint ChangesCount
    {
        get => changes_count;
    }
}

public sealed unsafe class LoreBranchDiffChangeBeginEventDataFFI : IDisposable
{
    private _LoreBranchDiffChangeBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchDiffChangeBeginEventDataFFI(_LoreBranchDiffChangeBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchDiffChangeBeginEventDataFFI From(
        _LoreBranchDiffChangeBeginEventData* input
    ) => new LoreBranchDiffChangeBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint ChangesCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ChangesCount;
        }
    }

    public LoreBranchDiffChangeBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchDiffChangeBeginEventData { ChangesCount = ChangesCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchDiffChangeBeginEventData : LoreEvent
{
    public nuint ChangesCount { get; set; } = 0;

    public LoreBranchDiffChangeBeginEventData()
        : base(LoreEventTag.BRANCH_DIFF_CHANGE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchDiffChangeEventData
{
    private LoreBranchDiffNodeData change;

    /**
    * <summary>
    * The changed node.
    * </summary>
    */
    public LoreBranchDiffNodeData Change
    {
        get => change;
    }
}

public sealed unsafe class LoreBranchDiffChangeEventDataFFI : IDisposable
{
    private _LoreBranchDiffChangeEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchDiffChangeEventDataFFI(_LoreBranchDiffChangeEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchDiffChangeEventDataFFI From(_LoreBranchDiffChangeEventData* input) =>
        new LoreBranchDiffChangeEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchDiffNodeData Change
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Change;
        }
    }

    public LoreBranchDiffChangeEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchDiffChangeEventData { Change = Change };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchDiffChangeEventData : LoreEvent
{
    public LoreBranchDiffNodeData Change { get; set; } = new();

    public LoreBranchDiffChangeEventData()
        : base(LoreEventTag.BRANCH_DIFF_CHANGE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchDiffChangeEndEventData
{
    private uint _unused;

    /**
    * <summary>
    * Unused placeholder field.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreBranchDiffChangeEndEventDataFFI : IDisposable
{
    private _LoreBranchDiffChangeEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchDiffChangeEndEventDataFFI(_LoreBranchDiffChangeEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchDiffChangeEndEventDataFFI From(
        _LoreBranchDiffChangeEndEventData* input
    ) => new LoreBranchDiffChangeEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreBranchDiffChangeEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchDiffChangeEndEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchDiffChangeEndEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreBranchDiffChangeEndEventData()
        : base(LoreEventTag.BRANCH_DIFF_CHANGE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchDiffConflictBeginEventData
{
    private nuint conflicts_count;

    /**
    * <summary>
    * Number of conflicts that follow.
    * </summary>
    */
    public nuint ConflictsCount
    {
        get => conflicts_count;
    }
}

public sealed unsafe class LoreBranchDiffConflictBeginEventDataFFI : IDisposable
{
    private _LoreBranchDiffConflictBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchDiffConflictBeginEventDataFFI(_LoreBranchDiffConflictBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchDiffConflictBeginEventDataFFI From(
        _LoreBranchDiffConflictBeginEventData* input
    ) => new LoreBranchDiffConflictBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint ConflictsCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ConflictsCount;
        }
    }

    public LoreBranchDiffConflictBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchDiffConflictBeginEventData { ConflictsCount = ConflictsCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchDiffConflictBeginEventData : LoreEvent
{
    public nuint ConflictsCount { get; set; } = 0;

    public LoreBranchDiffConflictBeginEventData()
        : base(LoreEventTag.BRANCH_DIFF_CONFLICT_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchDiffConflictEventData
{
    private LoreBranchDiffNodeData source_change;

    private LoreBranchDiffNodeData target_change;

    /**
    * <summary>
    * The change on the source side of the conflict.
    * </summary>
    */
    public LoreBranchDiffNodeData SourceChange
    {
        get => source_change;
    }

    /**
    * <summary>
    * The change on the target side of the conflict.
    * </summary>
    */
    public LoreBranchDiffNodeData TargetChange
    {
        get => target_change;
    }
}

public sealed unsafe class LoreBranchDiffConflictEventDataFFI : IDisposable
{
    private _LoreBranchDiffConflictEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchDiffConflictEventDataFFI(_LoreBranchDiffConflictEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchDiffConflictEventDataFFI From(
        _LoreBranchDiffConflictEventData* input
    ) => new LoreBranchDiffConflictEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchDiffNodeData SourceChange
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourceChange;
        }
    }

    public LoreBranchDiffNodeData TargetChange
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetChange;
        }
    }

    public LoreBranchDiffConflictEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchDiffConflictEventData
        {
            SourceChange = SourceChange,

            TargetChange = TargetChange,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchDiffConflictEventData : LoreEvent
{
    public LoreBranchDiffNodeData SourceChange { get; set; } = new();

    public LoreBranchDiffNodeData TargetChange { get; set; } = new();

    public LoreBranchDiffConflictEventData()
        : base(LoreEventTag.BRANCH_DIFF_CONFLICT) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchDiffConflictEndEventData
{
    private uint _unused;

    /**
    * <summary>
    * Unused placeholder field.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreBranchDiffConflictEndEventDataFFI : IDisposable
{
    private _LoreBranchDiffConflictEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchDiffConflictEndEventDataFFI(_LoreBranchDiffConflictEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchDiffConflictEndEventDataFFI From(
        _LoreBranchDiffConflictEndEventData* input
    ) => new LoreBranchDiffConflictEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreBranchDiffConflictEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchDiffConflictEndEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchDiffConflictEndEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreBranchDiffConflictEndEventData()
        : base(LoreEventTag.BRANCH_DIFF_CONFLICT_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchDiffEndEventData
{
    private uint _unused;

    /**
    * <summary>
    * Unused placeholder field.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreBranchDiffEndEventDataFFI : IDisposable
{
    private _LoreBranchDiffEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchDiffEndEventDataFFI(_LoreBranchDiffEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchDiffEndEventDataFFI From(_LoreBranchDiffEndEventData* input) =>
        new LoreBranchDiffEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreBranchDiffEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchDiffEndEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchDiffEndEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreBranchDiffEndEventData()
        : base(LoreEventTag.BRANCH_DIFF_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchLatestListEntryEventData
{
    private LoreBranchId branch;

    private LoreHash revision;

    /**
    * <summary>
    * Branch identifier.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Revision recorded in the history entry.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreBranchLatestListEntryEventDataFFI : IDisposable
{
    private _LoreBranchLatestListEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchLatestListEntryEventDataFFI(_LoreBranchLatestListEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchLatestListEntryEventDataFFI From(
        _LoreBranchLatestListEntryEventData* input
    ) => new LoreBranchLatestListEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreBranchLatestListEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchLatestListEntryEventData
        {
            Branch = Branch.Data,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchLatestListEntryEventData : LoreEvent
{
    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreBranchLatestListEntryEventData()
        : base(LoreEventTag.BRANCH_LATEST_LIST_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeConflictFileEventData
{
    private LoreString path;

    /**
    * <summary>
    * The path of the conflicted file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreBranchMergeConflictFileEventDataFFI : IDisposable
{
    private _LoreBranchMergeConflictFileEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeConflictFileEventDataFFI(_LoreBranchMergeConflictFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeConflictFileEventDataFFI From(
        _LoreBranchMergeConflictFileEventData* input
    ) => new LoreBranchMergeConflictFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreBranchMergeConflictFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeConflictFileEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeConflictFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreBranchMergeConflictFileEventData()
        : base(LoreEventTag.BRANCH_MERGE_CONFLICT_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeLinkSkippedEventData
{
    private LoreString link_path;

    private LoreRepositoryId repository;

    private byte reason;

    /**
    * <summary>
    * The mount path of the skipped link.
    * </summary>
    */
    public string LinkPath
    {
        get => LoreString.ToNative(link_path);
    }

    /**
    * <summary>
    * The repository of the skipped link.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * The reason the link was skipped.
    * </summary>
    */
    public bool Reason
    {
        get => Convert.ToBoolean(reason);
    }
}

public sealed unsafe class LoreBranchMergeLinkSkippedEventDataFFI : IDisposable
{
    private _LoreBranchMergeLinkSkippedEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeLinkSkippedEventDataFFI(_LoreBranchMergeLinkSkippedEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeLinkSkippedEventDataFFI From(
        _LoreBranchMergeLinkSkippedEventData* input
    ) => new LoreBranchMergeLinkSkippedEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string LinkPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LinkPath;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public bool Reason
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Reason;
        }
    }

    public LoreBranchMergeLinkSkippedEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeLinkSkippedEventData
        {
            LinkPath = LinkPath,

            Repository = Repository.Data,

            Reason = Reason,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeLinkSkippedEventData : LoreEvent
{
    public string LinkPath { get; set; } = string.Empty;

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public bool Reason { get; set; }

    public LoreBranchMergeLinkSkippedEventData()
        : base(LoreEventTag.BRANCH_MERGE_LINK_SKIPPED) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeUnresolveFileEventData
{
    private LoreString path;

    /**
    * <summary>
    * The path of the file marked unresolved.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreBranchMergeUnresolveFileEventDataFFI : IDisposable
{
    private _LoreBranchMergeUnresolveFileEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeUnresolveFileEventDataFFI(_LoreBranchMergeUnresolveFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeUnresolveFileEventDataFFI From(
        _LoreBranchMergeUnresolveFileEventData* input
    ) => new LoreBranchMergeUnresolveFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreBranchMergeUnresolveFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeUnresolveFileEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeUnresolveFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreBranchMergeUnresolveFileEventData()
        : base(LoreEventTag.BRANCH_MERGE_UNRESOLVE_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeUnresolveRevisionEventData
{
    private LoreRepositoryId repository;

    private LoreHash revision;

    /**
    * <summary>
    * The repository of the revision marked unresolved.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * The revision marked unresolved.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreBranchMergeUnresolveRevisionEventDataFFI : IDisposable
{
    private _LoreBranchMergeUnresolveRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeUnresolveRevisionEventDataFFI(
        _LoreBranchMergeUnresolveRevisionEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeUnresolveRevisionEventDataFFI From(
        _LoreBranchMergeUnresolveRevisionEventData* input
    ) => new LoreBranchMergeUnresolveRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreBranchMergeUnresolveRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeUnresolveRevisionEventData
        {
            Repository = Repository.Data,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeUnresolveRevisionEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreBranchMergeUnresolveRevisionEventData()
        : base(LoreEventTag.BRANCH_MERGE_UNRESOLVE_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeIntoFileBeginEventData
{
    private nuint count;

    /**
    * <summary>
    * The number of files to merge.
    * </summary>
    */
    public nuint Count
    {
        get => count;
    }
}

public sealed unsafe class LoreBranchMergeIntoFileBeginEventDataFFI : IDisposable
{
    private _LoreBranchMergeIntoFileBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeIntoFileBeginEventDataFFI(_LoreBranchMergeIntoFileBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeIntoFileBeginEventDataFFI From(
        _LoreBranchMergeIntoFileBeginEventData* input
    ) => new LoreBranchMergeIntoFileBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreBranchMergeIntoFileBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeIntoFileBeginEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeIntoFileBeginEventData : LoreEvent
{
    public nuint Count { get; set; } = 0;

    public LoreBranchMergeIntoFileBeginEventData()
        : base(LoreEventTag.BRANCH_MERGE_INTO_FILE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeIntoFileEventData
{
    private LoreString path;

    private LoreFileAction action;

    private ulong size;

    private byte is_file;

    private byte is_directory;

    private byte is_link;

    /**
    * <summary>
    * The path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * The action applied to the file.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }

    /**
    * <summary>
    * The size of the file in bytes.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * Set when the entry is a regular file.
    * </summary>
    */
    public bool IsFile
    {
        get => Convert.ToBoolean(is_file);
    }

    /**
    * <summary>
    * Set when the entry is a directory.
    * </summary>
    */
    public bool IsDirectory
    {
        get => Convert.ToBoolean(is_directory);
    }

    /**
    * <summary>
    * Set when the entry is a link.
    * </summary>
    */
    public bool IsLink
    {
        get => Convert.ToBoolean(is_link);
    }
}

public sealed unsafe class LoreBranchMergeIntoFileEventDataFFI : IDisposable
{
    private _LoreBranchMergeIntoFileEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeIntoFileEventDataFFI(_LoreBranchMergeIntoFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeIntoFileEventDataFFI From(
        _LoreBranchMergeIntoFileEventData* input
    ) => new LoreBranchMergeIntoFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public bool IsFile
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsFile;
        }
    }

    public bool IsDirectory
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsDirectory;
        }
    }

    public bool IsLink
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsLink;
        }
    }

    public LoreBranchMergeIntoFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeIntoFileEventData
        {
            Path = Path,

            Action = Action,

            Size = Size,

            IsFile = IsFile,

            IsDirectory = IsDirectory,

            IsLink = IsLink,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeIntoFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public ulong Size { get; set; }

    public bool IsFile { get; set; }

    public bool IsDirectory { get; set; }

    public bool IsLink { get; set; }

    public LoreBranchMergeIntoFileEventData()
        : base(LoreEventTag.BRANCH_MERGE_INTO_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeIntoFileEndEventData
{
    private nuint count;

    /**
    * <summary>
    * The number of files merged.
    * </summary>
    */
    public nuint Count
    {
        get => count;
    }
}

public sealed unsafe class LoreBranchMergeIntoFileEndEventDataFFI : IDisposable
{
    private _LoreBranchMergeIntoFileEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeIntoFileEndEventDataFFI(_LoreBranchMergeIntoFileEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeIntoFileEndEventDataFFI From(
        _LoreBranchMergeIntoFileEndEventData* input
    ) => new LoreBranchMergeIntoFileEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreBranchMergeIntoFileEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeIntoFileEndEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeIntoFileEndEventData : LoreEvent
{
    public nuint Count { get; set; } = 0;

    public LoreBranchMergeIntoFileEndEventData()
        : base(LoreEventTag.BRANCH_MERGE_INTO_FILE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeIntoFragmentBeginEventData
{
    private ulong fragments;

    /**
    * <summary>
    * The number of fragments to transfer.
    * </summary>
    */
    public ulong Fragments
    {
        get => fragments;
    }
}

public sealed unsafe class LoreBranchMergeIntoFragmentBeginEventDataFFI : IDisposable
{
    private _LoreBranchMergeIntoFragmentBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeIntoFragmentBeginEventDataFFI(
        _LoreBranchMergeIntoFragmentBeginEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeIntoFragmentBeginEventDataFFI From(
        _LoreBranchMergeIntoFragmentBeginEventData* input
    ) => new LoreBranchMergeIntoFragmentBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Fragments
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Fragments;
        }
    }

    public LoreBranchMergeIntoFragmentBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeIntoFragmentBeginEventData { Fragments = Fragments };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeIntoFragmentBeginEventData : LoreEvent
{
    public ulong Fragments { get; set; }

    public LoreBranchMergeIntoFragmentBeginEventData()
        : base(LoreEventTag.BRANCH_MERGE_INTO_FRAGMENT_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeIntoFragmentProgressEventData
{
    private ulong complete;

    private ulong count;

    /**
    * <summary>
    * The number of fragments transferred so far.
    * </summary>
    */
    public ulong Complete
    {
        get => complete;
    }

    /**
    * <summary>
    * The total number of fragments to transfer.
    * </summary>
    */
    public ulong Count
    {
        get => count;
    }
}

public sealed unsafe class LoreBranchMergeIntoFragmentProgressEventDataFFI : IDisposable
{
    private _LoreBranchMergeIntoFragmentProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeIntoFragmentProgressEventDataFFI(
        _LoreBranchMergeIntoFragmentProgressEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeIntoFragmentProgressEventDataFFI From(
        _LoreBranchMergeIntoFragmentProgressEventData* input
    ) => new LoreBranchMergeIntoFragmentProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Complete
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Complete;
        }
    }

    public ulong Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreBranchMergeIntoFragmentProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeIntoFragmentProgressEventData
        {
            Complete = Complete,

            Count = Count,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeIntoFragmentProgressEventData : LoreEvent
{
    public ulong Complete { get; set; }

    public ulong Count { get; set; }

    public LoreBranchMergeIntoFragmentProgressEventData()
        : base(LoreEventTag.BRANCH_MERGE_INTO_FRAGMENT_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeIntoFragmentEndEventData
{
    private ulong fragments;

    /**
    * <summary>
    * The number of fragments transferred.
    * </summary>
    */
    public ulong Fragments
    {
        get => fragments;
    }
}

public sealed unsafe class LoreBranchMergeIntoFragmentEndEventDataFFI : IDisposable
{
    private _LoreBranchMergeIntoFragmentEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeIntoFragmentEndEventDataFFI(
        _LoreBranchMergeIntoFragmentEndEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeIntoFragmentEndEventDataFFI From(
        _LoreBranchMergeIntoFragmentEndEventData* input
    ) => new LoreBranchMergeIntoFragmentEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Fragments
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Fragments;
        }
    }

    public LoreBranchMergeIntoFragmentEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeIntoFragmentEndEventData { Fragments = Fragments };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeIntoFragmentEndEventData : LoreEvent
{
    public ulong Fragments { get; set; }

    public LoreBranchMergeIntoFragmentEndEventData()
        : base(LoreEventTag.BRANCH_MERGE_INTO_FRAGMENT_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeIntoRevisionEventData
{
    private LoreHash revision;

    private ulong revision_number;

    /**
    * <summary>
    * The revision merged.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * The sequential number of the revision.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }
}

public sealed unsafe class LoreBranchMergeIntoRevisionEventDataFFI : IDisposable
{
    private _LoreBranchMergeIntoRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeIntoRevisionEventDataFFI(_LoreBranchMergeIntoRevisionEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeIntoRevisionEventDataFFI From(
        _LoreBranchMergeIntoRevisionEventData* input
    ) => new LoreBranchMergeIntoRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public LoreBranchMergeIntoRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeIntoRevisionEventData
        {
            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeIntoRevisionEventData : LoreEvent
{
    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public LoreBranchMergeIntoRevisionEventData()
        : base(LoreEventTag.BRANCH_MERGE_INTO_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeIntoSyncBeginEventData
{
    private nuint count;

    /**
    * <summary>
    * The number of revisions to synchronize.
    * </summary>
    */
    public nuint Count
    {
        get => count;
    }
}

public sealed unsafe class LoreBranchMergeIntoSyncBeginEventDataFFI : IDisposable
{
    private _LoreBranchMergeIntoSyncBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeIntoSyncBeginEventDataFFI(_LoreBranchMergeIntoSyncBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeIntoSyncBeginEventDataFFI From(
        _LoreBranchMergeIntoSyncBeginEventData* input
    ) => new LoreBranchMergeIntoSyncBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreBranchMergeIntoSyncBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeIntoSyncBeginEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeIntoSyncBeginEventData : LoreEvent
{
    public nuint Count { get; set; } = 0;

    public LoreBranchMergeIntoSyncBeginEventData()
        : base(LoreEventTag.BRANCH_MERGE_INTO_SYNC_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeIntoSyncEndEventData
{
    private nuint count;

    /**
    * <summary>
    * The number of revisions synchronized.
    * </summary>
    */
    public nuint Count
    {
        get => count;
    }
}

public sealed unsafe class LoreBranchMergeIntoSyncEndEventDataFFI : IDisposable
{
    private _LoreBranchMergeIntoSyncEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeIntoSyncEndEventDataFFI(_LoreBranchMergeIntoSyncEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeIntoSyncEndEventDataFFI From(
        _LoreBranchMergeIntoSyncEndEventData* input
    ) => new LoreBranchMergeIntoSyncEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreBranchMergeIntoSyncEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeIntoSyncEndEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeIntoSyncEndEventData : LoreEvent
{
    public nuint Count { get; set; } = 0;

    public LoreBranchMergeIntoSyncEndEventData()
        : base(LoreEventTag.BRANCH_MERGE_INTO_SYNC_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeResolveFileEventData
{
    private LoreString path;

    /**
    * <summary>
    * The path of the file marked resolved.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreBranchMergeResolveFileEventDataFFI : IDisposable
{
    private _LoreBranchMergeResolveFileEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeResolveFileEventDataFFI(_LoreBranchMergeResolveFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeResolveFileEventDataFFI From(
        _LoreBranchMergeResolveFileEventData* input
    ) => new LoreBranchMergeResolveFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreBranchMergeResolveFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeResolveFileEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeResolveFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreBranchMergeResolveFileEventData()
        : base(LoreEventTag.BRANCH_MERGE_RESOLVE_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeResolveRevisionEventData
{
    private LoreRepositoryId repository;

    private LoreHash revision;

    /**
    * <summary>
    * The repository of the revision marked resolved.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * The revision marked resolved.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreBranchMergeResolveRevisionEventDataFFI : IDisposable
{
    private _LoreBranchMergeResolveRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeResolveRevisionEventDataFFI(
        _LoreBranchMergeResolveRevisionEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeResolveRevisionEventDataFFI From(
        _LoreBranchMergeResolveRevisionEventData* input
    ) => new LoreBranchMergeResolveRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreBranchMergeResolveRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeResolveRevisionEventData
        {
            Repository = Repository.Data,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeResolveRevisionEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreBranchMergeResolveRevisionEventData()
        : base(LoreEventTag.BRANCH_MERGE_RESOLVE_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeStartBeginEventData
{
    private LoreBranchId branch;

    private LoreHash revision;

    private ulong revision_number;

    /**
    * <summary>
    * The source branch being merged.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * The source revision being merged.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * The sequential number of the source revision.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }
}

public sealed unsafe class LoreBranchMergeStartBeginEventDataFFI : IDisposable
{
    private _LoreBranchMergeStartBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeStartBeginEventDataFFI(_LoreBranchMergeStartBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeStartBeginEventDataFFI From(
        _LoreBranchMergeStartBeginEventData* input
    ) => new LoreBranchMergeStartBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public LoreBranchMergeStartBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeStartBeginEventData
        {
            Branch = Branch.Data,

            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeStartBeginEventData : LoreEvent
{
    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public LoreBranchMergeStartBeginEventData()
        : base(LoreEventTag.BRANCH_MERGE_START_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionSyncProgressEventData
{
    private nuint file_update;

    private nuint file_update_total;

    private nuint file_delete;

    private nuint file_delete_total;

    private nuint file_automerge;

    private nuint file_conflict;

    private ulong bytes_update;

    private ulong bytes_update_total;

    private byte discovery_complete;

    /**
    * <summary>
    * Number of files updated so far.
    * </summary>
    */
    public nuint FileUpdate
    {
        get => file_update;
    }

    /**
    * <summary>
    * Total number of files to update.
    * </summary>
    */
    public nuint FileUpdateTotal
    {
        get => file_update_total;
    }

    /**
    * <summary>
    * Number of files deleted so far.
    * </summary>
    */
    public nuint FileDelete
    {
        get => file_delete;
    }

    /**
    * <summary>
    * Total number of files to delete.
    * </summary>
    */
    public nuint FileDeleteTotal
    {
        get => file_delete_total;
    }

    /**
    * <summary>
    * Number of files merged automatically so far.
    * </summary>
    */
    public nuint FileAutomerge
    {
        get => file_automerge;
    }

    /**
    * <summary>
    * Number of files with conflicts so far.
    * </summary>
    */
    public nuint FileConflict
    {
        get => file_conflict;
    }

    /**
    * <summary>
    * Number of bytes updated so far.
    * </summary>
    */
    public ulong BytesUpdate
    {
        get => bytes_update;
    }

    /**
    * <summary>
    * Total number of bytes to update.
    * </summary>
    */
    public ulong BytesUpdateTotal
    {
        get => bytes_update_total;
    }

    /**
    * <summary>
    * Flag indicating discovery of the work to do has finished.
    * </summary>
    */
    public bool DiscoveryComplete
    {
        get => Convert.ToBoolean(discovery_complete);
    }
}

public sealed unsafe class LoreRevisionSyncProgressEventDataFFI : IDisposable
{
    private _LoreRevisionSyncProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionSyncProgressEventDataFFI(_LoreRevisionSyncProgressEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionSyncProgressEventDataFFI From(
        _LoreRevisionSyncProgressEventData* input
    ) => new LoreRevisionSyncProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint FileUpdate
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FileUpdate;
        }
    }

    public nuint FileUpdateTotal
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FileUpdateTotal;
        }
    }

    public nuint FileDelete
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FileDelete;
        }
    }

    public nuint FileDeleteTotal
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FileDeleteTotal;
        }
    }

    public nuint FileAutomerge
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FileAutomerge;
        }
    }

    public nuint FileConflict
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FileConflict;
        }
    }

    public ulong BytesUpdate
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BytesUpdate;
        }
    }

    public ulong BytesUpdateTotal
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BytesUpdateTotal;
        }
    }

    public bool DiscoveryComplete
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->DiscoveryComplete;
        }
    }

    public LoreRevisionSyncProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionSyncProgressEventData
        {
            FileUpdate = FileUpdate,

            FileUpdateTotal = FileUpdateTotal,

            FileDelete = FileDelete,

            FileDeleteTotal = FileDeleteTotal,

            FileAutomerge = FileAutomerge,

            FileConflict = FileConflict,

            BytesUpdate = BytesUpdate,

            BytesUpdateTotal = BytesUpdateTotal,

            DiscoveryComplete = DiscoveryComplete,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionSyncProgressEventData : LoreEvent
{
    public nuint FileUpdate { get; set; } = 0;

    public nuint FileUpdateTotal { get; set; } = 0;

    public nuint FileDelete { get; set; } = 0;

    public nuint FileDeleteTotal { get; set; } = 0;

    public nuint FileAutomerge { get; set; } = 0;

    public nuint FileConflict { get; set; } = 0;

    public ulong BytesUpdate { get; set; }

    public ulong BytesUpdateTotal { get; set; }

    public bool DiscoveryComplete { get; set; }

    public LoreRevisionSyncProgressEventData()
        : base(LoreEventTag.REVISION_SYNC_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchMergeStartEndEventData
{
    private _LoreRevisionSyncProgressEventData stats;

    private LoreHash signature;

    private byte has_conflicts;

    /**
    * <summary>
    * Progress totals collected while applying the merge.
    * </summary>
    */
    public ref _LoreRevisionSyncProgressEventData Stats
    {
        get => ref stats;
    }

    /**
    * <summary>
    * The revision produced by the merge.
    * </summary>
    */
    public LoreHash Signature
    {
        get => signature;
    }

    /**
    * <summary>
    * Set when the merge produced file conflicts.
    * </summary>
    */
    public bool HasConflicts
    {
        get => Convert.ToBoolean(has_conflicts);
    }
}

public sealed unsafe class LoreBranchMergeStartEndEventDataFFI : IDisposable
{
    private _LoreBranchMergeStartEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchMergeStartEndEventDataFFI(_LoreBranchMergeStartEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchMergeStartEndEventDataFFI From(
        _LoreBranchMergeStartEndEventData* input
    ) => new LoreBranchMergeStartEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRevisionSyncProgressEventDataFFI Stats
    {
        get
        {
            VerifyPropertyAccess();
            fixed (_LoreRevisionSyncProgressEventData* ptr = &loreEvent->Stats)
            {
                return LoreRevisionSyncProgressEventDataFFI.From(ptr);
            }
        }
    }

    public LoreHash Signature
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Signature;
        }
    }

    public bool HasConflicts
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->HasConflicts;
        }
    }

    public LoreBranchMergeStartEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchMergeStartEndEventData
        {
            Stats = Stats.Clone(),

            Signature = Signature.Data,

            HasConflicts = HasConflicts,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchMergeStartEndEventData : LoreEvent
{
    public LoreRevisionSyncProgressEventData Stats { get; set; } = new();

    public byte[] Signature { get; set; } = Array.Empty<byte>();

    public bool HasConflicts { get; set; }

    public LoreBranchMergeStartEndEventData()
        : base(LoreEventTag.BRANCH_MERGE_START_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCherryPickStartBeginEventData
{
    private LoreBranchId branch;

    private LoreHash revision;

    private ulong revision_number;

    /**
    * <summary>
    * Branch identifier.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Identifier of the revision being cherry-picked.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Number of the revision being cherry-picked.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }
}

public sealed unsafe class LoreCherryPickStartBeginEventDataFFI : IDisposable
{
    private _LoreCherryPickStartBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreCherryPickStartBeginEventDataFFI(_LoreCherryPickStartBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCherryPickStartBeginEventDataFFI From(
        _LoreCherryPickStartBeginEventData* input
    ) => new LoreCherryPickStartBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public LoreCherryPickStartBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCherryPickStartBeginEventData
        {
            Branch = Branch.Data,

            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCherryPickStartBeginEventData : LoreEvent
{
    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public LoreCherryPickStartBeginEventData()
        : base(LoreEventTag.CHERRY_PICK_START_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCherryPickStartEndEventData
{
    private _LoreRevisionSyncProgressEventData stats;

    private LoreHash signature;

    private byte has_conflicts;

    /**
    * <summary>
    * Progress statistics for the applied changes.
    * </summary>
    */
    public ref _LoreRevisionSyncProgressEventData Stats
    {
        get => ref stats;
    }

    /**
    * <summary>
    * Resulting revision hash signature.
    * </summary>
    */
    public LoreHash Signature
    {
        get => signature;
    }

    /**
    * <summary>
    * Flag indicating the cherry-pick produced conflicts.
    * </summary>
    */
    public bool HasConflicts
    {
        get => Convert.ToBoolean(has_conflicts);
    }
}

public sealed unsafe class LoreCherryPickStartEndEventDataFFI : IDisposable
{
    private _LoreCherryPickStartEndEventData* loreEvent;
    private bool disposed = false;

    private LoreCherryPickStartEndEventDataFFI(_LoreCherryPickStartEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCherryPickStartEndEventDataFFI From(
        _LoreCherryPickStartEndEventData* input
    ) => new LoreCherryPickStartEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRevisionSyncProgressEventDataFFI Stats
    {
        get
        {
            VerifyPropertyAccess();
            fixed (_LoreRevisionSyncProgressEventData* ptr = &loreEvent->Stats)
            {
                return LoreRevisionSyncProgressEventDataFFI.From(ptr);
            }
        }
    }

    public LoreHash Signature
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Signature;
        }
    }

    public bool HasConflicts
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->HasConflicts;
        }
    }

    public LoreCherryPickStartEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCherryPickStartEndEventData
        {
            Stats = Stats.Clone(),

            Signature = Signature.Data,

            HasConflicts = HasConflicts,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCherryPickStartEndEventData : LoreEvent
{
    public LoreRevisionSyncProgressEventData Stats { get; set; } = new();

    public byte[] Signature { get; set; } = Array.Empty<byte>();

    public bool HasConflicts { get; set; }

    public LoreCherryPickStartEndEventData()
        : base(LoreEventTag.CHERRY_PICK_START_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCherryPickAbortBeginEventData
{
    private LoreHash state_staged_revision;

    private LoreHash state_current_revision;

    /**
    * <summary>
    * Identifier of the staged revision being discarded.
    * </summary>
    */
    public LoreHash StateStagedRevision
    {
        get => state_staged_revision;
    }

    /**
    * <summary>
    * Identifier of the current revision being restored.
    * </summary>
    */
    public LoreHash StateCurrentRevision
    {
        get => state_current_revision;
    }
}

public sealed unsafe class LoreCherryPickAbortBeginEventDataFFI : IDisposable
{
    private _LoreCherryPickAbortBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreCherryPickAbortBeginEventDataFFI(_LoreCherryPickAbortBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCherryPickAbortBeginEventDataFFI From(
        _LoreCherryPickAbortBeginEventData* input
    ) => new LoreCherryPickAbortBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash StateStagedRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->StateStagedRevision;
        }
    }

    public LoreHash StateCurrentRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->StateCurrentRevision;
        }
    }

    public LoreCherryPickAbortBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCherryPickAbortBeginEventData
        {
            StateStagedRevision = StateStagedRevision.Data,

            StateCurrentRevision = StateCurrentRevision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCherryPickAbortBeginEventData : LoreEvent
{
    public byte[] StateStagedRevision { get; set; } = Array.Empty<byte>();

    public byte[] StateCurrentRevision { get; set; } = Array.Empty<byte>();

    public LoreCherryPickAbortBeginEventData()
        : base(LoreEventTag.CHERRY_PICK_ABORT_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCherryPickAbortEndEventData
{
    private uint _unused;

    /**
    * <summary>
    * Unused placeholder field.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreCherryPickAbortEndEventDataFFI : IDisposable
{
    private _LoreCherryPickAbortEndEventData* loreEvent;
    private bool disposed = false;

    private LoreCherryPickAbortEndEventDataFFI(_LoreCherryPickAbortEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCherryPickAbortEndEventDataFFI From(
        _LoreCherryPickAbortEndEventData* input
    ) => new LoreCherryPickAbortEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreCherryPickAbortEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCherryPickAbortEndEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCherryPickAbortEndEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreCherryPickAbortEndEventData()
        : base(LoreEventTag.CHERRY_PICK_ABORT_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCherryPickConflictFileEventData
{
    private LoreString path;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreCherryPickConflictFileEventDataFFI : IDisposable
{
    private _LoreCherryPickConflictFileEventData* loreEvent;
    private bool disposed = false;

    private LoreCherryPickConflictFileEventDataFFI(_LoreCherryPickConflictFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCherryPickConflictFileEventDataFFI From(
        _LoreCherryPickConflictFileEventData* input
    ) => new LoreCherryPickConflictFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreCherryPickConflictFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCherryPickConflictFileEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCherryPickConflictFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreCherryPickConflictFileEventData()
        : base(LoreEventTag.CHERRY_PICK_CONFLICT_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCherryPickUnresolveFileEventData
{
    private LoreString path;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreCherryPickUnresolveFileEventDataFFI : IDisposable
{
    private _LoreCherryPickUnresolveFileEventData* loreEvent;
    private bool disposed = false;

    private LoreCherryPickUnresolveFileEventDataFFI(_LoreCherryPickUnresolveFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCherryPickUnresolveFileEventDataFFI From(
        _LoreCherryPickUnresolveFileEventData* input
    ) => new LoreCherryPickUnresolveFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreCherryPickUnresolveFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCherryPickUnresolveFileEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCherryPickUnresolveFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreCherryPickUnresolveFileEventData()
        : base(LoreEventTag.CHERRY_PICK_UNRESOLVE_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCherryPickUnresolveRevisionEventData
{
    private LoreRepositoryId repository;

    private LoreHash revision;

    /**
    * <summary>
    * Repository identifier.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Identifier of the revision.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreCherryPickUnresolveRevisionEventDataFFI : IDisposable
{
    private _LoreCherryPickUnresolveRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreCherryPickUnresolveRevisionEventDataFFI(
        _LoreCherryPickUnresolveRevisionEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreCherryPickUnresolveRevisionEventDataFFI From(
        _LoreCherryPickUnresolveRevisionEventData* input
    ) => new LoreCherryPickUnresolveRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreCherryPickUnresolveRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCherryPickUnresolveRevisionEventData
        {
            Repository = Repository.Data,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCherryPickUnresolveRevisionEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreCherryPickUnresolveRevisionEventData()
        : base(LoreEventTag.CHERRY_PICK_UNRESOLVE_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCherryPickResolveFileEventData
{
    private LoreString path;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreCherryPickResolveFileEventDataFFI : IDisposable
{
    private _LoreCherryPickResolveFileEventData* loreEvent;
    private bool disposed = false;

    private LoreCherryPickResolveFileEventDataFFI(_LoreCherryPickResolveFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCherryPickResolveFileEventDataFFI From(
        _LoreCherryPickResolveFileEventData* input
    ) => new LoreCherryPickResolveFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreCherryPickResolveFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCherryPickResolveFileEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCherryPickResolveFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreCherryPickResolveFileEventData()
        : base(LoreEventTag.CHERRY_PICK_RESOLVE_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCherryPickResolveRevisionEventData
{
    private LoreRepositoryId repository;

    private LoreHash revision;

    /**
    * <summary>
    * Repository identifier.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Identifier of the revision.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreCherryPickResolveRevisionEventDataFFI : IDisposable
{
    private _LoreCherryPickResolveRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreCherryPickResolveRevisionEventDataFFI(
        _LoreCherryPickResolveRevisionEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreCherryPickResolveRevisionEventDataFFI From(
        _LoreCherryPickResolveRevisionEventData* input
    ) => new LoreCherryPickResolveRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreCherryPickResolveRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCherryPickResolveRevisionEventData
        {
            Repository = Repository.Data,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCherryPickResolveRevisionEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreCherryPickResolveRevisionEventData()
        : base(LoreEventTag.CHERRY_PICK_RESOLVE_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevertStartBeginEventData
{
    private LoreBranchId branch;

    private LoreHash revision;

    private ulong revision_number;

    /**
    * <summary>
    * Branch identifier.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Identifier of the revision being reverted.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Number of the revision being reverted.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }
}

public sealed unsafe class LoreRevertStartBeginEventDataFFI : IDisposable
{
    private _LoreRevertStartBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreRevertStartBeginEventDataFFI(_LoreRevertStartBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevertStartBeginEventDataFFI From(_LoreRevertStartBeginEventData* input) =>
        new LoreRevertStartBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public LoreRevertStartBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevertStartBeginEventData
        {
            Branch = Branch.Data,

            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevertStartBeginEventData : LoreEvent
{
    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public LoreRevertStartBeginEventData()
        : base(LoreEventTag.REVERT_START_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevertStartEndEventData
{
    private _LoreRevisionSyncProgressEventData stats;

    private LoreHash signature;

    private byte has_conflicts;

    /**
    * <summary>
    * Progress statistics for the applied changes.
    * </summary>
    */
    public ref _LoreRevisionSyncProgressEventData Stats
    {
        get => ref stats;
    }

    /**
    * <summary>
    * Resulting revision hash signature.
    * </summary>
    */
    public LoreHash Signature
    {
        get => signature;
    }

    /**
    * <summary>
    * Flag indicating the revert produced conflicts.
    * </summary>
    */
    public bool HasConflicts
    {
        get => Convert.ToBoolean(has_conflicts);
    }
}

public sealed unsafe class LoreRevertStartEndEventDataFFI : IDisposable
{
    private _LoreRevertStartEndEventData* loreEvent;
    private bool disposed = false;

    private LoreRevertStartEndEventDataFFI(_LoreRevertStartEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevertStartEndEventDataFFI From(_LoreRevertStartEndEventData* input) =>
        new LoreRevertStartEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRevisionSyncProgressEventDataFFI Stats
    {
        get
        {
            VerifyPropertyAccess();
            fixed (_LoreRevisionSyncProgressEventData* ptr = &loreEvent->Stats)
            {
                return LoreRevisionSyncProgressEventDataFFI.From(ptr);
            }
        }
    }

    public LoreHash Signature
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Signature;
        }
    }

    public bool HasConflicts
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->HasConflicts;
        }
    }

    public LoreRevertStartEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevertStartEndEventData
        {
            Stats = Stats.Clone(),

            Signature = Signature.Data,

            HasConflicts = HasConflicts,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevertStartEndEventData : LoreEvent
{
    public LoreRevisionSyncProgressEventData Stats { get; set; } = new();

    public byte[] Signature { get; set; } = Array.Empty<byte>();

    public bool HasConflicts { get; set; }

    public LoreRevertStartEndEventData()
        : base(LoreEventTag.REVERT_START_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevertAbortBeginEventData
{
    private LoreHash state_staged_revision;

    private LoreHash state_current_revision;

    /**
    * <summary>
    * Identifier of the staged revision being discarded.
    * </summary>
    */
    public LoreHash StateStagedRevision
    {
        get => state_staged_revision;
    }

    /**
    * <summary>
    * Identifier of the current revision being restored.
    * </summary>
    */
    public LoreHash StateCurrentRevision
    {
        get => state_current_revision;
    }
}

public sealed unsafe class LoreRevertAbortBeginEventDataFFI : IDisposable
{
    private _LoreRevertAbortBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreRevertAbortBeginEventDataFFI(_LoreRevertAbortBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevertAbortBeginEventDataFFI From(_LoreRevertAbortBeginEventData* input) =>
        new LoreRevertAbortBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash StateStagedRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->StateStagedRevision;
        }
    }

    public LoreHash StateCurrentRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->StateCurrentRevision;
        }
    }

    public LoreRevertAbortBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevertAbortBeginEventData
        {
            StateStagedRevision = StateStagedRevision.Data,

            StateCurrentRevision = StateCurrentRevision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevertAbortBeginEventData : LoreEvent
{
    public byte[] StateStagedRevision { get; set; } = Array.Empty<byte>();

    public byte[] StateCurrentRevision { get; set; } = Array.Empty<byte>();

    public LoreRevertAbortBeginEventData()
        : base(LoreEventTag.REVERT_ABORT_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevertAbortEndEventData
{
    private uint _unused;

    /**
    * <summary>
    * Unused placeholder field.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreRevertAbortEndEventDataFFI : IDisposable
{
    private _LoreRevertAbortEndEventData* loreEvent;
    private bool disposed = false;

    private LoreRevertAbortEndEventDataFFI(_LoreRevertAbortEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevertAbortEndEventDataFFI From(_LoreRevertAbortEndEventData* input) =>
        new LoreRevertAbortEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreRevertAbortEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevertAbortEndEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevertAbortEndEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreRevertAbortEndEventData()
        : base(LoreEventTag.REVERT_ABORT_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevertResolveFileEventData
{
    private LoreString path;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreRevertResolveFileEventDataFFI : IDisposable
{
    private _LoreRevertResolveFileEventData* loreEvent;
    private bool disposed = false;

    private LoreRevertResolveFileEventDataFFI(_LoreRevertResolveFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevertResolveFileEventDataFFI From(
        _LoreRevertResolveFileEventData* input
    ) => new LoreRevertResolveFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreRevertResolveFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevertResolveFileEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevertResolveFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreRevertResolveFileEventData()
        : base(LoreEventTag.REVERT_RESOLVE_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevertResolveRevisionEventData
{
    private LoreRepositoryId repository;

    private LoreHash revision;

    /**
    * <summary>
    * Repository identifier.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Identifier of the revision.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreRevertResolveRevisionEventDataFFI : IDisposable
{
    private _LoreRevertResolveRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreRevertResolveRevisionEventDataFFI(_LoreRevertResolveRevisionEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevertResolveRevisionEventDataFFI From(
        _LoreRevertResolveRevisionEventData* input
    ) => new LoreRevertResolveRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreRevertResolveRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevertResolveRevisionEventData
        {
            Repository = Repository.Data,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevertResolveRevisionEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreRevertResolveRevisionEventData()
        : base(LoreEventTag.REVERT_RESOLVE_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevertConflictFileEventData
{
    private LoreString path;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreRevertConflictFileEventDataFFI : IDisposable
{
    private _LoreRevertConflictFileEventData* loreEvent;
    private bool disposed = false;

    private LoreRevertConflictFileEventDataFFI(_LoreRevertConflictFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevertConflictFileEventDataFFI From(
        _LoreRevertConflictFileEventData* input
    ) => new LoreRevertConflictFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreRevertConflictFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevertConflictFileEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevertConflictFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreRevertConflictFileEventData()
        : base(LoreEventTag.REVERT_CONFLICT_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevertUnresolveFileEventData
{
    private LoreString path;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreRevertUnresolveFileEventDataFFI : IDisposable
{
    private _LoreRevertUnresolveFileEventData* loreEvent;
    private bool disposed = false;

    private LoreRevertUnresolveFileEventDataFFI(_LoreRevertUnresolveFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevertUnresolveFileEventDataFFI From(
        _LoreRevertUnresolveFileEventData* input
    ) => new LoreRevertUnresolveFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreRevertUnresolveFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevertUnresolveFileEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevertUnresolveFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreRevertUnresolveFileEventData()
        : base(LoreEventTag.REVERT_UNRESOLVE_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevertUnresolveRevisionEventData
{
    private LoreRepositoryId repository;

    private LoreHash revision;

    /**
    * <summary>
    * Repository identifier.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Identifier of the revision.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreRevertUnresolveRevisionEventDataFFI : IDisposable
{
    private _LoreRevertUnresolveRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreRevertUnresolveRevisionEventDataFFI(_LoreRevertUnresolveRevisionEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevertUnresolveRevisionEventDataFFI From(
        _LoreRevertUnresolveRevisionEventData* input
    ) => new LoreRevertUnresolveRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreRevertUnresolveRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevertUnresolveRevisionEventData
        {
            Repository = Repository.Data,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevertUnresolveRevisionEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreRevertUnresolveRevisionEventData()
        : base(LoreEventTag.REVERT_UNRESOLVE_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchProtectEventData
{
    private LoreString name;

    /**
    * <summary>
    * Name of the protected branch.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }
}

public sealed unsafe class LoreBranchProtectEventDataFFI : IDisposable
{
    private _LoreBranchProtectEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchProtectEventDataFFI(_LoreBranchProtectEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchProtectEventDataFFI From(_LoreBranchProtectEventData* input) =>
        new LoreBranchProtectEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public LoreBranchProtectEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchProtectEventData { Name = Name };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchProtectEventData : LoreEvent
{
    public string Name { get; set; } = string.Empty;

    public LoreBranchProtectEventData()
        : base(LoreEventTag.BRANCH_PROTECT) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushEventData
{
    private LoreString remote;

    private LoreRepositoryId repository;

    private LoreBranchId branch;

    private LoreString branch_name;

    private LoreHash remote_revision;

    private LoreHash local_revision;

    private ulong remote_history;

    private ulong local_history;

    private byte flag_already_pushed;

    private byte flag_default;

    private byte flag_link;

    private byte flag_layer;

    /**
    * <summary>
    * The remote being pushed to.
    * </summary>
    */
    public string Remote
    {
        get => LoreString.ToNative(remote);
    }

    /**
    * <summary>
    * The repository being pushed.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * The branch being pushed.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * The name of the branch being pushed.
    * </summary>
    */
    public string BranchName
    {
        get => LoreString.ToNative(branch_name);
    }

    /**
    * <summary>
    * The latest revision of the branch on the remote.
    * </summary>
    */
    public LoreHash RemoteRevision
    {
        get => remote_revision;
    }

    /**
    * <summary>
    * The latest revision of the branch in the local repository.
    * </summary>
    */
    public LoreHash LocalRevision
    {
        get => local_revision;
    }

    /**
    * <summary>
    * The number of revisions on the remote that are not present locally.
    * </summary>
    */
    public ulong RemoteHistory
    {
        get => remote_history;
    }

    /**
    * <summary>
    * The number of local revisions to push.
    * </summary>
    */
    public ulong LocalHistory
    {
        get => local_history;
    }

    /**
    * <summary>
    * Set when the local revision is already present on the remote.
    * </summary>
    */
    public bool FlagAlreadyPushed
    {
        get => Convert.ToBoolean(flag_already_pushed);
    }

    /**
    * <summary>
    * Set when the branch is the repository's default branch.
    * </summary>
    */
    public bool FlagDefault
    {
        get => Convert.ToBoolean(flag_default);
    }

    /**
    * <summary>
    * Set when the repository is a linked repository.
    * </summary>
    */
    public bool FlagLink
    {
        get => Convert.ToBoolean(flag_link);
    }

    /**
    * <summary>
    * Set when the repository is a layer.
    * </summary>
    */
    public bool FlagLayer
    {
        get => Convert.ToBoolean(flag_layer);
    }
}

public sealed unsafe class LoreBranchPushEventDataFFI : IDisposable
{
    private _LoreBranchPushEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushEventDataFFI(_LoreBranchPushEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchPushEventDataFFI From(_LoreBranchPushEventData* input) =>
        new LoreBranchPushEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Remote
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Remote;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public string BranchName
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BranchName;
        }
    }

    public LoreHash RemoteRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteRevision;
        }
    }

    public LoreHash LocalRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LocalRevision;
        }
    }

    public ulong RemoteHistory
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteHistory;
        }
    }

    public ulong LocalHistory
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LocalHistory;
        }
    }

    public bool FlagAlreadyPushed
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagAlreadyPushed;
        }
    }

    public bool FlagDefault
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagDefault;
        }
    }

    public bool FlagLink
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagLink;
        }
    }

    public bool FlagLayer
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagLayer;
        }
    }

    public LoreBranchPushEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushEventData
        {
            Remote = Remote,

            Repository = Repository.Data,

            Branch = Branch.Data,

            BranchName = BranchName,

            RemoteRevision = RemoteRevision.Data,

            LocalRevision = LocalRevision.Data,

            RemoteHistory = RemoteHistory,

            LocalHistory = LocalHistory,

            FlagAlreadyPushed = FlagAlreadyPushed,

            FlagDefault = FlagDefault,

            FlagLink = FlagLink,

            FlagLayer = FlagLayer,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushEventData : LoreEvent
{
    public string Remote { get; set; } = string.Empty;

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public string BranchName { get; set; } = string.Empty;

    public byte[] RemoteRevision { get; set; } = Array.Empty<byte>();

    public byte[] LocalRevision { get; set; } = Array.Empty<byte>();

    public ulong RemoteHistory { get; set; }

    public ulong LocalHistory { get; set; }

    public bool FlagAlreadyPushed { get; set; }

    public bool FlagDefault { get; set; }

    public bool FlagLink { get; set; }

    public bool FlagLayer { get; set; }

    public LoreBranchPushEventData()
        : base(LoreEventTag.BRANCH_PUSH) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushRevisionUpdateBeginEventData
{
    private LoreHash revision;

    private LoreHash old_parent;

    private LoreHash new_parent;

    /**
    * <summary>
    * The revision being updated.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * The previous parent revision.
    * </summary>
    */
    public LoreHash OldParent
    {
        get => old_parent;
    }

    /**
    * <summary>
    * The new parent revision.
    * </summary>
    */
    public LoreHash NewParent
    {
        get => new_parent;
    }
}

public sealed unsafe class LoreBranchPushRevisionUpdateBeginEventDataFFI : IDisposable
{
    private _LoreBranchPushRevisionUpdateBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushRevisionUpdateBeginEventDataFFI(
        _LoreBranchPushRevisionUpdateBeginEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchPushRevisionUpdateBeginEventDataFFI From(
        _LoreBranchPushRevisionUpdateBeginEventData* input
    ) => new LoreBranchPushRevisionUpdateBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreHash OldParent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->OldParent;
        }
    }

    public LoreHash NewParent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NewParent;
        }
    }

    public LoreBranchPushRevisionUpdateBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushRevisionUpdateBeginEventData
        {
            Revision = Revision.Data,

            OldParent = OldParent.Data,

            NewParent = NewParent.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushRevisionUpdateBeginEventData : LoreEvent
{
    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public byte[] OldParent { get; set; } = Array.Empty<byte>();

    public byte[] NewParent { get; set; } = Array.Empty<byte>();

    public LoreBranchPushRevisionUpdateBeginEventData()
        : base(LoreEventTag.BRANCH_PUSH_REVISION_UPDATE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushRevisionUpdateEndEventData
{
    private LoreHash revision;

    /**
    * <summary>
    * The updated revision.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreBranchPushRevisionUpdateEndEventDataFFI : IDisposable
{
    private _LoreBranchPushRevisionUpdateEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushRevisionUpdateEndEventDataFFI(
        _LoreBranchPushRevisionUpdateEndEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchPushRevisionUpdateEndEventDataFFI From(
        _LoreBranchPushRevisionUpdateEndEventData* input
    ) => new LoreBranchPushRevisionUpdateEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreBranchPushRevisionUpdateEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushRevisionUpdateEndEventData { Revision = Revision.Data };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushRevisionUpdateEndEventData : LoreEvent
{
    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreBranchPushRevisionUpdateEndEventData()
        : base(LoreEventTag.BRANCH_PUSH_REVISION_UPDATE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushFragmentBeginEventData
{
    private ulong fragments;

    private ulong bytes_total;

    /**
    * <summary>
    * The number of fragments to transfer.
    * </summary>
    */
    public ulong Fragments
    {
        get => fragments;
    }

    /**
    * <summary>
    * The total number of bytes to transfer.
    * </summary>
    */
    public ulong BytesTotal
    {
        get => bytes_total;
    }
}

public sealed unsafe class LoreBranchPushFragmentBeginEventDataFFI : IDisposable
{
    private _LoreBranchPushFragmentBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushFragmentBeginEventDataFFI(_LoreBranchPushFragmentBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchPushFragmentBeginEventDataFFI From(
        _LoreBranchPushFragmentBeginEventData* input
    ) => new LoreBranchPushFragmentBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Fragments
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Fragments;
        }
    }

    public ulong BytesTotal
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BytesTotal;
        }
    }

    public LoreBranchPushFragmentBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushFragmentBeginEventData
        {
            Fragments = Fragments,

            BytesTotal = BytesTotal,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushFragmentBeginEventData : LoreEvent
{
    public ulong Fragments { get; set; }

    public ulong BytesTotal { get; set; }

    public LoreBranchPushFragmentBeginEventData()
        : base(LoreEventTag.BRANCH_PUSH_FRAGMENT_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushFragmentProgressEventData
{
    private ulong complete;

    private ulong count;

    private ulong bytes_transferred;

    private ulong bytes_total;

    /**
    * <summary>
    * The number of fragments transferred so far.
    * </summary>
    */
    public ulong Complete
    {
        get => complete;
    }

    /**
    * <summary>
    * The total number of fragments to transfer.
    * </summary>
    */
    public ulong Count
    {
        get => count;
    }

    /**
    * <summary>
    * The number of bytes transferred so far.
    * </summary>
    */
    public ulong BytesTransferred
    {
        get => bytes_transferred;
    }

    /**
    * <summary>
    * The total number of bytes to transfer.
    * </summary>
    */
    public ulong BytesTotal
    {
        get => bytes_total;
    }
}

public sealed unsafe class LoreBranchPushFragmentProgressEventDataFFI : IDisposable
{
    private _LoreBranchPushFragmentProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushFragmentProgressEventDataFFI(
        _LoreBranchPushFragmentProgressEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchPushFragmentProgressEventDataFFI From(
        _LoreBranchPushFragmentProgressEventData* input
    ) => new LoreBranchPushFragmentProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Complete
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Complete;
        }
    }

    public ulong Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public ulong BytesTransferred
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BytesTransferred;
        }
    }

    public ulong BytesTotal
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BytesTotal;
        }
    }

    public LoreBranchPushFragmentProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushFragmentProgressEventData
        {
            Complete = Complete,

            Count = Count,

            BytesTransferred = BytesTransferred,

            BytesTotal = BytesTotal,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushFragmentProgressEventData : LoreEvent
{
    public ulong Complete { get; set; }

    public ulong Count { get; set; }

    public ulong BytesTransferred { get; set; }

    public ulong BytesTotal { get; set; }

    public LoreBranchPushFragmentProgressEventData()
        : base(LoreEventTag.BRANCH_PUSH_FRAGMENT_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushFragmentEndEventData
{
    private ulong fragments;

    private ulong bytes_transferred;

    /**
    * <summary>
    * The number of fragments transferred.
    * </summary>
    */
    public ulong Fragments
    {
        get => fragments;
    }

    /**
    * <summary>
    * The number of bytes transferred.
    * </summary>
    */
    public ulong BytesTransferred
    {
        get => bytes_transferred;
    }
}

public sealed unsafe class LoreBranchPushFragmentEndEventDataFFI : IDisposable
{
    private _LoreBranchPushFragmentEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushFragmentEndEventDataFFI(_LoreBranchPushFragmentEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchPushFragmentEndEventDataFFI From(
        _LoreBranchPushFragmentEndEventData* input
    ) => new LoreBranchPushFragmentEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Fragments
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Fragments;
        }
    }

    public ulong BytesTransferred
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BytesTransferred;
        }
    }

    public LoreBranchPushFragmentEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushFragmentEndEventData
        {
            Fragments = Fragments,

            BytesTransferred = BytesTransferred,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushFragmentEndEventData : LoreEvent
{
    public ulong Fragments { get; set; }

    public ulong BytesTransferred { get; set; }

    public LoreBranchPushFragmentEndEventData()
        : base(LoreEventTag.BRANCH_PUSH_FRAGMENT_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushBranchCreateBeginEventData
{
    private LoreHash local_revision;

    /**
    * <summary>
    * The local revision the branch starts from.
    * </summary>
    */
    public LoreHash LocalRevision
    {
        get => local_revision;
    }
}

public sealed unsafe class LoreBranchPushBranchCreateBeginEventDataFFI : IDisposable
{
    private _LoreBranchPushBranchCreateBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushBranchCreateBeginEventDataFFI(
        _LoreBranchPushBranchCreateBeginEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchPushBranchCreateBeginEventDataFFI From(
        _LoreBranchPushBranchCreateBeginEventData* input
    ) => new LoreBranchPushBranchCreateBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash LocalRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LocalRevision;
        }
    }

    public LoreBranchPushBranchCreateBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushBranchCreateBeginEventData { LocalRevision = LocalRevision.Data };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushBranchCreateBeginEventData : LoreEvent
{
    public byte[] LocalRevision { get; set; } = Array.Empty<byte>();

    public LoreBranchPushBranchCreateBeginEventData()
        : base(LoreEventTag.BRANCH_PUSH_BRANCH_CREATE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushBranchCreateEndEventData
{
    private LoreHash remote_revision;

    /**
    * <summary>
    * The revision the branch points to on the remote.
    * </summary>
    */
    public LoreHash RemoteRevision
    {
        get => remote_revision;
    }
}

public sealed unsafe class LoreBranchPushBranchCreateEndEventDataFFI : IDisposable
{
    private _LoreBranchPushBranchCreateEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushBranchCreateEndEventDataFFI(
        _LoreBranchPushBranchCreateEndEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchPushBranchCreateEndEventDataFFI From(
        _LoreBranchPushBranchCreateEndEventData* input
    ) => new LoreBranchPushBranchCreateEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash RemoteRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteRevision;
        }
    }

    public LoreBranchPushBranchCreateEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushBranchCreateEndEventData { RemoteRevision = RemoteRevision.Data };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushBranchCreateEndEventData : LoreEvent
{
    public byte[] RemoteRevision { get; set; } = Array.Empty<byte>();

    public LoreBranchPushBranchCreateEndEventData()
        : base(LoreEventTag.BRANCH_PUSH_BRANCH_CREATE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushRevisionPushBeginEventData
{
    private LoreHash remote_revision;

    private LoreHash local_revision;

    /**
    * <summary>
    * The latest revision of the branch on the remote.
    * </summary>
    */
    public LoreHash RemoteRevision
    {
        get => remote_revision;
    }

    /**
    * <summary>
    * The local revision being pushed.
    * </summary>
    */
    public LoreHash LocalRevision
    {
        get => local_revision;
    }
}

public sealed unsafe class LoreBranchPushRevisionPushBeginEventDataFFI : IDisposable
{
    private _LoreBranchPushRevisionPushBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushRevisionPushBeginEventDataFFI(
        _LoreBranchPushRevisionPushBeginEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchPushRevisionPushBeginEventDataFFI From(
        _LoreBranchPushRevisionPushBeginEventData* input
    ) => new LoreBranchPushRevisionPushBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash RemoteRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteRevision;
        }
    }

    public LoreHash LocalRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LocalRevision;
        }
    }

    public LoreBranchPushRevisionPushBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushRevisionPushBeginEventData
        {
            RemoteRevision = RemoteRevision.Data,

            LocalRevision = LocalRevision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushRevisionPushBeginEventData : LoreEvent
{
    public byte[] RemoteRevision { get; set; } = Array.Empty<byte>();

    public byte[] LocalRevision { get; set; } = Array.Empty<byte>();

    public LoreBranchPushRevisionPushBeginEventData()
        : base(LoreEventTag.BRANCH_PUSH_REVISION_PUSH_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushRevisionPushUpdateEventData
{
    private LoreHash old_revision;

    private LoreHash new_revision;

    private ulong new_revision_number;

    /**
    * <summary>
    * The revision before the remote reassigned it.
    * </summary>
    */
    public LoreHash OldRevision
    {
        get => old_revision;
    }

    /**
    * <summary>
    * The revision the remote assigned.
    * </summary>
    */
    public LoreHash NewRevision
    {
        get => new_revision;
    }

    /**
    * <summary>
    * The sequential number of the new revision.
    * </summary>
    */
    public ulong NewRevisionNumber
    {
        get => new_revision_number;
    }
}

public sealed unsafe class LoreBranchPushRevisionPushUpdateEventDataFFI : IDisposable
{
    private _LoreBranchPushRevisionPushUpdateEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushRevisionPushUpdateEventDataFFI(
        _LoreBranchPushRevisionPushUpdateEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchPushRevisionPushUpdateEventDataFFI From(
        _LoreBranchPushRevisionPushUpdateEventData* input
    ) => new LoreBranchPushRevisionPushUpdateEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash OldRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->OldRevision;
        }
    }

    public LoreHash NewRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NewRevision;
        }
    }

    public ulong NewRevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NewRevisionNumber;
        }
    }

    public LoreBranchPushRevisionPushUpdateEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushRevisionPushUpdateEventData
        {
            OldRevision = OldRevision.Data,

            NewRevision = NewRevision.Data,

            NewRevisionNumber = NewRevisionNumber,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushRevisionPushUpdateEventData : LoreEvent
{
    public byte[] OldRevision { get; set; } = Array.Empty<byte>();

    public byte[] NewRevision { get; set; } = Array.Empty<byte>();

    public ulong NewRevisionNumber { get; set; }

    public LoreBranchPushRevisionPushUpdateEventData()
        : base(LoreEventTag.BRANCH_PUSH_REVISION_PUSH_UPDATE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchPushRevisionPushEndEventData
{
    private LoreHash old_remote_revision;

    private LoreHash new_remote_revision;

    private ulong new_remote_revision_number;

    private LoreString message;

    private byte fast_forward_merged;

    /**
    * <summary>
    * The branch revision on the remote before the push.
    * </summary>
    */
    public LoreHash OldRemoteRevision
    {
        get => old_remote_revision;
    }

    /**
    * <summary>
    * The branch revision on the remote after the push.
    * </summary>
    */
    public LoreHash NewRemoteRevision
    {
        get => new_remote_revision;
    }

    /**
    * <summary>
    * The sequential number of the new remote revision.
    * </summary>
    */
    public ulong NewRemoteRevisionNumber
    {
        get => new_remote_revision_number;
    }

    /**
    * <summary>
    * A message returned by the remote for the push.
    * </summary>
    */
    public string Message
    {
        get => LoreString.ToNative(message);
    }

    /**
    * <summary>
    * Set when the remote performed a fast-forward merge.
    * </summary>
    */
    public bool FastForwardMerged
    {
        get => Convert.ToBoolean(fast_forward_merged);
    }
}

public sealed unsafe class LoreBranchPushRevisionPushEndEventDataFFI : IDisposable
{
    private _LoreBranchPushRevisionPushEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchPushRevisionPushEndEventDataFFI(
        _LoreBranchPushRevisionPushEndEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreBranchPushRevisionPushEndEventDataFFI From(
        _LoreBranchPushRevisionPushEndEventData* input
    ) => new LoreBranchPushRevisionPushEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash OldRemoteRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->OldRemoteRevision;
        }
    }

    public LoreHash NewRemoteRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NewRemoteRevision;
        }
    }

    public ulong NewRemoteRevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NewRemoteRevisionNumber;
        }
    }

    public string Message
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Message;
        }
    }

    public bool FastForwardMerged
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FastForwardMerged;
        }
    }

    public LoreBranchPushRevisionPushEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchPushRevisionPushEndEventData
        {
            OldRemoteRevision = OldRemoteRevision.Data,

            NewRemoteRevision = NewRemoteRevision.Data,

            NewRemoteRevisionNumber = NewRemoteRevisionNumber,

            Message = Message,

            FastForwardMerged = FastForwardMerged,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchPushRevisionPushEndEventData : LoreEvent
{
    public byte[] OldRemoteRevision { get; set; } = Array.Empty<byte>();

    public byte[] NewRemoteRevision { get; set; } = Array.Empty<byte>();

    public ulong NewRemoteRevisionNumber { get; set; }

    public string Message { get; set; } = string.Empty;

    public bool FastForwardMerged { get; set; }

    public LoreBranchPushRevisionPushEndEventData()
        : base(LoreEventTag.BRANCH_PUSH_REVISION_PUSH_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchResetEventData
{
    private LoreContext id;

    private LoreString name;

    private LoreHash revision;

    /**
    * <summary>
    * Branch identifier.
    * </summary>
    */
    public LoreContext Id
    {
        get => id;
    }

    /**
    * <summary>
    * Branch name.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * Revision the branch was reset to.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreBranchResetEventDataFFI : IDisposable
{
    private _LoreBranchResetEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchResetEventDataFFI(_LoreBranchResetEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchResetEventDataFFI From(_LoreBranchResetEventData* input) =>
        new LoreBranchResetEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreContext Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreBranchResetEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchResetEventData
        {
            Id = Id.Data,

            Name = Name,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchResetEventData : LoreEvent
{
    public byte[] Id { get; set; } = Array.Empty<byte>();

    public string Name { get; set; } = string.Empty;

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreBranchResetEventData()
        : base(LoreEventTag.BRANCH_RESET) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchSwitchBeginEventData
{
    private LoreBranchSwitchData branch;

    /**
    * <summary>
    * Details of the branch being switched to.
    * </summary>
    */
    public LoreBranchSwitchData Branch
    {
        get => branch;
    }
}

public sealed unsafe class LoreBranchSwitchBeginEventDataFFI : IDisposable
{
    private _LoreBranchSwitchBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchSwitchBeginEventDataFFI(_LoreBranchSwitchBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchSwitchBeginEventDataFFI From(
        _LoreBranchSwitchBeginEventData* input
    ) => new LoreBranchSwitchBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchSwitchData Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreBranchSwitchBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchSwitchBeginEventData { Branch = Branch };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchSwitchBeginEventData : LoreEvent
{
    public LoreBranchSwitchData Branch { get; set; } = new();

    public LoreBranchSwitchBeginEventData()
        : base(LoreEventTag.BRANCH_SWITCH_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchSwitchEndEventData
{
    private LoreBranchSwitchData branch;

    /**
    * <summary>
    * Details of the branch that was switched to.
    * </summary>
    */
    public LoreBranchSwitchData Branch
    {
        get => branch;
    }
}

public sealed unsafe class LoreBranchSwitchEndEventDataFFI : IDisposable
{
    private _LoreBranchSwitchEndEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchSwitchEndEventDataFFI(_LoreBranchSwitchEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchSwitchEndEventDataFFI From(_LoreBranchSwitchEndEventData* input) =>
        new LoreBranchSwitchEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchSwitchData Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreBranchSwitchEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchSwitchEndEventData { Branch = Branch };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchSwitchEndEventData : LoreEvent
{
    public LoreBranchSwitchData Branch { get; set; } = new();

    public LoreBranchSwitchEndEventData()
        : base(LoreEventTag.BRANCH_SWITCH_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreBranchUnprotectEventData
{
    private LoreString name;

    /**
    * <summary>
    * Name of the unprotected branch.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }
}

public sealed unsafe class LoreBranchUnprotectEventDataFFI : IDisposable
{
    private _LoreBranchUnprotectEventData* loreEvent;
    private bool disposed = false;

    private LoreBranchUnprotectEventDataFFI(_LoreBranchUnprotectEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreBranchUnprotectEventDataFFI From(_LoreBranchUnprotectEventData* input) =>
        new LoreBranchUnprotectEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public LoreBranchUnprotectEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreBranchUnprotectEventData { Name = Name };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreBranchUnprotectEventData : LoreEvent
{
    public string Name { get; set; } = string.Empty;

    public LoreBranchUnprotectEventData()
        : base(LoreEventTag.BRANCH_UNPROTECT) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileInfoEventData
{
    private LoreString path;

    private LoreContext context;

    private LoreHash hash;

    private byte is_file;

    private byte is_dir;

    private byte flag_modified;

    private byte flag_deleted;

    private byte flag_added;

    private byte flag_conflict;

    private short mode;

    private ulong size;

    private ulong local_size;

    private LoreHash local_hash;

    private ulong filter_size;

    /**
    * <summary>
    * Path of the file or directory.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Context identifying the file or directory.
    * </summary>
    */
    public LoreContext Context
    {
        get => context;
    }

    /**
    * <summary>
    * Content hash of the file or directory.
    * </summary>
    */
    public LoreHash Hash
    {
        get => hash;
    }

    /**
    * <summary>
    * Set when the entry is a file.
    * </summary>
    */
    public bool IsFile
    {
        get => Convert.ToBoolean(is_file);
    }

    /**
    * <summary>
    * Set when the entry is a directory.
    * </summary>
    */
    public bool IsDir
    {
        get => Convert.ToBoolean(is_dir);
    }

    /**
    * <summary>
    * Set when the entry has been modified.
    * </summary>
    */
    public bool FlagModified
    {
        get => Convert.ToBoolean(flag_modified);
    }

    /**
    * <summary>
    * Set when the entry has been deleted.
    * </summary>
    */
    public bool FlagDeleted
    {
        get => Convert.ToBoolean(flag_deleted);
    }

    /**
    * <summary>
    * Set when the entry has been added.
    * </summary>
    */
    public bool FlagAdded
    {
        get => Convert.ToBoolean(flag_added);
    }

    /**
    * <summary>
    * Set when the entry is in conflict.
    * </summary>
    */
    public bool FlagConflict
    {
        get => Convert.ToBoolean(flag_conflict);
    }

    /**
    * <summary>
    * File mode bits.
    * </summary>
    */
    public short Mode
    {
        get => mode;
    }

    /**
    * <summary>
    * Size of the entry in the repository, in bytes.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * Size of the entry on the local filesystem, in bytes.
    * </summary>
    */
    public ulong LocalSize
    {
        get => local_size;
    }

    /**
    * <summary>
    * Content hash of the entry on the local filesystem.
    * </summary>
    */
    public LoreHash LocalHash
    {
        get => local_hash;
    }

    /**
    * <summary>
    * Size of the entry after filters are applied, in bytes.
    * </summary>
    */
    public ulong FilterSize
    {
        get => filter_size;
    }
}

public sealed unsafe class LoreFileInfoEventDataFFI : IDisposable
{
    private _LoreFileInfoEventData* loreEvent;
    private bool disposed = false;

    private LoreFileInfoEventDataFFI(_LoreFileInfoEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileInfoEventDataFFI From(_LoreFileInfoEventData* input) =>
        new LoreFileInfoEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreContext Context
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Context;
        }
    }

    public LoreHash Hash
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Hash;
        }
    }

    public bool IsFile
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsFile;
        }
    }

    public bool IsDir
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsDir;
        }
    }

    public bool FlagModified
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagModified;
        }
    }

    public bool FlagDeleted
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagDeleted;
        }
    }

    public bool FlagAdded
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagAdded;
        }
    }

    public bool FlagConflict
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagConflict;
        }
    }

    public short Mode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Mode;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public ulong LocalSize
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LocalSize;
        }
    }

    public LoreHash LocalHash
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LocalHash;
        }
    }

    public ulong FilterSize
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FilterSize;
        }
    }

    public LoreFileInfoEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileInfoEventData
        {
            Path = Path,

            Context = Context.Data,

            Hash = Hash.Data,

            IsFile = IsFile,

            IsDir = IsDir,

            FlagModified = FlagModified,

            FlagDeleted = FlagDeleted,

            FlagAdded = FlagAdded,

            FlagConflict = FlagConflict,

            Mode = Mode,

            Size = Size,

            LocalSize = LocalSize,

            LocalHash = LocalHash.Data,

            FilterSize = FilterSize,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileInfoEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public byte[] Context { get; set; } = Array.Empty<byte>();

    public byte[] Hash { get; set; } = Array.Empty<byte>();

    public bool IsFile { get; set; }

    public bool IsDir { get; set; }

    public bool FlagModified { get; set; }

    public bool FlagDeleted { get; set; }

    public bool FlagAdded { get; set; }

    public bool FlagConflict { get; set; }

    public short Mode { get; set; }

    public ulong Size { get; set; }

    public ulong LocalSize { get; set; }

    public byte[] LocalHash { get; set; } = Array.Empty<byte>();

    public ulong FilterSize { get; set; }

    public LoreFileInfoEventData()
        : base(LoreEventTag.FILE_INFO) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDiffEventData
{
    private LoreString path;

    private LoreString patch;

    private LoreFileAction action;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Unified-diff text describing the change.
    * </summary>
    */
    public string Patch
    {
        get => LoreString.ToNative(patch);
    }

    /**
    * <summary>
    * Action applied to the file.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }
}

public sealed unsafe class LoreFileDiffEventDataFFI : IDisposable
{
    private _LoreFileDiffEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDiffEventDataFFI(_LoreFileDiffEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileDiffEventDataFFI From(_LoreFileDiffEventData* input) =>
        new LoreFileDiffEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public string Patch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Patch;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public LoreFileDiffEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDiffEventData
        {
            Path = Path,

            Patch = Patch,

            Action = Action,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDiffEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public string Patch { get; set; } = string.Empty;

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public LoreFileDiffEventData()
        : base(LoreEventTag.FILE_DIFF) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileHashEventData
{
    private LoreString path;

    private ulong size;

    private LoreHash hash;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Size of the file in bytes.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * Content hash of the file.
    * </summary>
    */
    public LoreHash Hash
    {
        get => hash;
    }
}

public sealed unsafe class LoreFileHashEventDataFFI : IDisposable
{
    private _LoreFileHashEventData* loreEvent;
    private bool disposed = false;

    private LoreFileHashEventDataFFI(_LoreFileHashEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileHashEventDataFFI From(_LoreFileHashEventData* input) =>
        new LoreFileHashEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public LoreHash Hash
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Hash;
        }
    }

    public LoreFileHashEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileHashEventData
        {
            Path = Path,

            Size = Size,

            Hash = Hash.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileHashEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public ulong Size { get; set; }

    public byte[] Hash { get; set; } = Array.Empty<byte>();

    public LoreFileHashEventData()
        : base(LoreEventTag.FILE_HASH) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileHistoryEventData
{
    private LoreString path;

    private LoreRepositoryId repository;

    private LoreHash revision;

    private ulong revision_number;

    private LoreHashArray parent;

    private LoreAddress address;

    private ulong size;

    private LoreFileAction action;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Identifier of the repository.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Revision this entry belongs to.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Sequential number of the revision.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }

    /**
    * <summary>
    * Parent revisions of this revision.
    * </summary>
    */
    public byte[][] Parent
    {
        get => LoreHashArray.ToNative(parent);
    }

    /**
    * <summary>
    * Address of the file content at this revision.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * Size of the file in bytes at this revision.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * Action applied to the file at this revision.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }
}

public sealed unsafe class LoreFileHistoryEventDataFFI : IDisposable
{
    private _LoreFileHistoryEventData* loreEvent;
    private bool disposed = false;

    private LoreFileHistoryEventDataFFI(_LoreFileHistoryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileHistoryEventDataFFI From(_LoreFileHistoryEventData* input) =>
        new LoreFileHistoryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public byte[][] Parent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Parent;
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public LoreFileHistoryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileHistoryEventData
        {
            Path = Path,

            Repository = Repository.Data,

            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,

            Parent = Parent,

            Address = Address.Clone(),

            Size = Size,

            Action = Action,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileHistoryEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public byte[][] Parent { get; set; } = Array.Empty<byte[]>();

    public LoreAddress Address { get; set; } = new();

    public ulong Size { get; set; }

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public LoreFileHistoryEventData()
        : base(LoreEventTag.FILE_HISTORY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileWriteEventData
{
    private LoreString path;

    /**
    * <summary>
    * Path that was written.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreFileWriteEventDataFFI : IDisposable
{
    private _LoreFileWriteEventData* loreEvent;
    private bool disposed = false;

    private LoreFileWriteEventDataFFI(_LoreFileWriteEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileWriteEventDataFFI From(_LoreFileWriteEventData* input) =>
        new LoreFileWriteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreFileWriteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileWriteEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileWriteEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreFileWriteEventData()
        : base(LoreEventTag.FILE_WRITE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileObliterateEventData
{
    private LoreAddress address;

    private nuint num_fragments;

    private nuint num_payloads;

    /**
    * <summary>
    * Address of the obliterated content.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * Number of fragments removed.
    * </summary>
    */
    public nuint NumFragments
    {
        get => num_fragments;
    }

    /**
    * <summary>
    * Number of payloads removed.
    * </summary>
    */
    public nuint NumPayloads
    {
        get => num_payloads;
    }
}

public sealed unsafe class LoreFileObliterateEventDataFFI : IDisposable
{
    private _LoreFileObliterateEventData* loreEvent;
    private bool disposed = false;

    private LoreFileObliterateEventDataFFI(_LoreFileObliterateEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileObliterateEventDataFFI From(_LoreFileObliterateEventData* input) =>
        new LoreFileObliterateEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public nuint NumFragments
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NumFragments;
        }
    }

    public nuint NumPayloads
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NumPayloads;
        }
    }

    public LoreFileObliterateEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileObliterateEventData
        {
            Address = Address.Clone(),

            NumFragments = NumFragments,

            NumPayloads = NumPayloads,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileObliterateEventData : LoreEvent
{
    public LoreAddress Address { get; set; } = new();

    public nuint NumFragments { get; set; } = 0;

    public nuint NumPayloads { get; set; } = 0;

    public LoreFileObliterateEventData()
        : base(LoreEventTag.FILE_OBLITERATE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDumpEventData
{
    private LoreAddress address;

    private uint flags;

    private uint size_payload;

    private ulong size_content;

    private byte match_made;

    /**
    * <summary>
    * Address of the content.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * Flags describing the stored content.
    * </summary>
    */
    public uint Flags
    {
        get => flags;
    }

    /**
    * <summary>
    * Size of the stored payload in bytes.
    * </summary>
    */
    public uint SizePayload
    {
        get => size_payload;
    }

    /**
    * <summary>
    * Size of the content in bytes.
    * </summary>
    */
    public ulong SizeContent
    {
        get => size_content;
    }

    /**
    * <summary>
    * Set when a matching stored object was found.
    * </summary>
    */
    public bool MatchMade
    {
        get => Convert.ToBoolean(match_made);
    }
}

public sealed unsafe class LoreFileDumpEventDataFFI : IDisposable
{
    private _LoreFileDumpEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDumpEventDataFFI(_LoreFileDumpEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileDumpEventDataFFI From(_LoreFileDumpEventData* input) =>
        new LoreFileDumpEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public uint Flags
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Flags;
        }
    }

    public uint SizePayload
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SizePayload;
        }
    }

    public ulong SizeContent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SizeContent;
        }
    }

    public bool MatchMade
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->MatchMade;
        }
    }

    public LoreFileDumpEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDumpEventData
        {
            Address = Address.Clone(),

            Flags = Flags,

            SizePayload = SizePayload,

            SizeContent = SizeContent,

            MatchMade = MatchMade,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDumpEventData : LoreEvent
{
    public LoreAddress Address { get; set; } = new();

    public uint Flags { get; set; }

    public uint SizePayload { get; set; }

    public ulong SizeContent { get; set; }

    public bool MatchMade { get; set; }

    public LoreFileDumpEventData()
        : base(LoreEventTag.FILE_DUMP) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyAddBeginEventData
{
    private ulong path_count;

    private ulong dependency_count;

    /**
    * <summary>
    * Number of source files being processed.
    * </summary>
    */
    public ulong PathCount
    {
        get => path_count;
    }

    /**
    * <summary>
    * Number of dependency edges being added.
    * </summary>
    */
    public ulong DependencyCount
    {
        get => dependency_count;
    }
}

public sealed unsafe class LoreFileDependencyAddBeginEventDataFFI : IDisposable
{
    private _LoreFileDependencyAddBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyAddBeginEventDataFFI(_LoreFileDependencyAddBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyAddBeginEventDataFFI From(
        _LoreFileDependencyAddBeginEventData* input
    ) => new LoreFileDependencyAddBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong PathCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->PathCount;
        }
    }

    public ulong DependencyCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->DependencyCount;
        }
    }

    public LoreFileDependencyAddBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyAddBeginEventData
        {
            PathCount = PathCount,

            DependencyCount = DependencyCount,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyAddBeginEventData : LoreEvent
{
    public ulong PathCount { get; set; }

    public ulong DependencyCount { get; set; }

    public LoreFileDependencyAddBeginEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_ADD_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyAddEntryEventData
{
    private LoreString path;

    private LoreString dependency;

    private LoreStringArray tags;

    /**
    * <summary>
    * Path of the source file that gains the dependency.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Path of the file being depended on.
    * </summary>
    */
    public string Dependency
    {
        get => LoreString.ToNative(dependency);
    }

    /**
    * <summary>
    * Tags applied to this dependency edge.
    * </summary>
    */
    public string[] Tags
    {
        get => LoreStringArray.ToNative(tags);
    }
}

public sealed unsafe class LoreFileDependencyAddEntryEventDataFFI : IDisposable
{
    private _LoreFileDependencyAddEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyAddEntryEventDataFFI(_LoreFileDependencyAddEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyAddEntryEventDataFFI From(
        _LoreFileDependencyAddEntryEventData* input
    ) => new LoreFileDependencyAddEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public string Dependency
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Dependency;
        }
    }

    public string[] Tags
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Tags;
        }
    }

    public LoreFileDependencyAddEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyAddEntryEventData
        {
            Path = Path,

            Dependency = Dependency,

            Tags = Tags,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyAddEntryEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public string Dependency { get; set; } = string.Empty;

    public string[] Tags { get; set; } = Array.Empty<string>();

    public LoreFileDependencyAddEntryEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_ADD_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyAddEndEventData
{
    private ulong added_count;

    /**
    * <summary>
    * Number of dependency edges that were added.
    * </summary>
    */
    public ulong AddedCount
    {
        get => added_count;
    }
}

public sealed unsafe class LoreFileDependencyAddEndEventDataFFI : IDisposable
{
    private _LoreFileDependencyAddEndEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyAddEndEventDataFFI(_LoreFileDependencyAddEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyAddEndEventDataFFI From(
        _LoreFileDependencyAddEndEventData* input
    ) => new LoreFileDependencyAddEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong AddedCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->AddedCount;
        }
    }

    public LoreFileDependencyAddEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyAddEndEventData { AddedCount = AddedCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyAddEndEventData : LoreEvent
{
    public ulong AddedCount { get; set; }

    public LoreFileDependencyAddEndEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_ADD_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyRemoveBeginEventData
{
    private ulong path_count;

    private ulong dependency_count;

    /**
    * <summary>
    * Number of source files being processed.
    * </summary>
    */
    public ulong PathCount
    {
        get => path_count;
    }

    /**
    * <summary>
    * Number of dependency edges being removed.
    * </summary>
    */
    public ulong DependencyCount
    {
        get => dependency_count;
    }
}

public sealed unsafe class LoreFileDependencyRemoveBeginEventDataFFI : IDisposable
{
    private _LoreFileDependencyRemoveBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyRemoveBeginEventDataFFI(
        _LoreFileDependencyRemoveBeginEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyRemoveBeginEventDataFFI From(
        _LoreFileDependencyRemoveBeginEventData* input
    ) => new LoreFileDependencyRemoveBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong PathCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->PathCount;
        }
    }

    public ulong DependencyCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->DependencyCount;
        }
    }

    public LoreFileDependencyRemoveBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyRemoveBeginEventData
        {
            PathCount = PathCount,

            DependencyCount = DependencyCount,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyRemoveBeginEventData : LoreEvent
{
    public ulong PathCount { get; set; }

    public ulong DependencyCount { get; set; }

    public LoreFileDependencyRemoveBeginEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_REMOVE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyRemoveEntryEventData
{
    private LoreString path;

    private LoreString dependency;

    private LoreStringArray tags;

    /**
    * <summary>
    * Path of the source file that loses the dependency.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Path of the file that was depended on.
    * </summary>
    */
    public string Dependency
    {
        get => LoreString.ToNative(dependency);
    }

    /**
    * <summary>
    * Tags on the dependency edge being removed.
    * </summary>
    */
    public string[] Tags
    {
        get => LoreStringArray.ToNative(tags);
    }
}

public sealed unsafe class LoreFileDependencyRemoveEntryEventDataFFI : IDisposable
{
    private _LoreFileDependencyRemoveEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyRemoveEntryEventDataFFI(
        _LoreFileDependencyRemoveEntryEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyRemoveEntryEventDataFFI From(
        _LoreFileDependencyRemoveEntryEventData* input
    ) => new LoreFileDependencyRemoveEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public string Dependency
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Dependency;
        }
    }

    public string[] Tags
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Tags;
        }
    }

    public LoreFileDependencyRemoveEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyRemoveEntryEventData
        {
            Path = Path,

            Dependency = Dependency,

            Tags = Tags,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyRemoveEntryEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public string Dependency { get; set; } = string.Empty;

    public string[] Tags { get; set; } = Array.Empty<string>();

    public LoreFileDependencyRemoveEntryEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_REMOVE_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyRemoveEndEventData
{
    private ulong removed_count;

    /**
    * <summary>
    * Number of dependency edges that were removed.
    * </summary>
    */
    public ulong RemovedCount
    {
        get => removed_count;
    }
}

public sealed unsafe class LoreFileDependencyRemoveEndEventDataFFI : IDisposable
{
    private _LoreFileDependencyRemoveEndEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyRemoveEndEventDataFFI(_LoreFileDependencyRemoveEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyRemoveEndEventDataFFI From(
        _LoreFileDependencyRemoveEndEventData* input
    ) => new LoreFileDependencyRemoveEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong RemovedCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemovedCount;
        }
    }

    public LoreFileDependencyRemoveEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyRemoveEndEventData { RemovedCount = RemovedCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyRemoveEndEventData : LoreEvent
{
    public ulong RemovedCount { get; set; }

    public LoreFileDependencyRemoveEndEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_REMOVE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyListBeginEventData
{
    private ulong file_count;

    /**
    * <summary>
    * Number of files being listed.
    * </summary>
    */
    public ulong FileCount
    {
        get => file_count;
    }
}

public sealed unsafe class LoreFileDependencyListBeginEventDataFFI : IDisposable
{
    private _LoreFileDependencyListBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyListBeginEventDataFFI(_LoreFileDependencyListBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyListBeginEventDataFFI From(
        _LoreFileDependencyListBeginEventData* input
    ) => new LoreFileDependencyListBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong FileCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FileCount;
        }
    }

    public LoreFileDependencyListBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyListBeginEventData { FileCount = FileCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyListBeginEventData : LoreEvent
{
    public ulong FileCount { get; set; }

    public LoreFileDependencyListBeginEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_LIST_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyListFileEventData
{
    private LoreString path;

    private ulong entry_count;

    /**
    * <summary>
    * Path of the file whose dependencies are being listed.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Number of dependency entries for this file.
    * </summary>
    */
    public ulong EntryCount
    {
        get => entry_count;
    }
}

public sealed unsafe class LoreFileDependencyListFileEventDataFFI : IDisposable
{
    private _LoreFileDependencyListFileEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyListFileEventDataFFI(_LoreFileDependencyListFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyListFileEventDataFFI From(
        _LoreFileDependencyListFileEventData* input
    ) => new LoreFileDependencyListFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public ulong EntryCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->EntryCount;
        }
    }

    public LoreFileDependencyListFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyListFileEventData
        {
            Path = Path,

            EntryCount = EntryCount,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyListFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public ulong EntryCount { get; set; }

    public LoreFileDependencyListFileEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_LIST_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyListEntryEventData
{
    private LoreString path;

    private LoreStringArray tags;

    private uint depth;

    /**
    * <summary>
    * Path of the dependency.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Tags on this dependency edge.
    * </summary>
    */
    public string[] Tags
    {
        get => LoreStringArray.ToNative(tags);
    }

    /**
    * <summary>
    * Traversal depth, zero for a direct dependency.
    * </summary>
    */
    public uint Depth
    {
        get => depth;
    }
}

public sealed unsafe class LoreFileDependencyListEntryEventDataFFI : IDisposable
{
    private _LoreFileDependencyListEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyListEntryEventDataFFI(_LoreFileDependencyListEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyListEntryEventDataFFI From(
        _LoreFileDependencyListEntryEventData* input
    ) => new LoreFileDependencyListEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public string[] Tags
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Tags;
        }
    }

    public uint Depth
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Depth;
        }
    }

    public LoreFileDependencyListEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyListEntryEventData
        {
            Path = Path,

            Tags = Tags,

            Depth = Depth,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyListEntryEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public string[] Tags { get; set; } = Array.Empty<string>();

    public uint Depth { get; set; }

    public LoreFileDependencyListEntryEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_LIST_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyListFileEndEventData
{
    private LoreString path;

    /**
    * <summary>
    * Path of the file whose dependencies were listed.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreFileDependencyListFileEndEventDataFFI : IDisposable
{
    private _LoreFileDependencyListFileEndEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyListFileEndEventDataFFI(
        _LoreFileDependencyListFileEndEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyListFileEndEventDataFFI From(
        _LoreFileDependencyListFileEndEventData* input
    ) => new LoreFileDependencyListFileEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreFileDependencyListFileEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyListFileEndEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyListFileEndEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreFileDependencyListFileEndEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_LIST_FILE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileDependencyListEndEventData
{
    private ulong total_entry_count;

    /**
    * <summary>
    * Total number of dependency entries that were listed.
    * </summary>
    */
    public ulong TotalEntryCount
    {
        get => total_entry_count;
    }
}

public sealed unsafe class LoreFileDependencyListEndEventDataFFI : IDisposable
{
    private _LoreFileDependencyListEndEventData* loreEvent;
    private bool disposed = false;

    private LoreFileDependencyListEndEventDataFFI(_LoreFileDependencyListEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileDependencyListEndEventDataFFI From(
        _LoreFileDependencyListEndEventData* input
    ) => new LoreFileDependencyListEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong TotalEntryCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TotalEntryCount;
        }
    }

    public LoreFileDependencyListEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileDependencyListEndEventData { TotalEntryCount = TotalEntryCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileDependencyListEndEventData : LoreEvent
{
    public ulong TotalEntryCount { get; set; }

    public LoreFileDependencyListEndEventData()
        : base(LoreEventTag.FILE_DEPENDENCY_LIST_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileResetBeginEventData
{
    private nuint path_count;

    /**
    * <summary>
    * Number of paths requested for reset.
    * </summary>
    */
    public nuint PathCount
    {
        get => path_count;
    }
}

public sealed unsafe class LoreFileResetBeginEventDataFFI : IDisposable
{
    private _LoreFileResetBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreFileResetBeginEventDataFFI(_LoreFileResetBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileResetBeginEventDataFFI From(_LoreFileResetBeginEventData* input) =>
        new LoreFileResetBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint PathCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->PathCount;
        }
    }

    public LoreFileResetBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileResetBeginEventData { PathCount = PathCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileResetBeginEventData : LoreEvent
{
    public nuint PathCount { get; set; } = 0;

    public LoreFileResetBeginEventData()
        : base(LoreEventTag.FILE_RESET_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileResetProgressEventData
{
    private LoreFileResetCountData count;

    /**
    * <summary>
    * Current counts of items processed.
    * </summary>
    */
    public LoreFileResetCountData Count
    {
        get => count;
    }
}

public sealed unsafe class LoreFileResetProgressEventDataFFI : IDisposable
{
    private _LoreFileResetProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreFileResetProgressEventDataFFI(_LoreFileResetProgressEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileResetProgressEventDataFFI From(
        _LoreFileResetProgressEventData* input
    ) => new LoreFileResetProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreFileResetCountData Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreFileResetProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileResetProgressEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileResetProgressEventData : LoreEvent
{
    public LoreFileResetCountData Count { get; set; } = new();

    public LoreFileResetProgressEventData()
        : base(LoreEventTag.FILE_RESET_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileResetEndEventData
{
    private LoreFileResetCountData count;

    /**
    * <summary>
    * Final counts of items processed.
    * </summary>
    */
    public LoreFileResetCountData Count
    {
        get => count;
    }
}

public sealed unsafe class LoreFileResetEndEventDataFFI : IDisposable
{
    private _LoreFileResetEndEventData* loreEvent;
    private bool disposed = false;

    private LoreFileResetEndEventDataFFI(_LoreFileResetEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileResetEndEventDataFFI From(_LoreFileResetEndEventData* input) =>
        new LoreFileResetEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreFileResetCountData Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreFileResetEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileResetEndEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileResetEndEventData : LoreEvent
{
    public LoreFileResetCountData Count { get; set; } = new();

    public LoreFileResetEndEventData()
        : base(LoreEventTag.FILE_RESET_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileResetFileEventData
{
    private LoreString path;

    private LoreFileAction action;

    private LoreString from_path;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Action applied to the file.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }

    /**
    * <summary>
    * Previous path of the file, when it was moved.
    * </summary>
    */
    public string FromPath
    {
        get => LoreString.ToNative(from_path);
    }
}

public sealed unsafe class LoreFileResetFileEventDataFFI : IDisposable
{
    private _LoreFileResetFileEventData* loreEvent;
    private bool disposed = false;

    private LoreFileResetFileEventDataFFI(_LoreFileResetFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileResetFileEventDataFFI From(_LoreFileResetFileEventData* input) =>
        new LoreFileResetFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public string FromPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FromPath;
        }
    }

    public LoreFileResetFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileResetFileEventData
        {
            Path = Path,

            Action = Action,

            FromPath = FromPath,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileResetFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public string FromPath { get; set; } = string.Empty;

    public LoreFileResetFileEventData()
        : base(LoreEventTag.FILE_RESET_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFilterExcludeEventData
{
    private byte reason;

    private LoreString path;

    /**
    * <summary>
    * Reason the path was excluded.
    * </summary>
    */
    public bool Reason
    {
        get => Convert.ToBoolean(reason);
    }

    /**
    * <summary>
    * Path that was excluded.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreFilterExcludeEventDataFFI : IDisposable
{
    private _LoreFilterExcludeEventData* loreEvent;
    private bool disposed = false;

    private LoreFilterExcludeEventDataFFI(_LoreFilterExcludeEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFilterExcludeEventDataFFI From(_LoreFilterExcludeEventData* input) =>
        new LoreFilterExcludeEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public bool Reason
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Reason;
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreFilterExcludeEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFilterExcludeEventData
        {
            Reason = Reason,

            Path = Path,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFilterExcludeEventData : LoreEvent
{
    public bool Reason { get; set; }

    public string Path { get; set; } = string.Empty;

    public LoreFilterExcludeEventData()
        : base(LoreEventTag.FILTER_EXCLUDE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileStageBeginEventData
{
    private nuint path_count;

    /**
    * <summary>
    * Number of paths requested for staging.
    * </summary>
    */
    public nuint PathCount
    {
        get => path_count;
    }
}

public sealed unsafe class LoreFileStageBeginEventDataFFI : IDisposable
{
    private _LoreFileStageBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreFileStageBeginEventDataFFI(_LoreFileStageBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileStageBeginEventDataFFI From(_LoreFileStageBeginEventData* input) =>
        new LoreFileStageBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint PathCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->PathCount;
        }
    }

    public LoreFileStageBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileStageBeginEventData { PathCount = PathCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileStageBeginEventData : LoreEvent
{
    public nuint PathCount { get; set; } = 0;

    public LoreFileStageBeginEventData()
        : base(LoreEventTag.FILE_STAGE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileStageProgressEventData
{
    private LoreFileStageCountData count;

    /**
    * <summary>
    * Current counts of items processed.
    * </summary>
    */
    public LoreFileStageCountData Count
    {
        get => count;
    }
}

public sealed unsafe class LoreFileStageProgressEventDataFFI : IDisposable
{
    private _LoreFileStageProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreFileStageProgressEventDataFFI(_LoreFileStageProgressEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileStageProgressEventDataFFI From(
        _LoreFileStageProgressEventData* input
    ) => new LoreFileStageProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreFileStageCountData Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreFileStageProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileStageProgressEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileStageProgressEventData : LoreEvent
{
    public LoreFileStageCountData Count { get; set; } = new();

    public LoreFileStageProgressEventData()
        : base(LoreEventTag.FILE_STAGE_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileStageEndEventData
{
    private LoreFileStageCountData count;

    /**
    * <summary>
    * Final counts of items processed.
    * </summary>
    */
    public LoreFileStageCountData Count
    {
        get => count;
    }
}

public sealed unsafe class LoreFileStageEndEventDataFFI : IDisposable
{
    private _LoreFileStageEndEventData* loreEvent;
    private bool disposed = false;

    private LoreFileStageEndEventDataFFI(_LoreFileStageEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileStageEndEventDataFFI From(_LoreFileStageEndEventData* input) =>
        new LoreFileStageEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreFileStageCountData Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreFileStageEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileStageEndEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileStageEndEventData : LoreEvent
{
    public LoreFileStageCountData Count { get; set; } = new();

    public LoreFileStageEndEventData()
        : base(LoreEventTag.FILE_STAGE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileStageRevisionEventData
{
    private LoreRepositoryId repository;

    private LoreHash revision;

    /**
    * <summary>
    * Identifier of the repository.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Revision the files are staged against.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreFileStageRevisionEventDataFFI : IDisposable
{
    private _LoreFileStageRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreFileStageRevisionEventDataFFI(_LoreFileStageRevisionEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileStageRevisionEventDataFFI From(
        _LoreFileStageRevisionEventData* input
    ) => new LoreFileStageRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreFileStageRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileStageRevisionEventData
        {
            Repository = Repository.Data,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileStageRevisionEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreFileStageRevisionEventData()
        : base(LoreEventTag.FILE_STAGE_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileStageFileEventData
{
    private LoreString from_path;

    private LoreString path;

    private LoreFileAction action;

    /**
    * <summary>
    * Previous path of the file, when it was moved.
    * </summary>
    */
    public string FromPath
    {
        get => LoreString.ToNative(from_path);
    }

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Action applied to the file.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }
}

public sealed unsafe class LoreFileStageFileEventDataFFI : IDisposable
{
    private _LoreFileStageFileEventData* loreEvent;
    private bool disposed = false;

    private LoreFileStageFileEventDataFFI(_LoreFileStageFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileStageFileEventDataFFI From(_LoreFileStageFileEventData* input) =>
        new LoreFileStageFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string FromPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FromPath;
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public LoreFileStageFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileStageFileEventData
        {
            FromPath = FromPath,

            Path = Path,

            Action = Action,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileStageFileEventData : LoreEvent
{
    public string FromPath { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public LoreFileStageFileEventData()
        : base(LoreEventTag.FILE_STAGE_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileUnstageBeginEventData
{
    private nuint path_count;

    /**
    * <summary>
    * Number of paths requested for unstaging.
    * </summary>
    */
    public nuint PathCount
    {
        get => path_count;
    }
}

public sealed unsafe class LoreFileUnstageBeginEventDataFFI : IDisposable
{
    private _LoreFileUnstageBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreFileUnstageBeginEventDataFFI(_LoreFileUnstageBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileUnstageBeginEventDataFFI From(_LoreFileUnstageBeginEventData* input) =>
        new LoreFileUnstageBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint PathCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->PathCount;
        }
    }

    public LoreFileUnstageBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileUnstageBeginEventData { PathCount = PathCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileUnstageBeginEventData : LoreEvent
{
    public nuint PathCount { get; set; } = 0;

    public LoreFileUnstageBeginEventData()
        : base(LoreEventTag.FILE_UNSTAGE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileUnstageProgressEventData
{
    private LoreFileUnstageCountData count;

    /**
    * <summary>
    * Current counts of items processed.
    * </summary>
    */
    public LoreFileUnstageCountData Count
    {
        get => count;
    }
}

public sealed unsafe class LoreFileUnstageProgressEventDataFFI : IDisposable
{
    private _LoreFileUnstageProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreFileUnstageProgressEventDataFFI(_LoreFileUnstageProgressEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileUnstageProgressEventDataFFI From(
        _LoreFileUnstageProgressEventData* input
    ) => new LoreFileUnstageProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreFileUnstageCountData Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreFileUnstageProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileUnstageProgressEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileUnstageProgressEventData : LoreEvent
{
    public LoreFileUnstageCountData Count { get; set; } = new();

    public LoreFileUnstageProgressEventData()
        : base(LoreEventTag.FILE_UNSTAGE_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileUnstageEndEventData
{
    private LoreFileUnstageCountData count;

    /**
    * <summary>
    * Final counts of items processed.
    * </summary>
    */
    public LoreFileUnstageCountData Count
    {
        get => count;
    }
}

public sealed unsafe class LoreFileUnstageEndEventDataFFI : IDisposable
{
    private _LoreFileUnstageEndEventData* loreEvent;
    private bool disposed = false;

    private LoreFileUnstageEndEventDataFFI(_LoreFileUnstageEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileUnstageEndEventDataFFI From(_LoreFileUnstageEndEventData* input) =>
        new LoreFileUnstageEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreFileUnstageCountData Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreFileUnstageEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileUnstageEndEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileUnstageEndEventData : LoreEvent
{
    public LoreFileUnstageCountData Count { get; set; } = new();

    public LoreFileUnstageEndEventData()
        : base(LoreEventTag.FILE_UNSTAGE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileUnstageRevisionEventData
{
    private LoreRepositoryId repository;

    private LoreHash revision;

    /**
    * <summary>
    * Identifier of the repository.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Revision the files are unstaged against.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreFileUnstageRevisionEventDataFFI : IDisposable
{
    private _LoreFileUnstageRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreFileUnstageRevisionEventDataFFI(_LoreFileUnstageRevisionEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileUnstageRevisionEventDataFFI From(
        _LoreFileUnstageRevisionEventData* input
    ) => new LoreFileUnstageRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreFileUnstageRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileUnstageRevisionEventData
        {
            Repository = Repository.Data,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileUnstageRevisionEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreFileUnstageRevisionEventData()
        : base(LoreEventTag.FILE_UNSTAGE_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFileUnstageFileEventData
{
    private LoreString path;

    private LoreFileAction action;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Action applied to the file.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }
}

public sealed unsafe class LoreFileUnstageFileEventDataFFI : IDisposable
{
    private _LoreFileUnstageFileEventData* loreEvent;
    private bool disposed = false;

    private LoreFileUnstageFileEventDataFFI(_LoreFileUnstageFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFileUnstageFileEventDataFFI From(_LoreFileUnstageFileEventData* input) =>
        new LoreFileUnstageFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public LoreFileUnstageFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFileUnstageFileEventData
        {
            Path = Path,

            Action = Action,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFileUnstageFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public LoreFileUnstageFileEventData()
        : base(LoreEventTag.FILE_UNSTAGE_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreFragmentWriteEventData
{
    private LoreFragment fragment;

    private byte deduplicated;

    /**
    * <summary>
    * The fragment that was written
    * </summary>
    */
    public LoreFragment Fragment
    {
        get => fragment;
    }

    /**
    * <summary>
    * Non-zero if the fragment already existed and was deduplicated
    * </summary>
    */
    public bool Deduplicated
    {
        get => Convert.ToBoolean(deduplicated);
    }
}

public sealed unsafe class LoreFragmentWriteEventDataFFI : IDisposable
{
    private _LoreFragmentWriteEventData* loreEvent;
    private bool disposed = false;

    private LoreFragmentWriteEventDataFFI(_LoreFragmentWriteEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreFragmentWriteEventDataFFI From(_LoreFragmentWriteEventData* input) =>
        new LoreFragmentWriteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreFragment Fragment
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Fragment;
        }
    }

    public bool Deduplicated
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Deduplicated;
        }
    }

    public LoreFragmentWriteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreFragmentWriteEventData
        {
            Fragment = Fragment.Clone(),

            Deduplicated = Deduplicated,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreFragmentWriteEventData : LoreEvent
{
    public LoreFragment Fragment { get; set; } = new();

    public bool Deduplicated { get; set; }

    public LoreFragmentWriteEventData()
        : base(LoreEventTag.FRAGMENT_WRITE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLayerAddEventData
{
    private LoreString target_path;

    private LoreRepositoryId source_repository;

    private LoreString source_path;

    private LoreString metadata;

    private LoreHash revision;

    /**
    * <summary>
    * Path in the outer repository where the layer is placed.
    * </summary>
    */
    public string TargetPath
    {
        get => LoreString.ToNative(target_path);
    }

    /**
    * <summary>
    * Identifier of the source repository.
    * </summary>
    */
    public LoreRepositoryId SourceRepository
    {
        get => source_repository;
    }

    /**
    * <summary>
    * Path inside the source repository where the layer starts.
    * </summary>
    */
    public string SourcePath
    {
        get => LoreString.ToNative(source_path);
    }

    /**
    * <summary>
    * Metadata used to match revisions between the repositories.
    * </summary>
    */
    public string Metadata
    {
        get => LoreString.ToNative(metadata);
    }

    /**
    * <summary>
    * Revision of the source repository.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreLayerAddEventDataFFI : IDisposable
{
    private _LoreLayerAddEventData* loreEvent;
    private bool disposed = false;

    private LoreLayerAddEventDataFFI(_LoreLayerAddEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLayerAddEventDataFFI From(_LoreLayerAddEventData* input) =>
        new LoreLayerAddEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string TargetPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetPath;
        }
    }

    public LoreRepositoryId SourceRepository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourceRepository;
        }
    }

    public string SourcePath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourcePath;
        }
    }

    public string Metadata
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Metadata;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreLayerAddEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLayerAddEventData
        {
            TargetPath = TargetPath,

            SourceRepository = SourceRepository.Data,

            SourcePath = SourcePath,

            Metadata = Metadata,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLayerAddEventData : LoreEvent
{
    public string TargetPath { get; set; } = string.Empty;

    public byte[] SourceRepository { get; set; } = Array.Empty<byte>();

    public string SourcePath { get; set; } = string.Empty;

    public string Metadata { get; set; } = string.Empty;

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreLayerAddEventData()
        : base(LoreEventTag.LAYER_ADD) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLayerEntryEventData
{
    private LoreString target_path;

    private LoreRepositoryId source_repository;

    private LoreString source_path;

    private LoreString metadata;

    private LoreHash revision;

    /**
    * <summary>
    * Path in the outer repository where the layer is placed.
    * </summary>
    */
    public string TargetPath
    {
        get => LoreString.ToNative(target_path);
    }

    /**
    * <summary>
    * Identifier of the source repository.
    * </summary>
    */
    public LoreRepositoryId SourceRepository
    {
        get => source_repository;
    }

    /**
    * <summary>
    * Path inside the source repository where the layer starts.
    * </summary>
    */
    public string SourcePath
    {
        get => LoreString.ToNative(source_path);
    }

    /**
    * <summary>
    * Metadata used to match revisions between the repositories.
    * </summary>
    */
    public string Metadata
    {
        get => LoreString.ToNative(metadata);
    }

    /**
    * <summary>
    * Revision of the source repository.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreLayerEntryEventDataFFI : IDisposable
{
    private _LoreLayerEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreLayerEntryEventDataFFI(_LoreLayerEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLayerEntryEventDataFFI From(_LoreLayerEntryEventData* input) =>
        new LoreLayerEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string TargetPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetPath;
        }
    }

    public LoreRepositoryId SourceRepository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourceRepository;
        }
    }

    public string SourcePath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourcePath;
        }
    }

    public string Metadata
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Metadata;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreLayerEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLayerEntryEventData
        {
            TargetPath = TargetPath,

            SourceRepository = SourceRepository.Data,

            SourcePath = SourcePath,

            Metadata = Metadata,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLayerEntryEventData : LoreEvent
{
    public string TargetPath { get; set; } = string.Empty;

    public byte[] SourceRepository { get; set; } = Array.Empty<byte>();

    public string SourcePath { get; set; } = string.Empty;

    public string Metadata { get; set; } = string.Empty;

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreLayerEntryEventData()
        : base(LoreEventTag.LAYER_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLayerRemoveEventData
{
    private LoreString target_path;

    private LoreRepositoryId source_repository;

    private LoreString source_path;

    private LoreHash revision;

    private byte forced;

    private byte purged;

    private ulong file_count;

    private ulong directory_count;

    private ulong modified_count;

    /**
    * <summary>
    * Path in the outer repository where the layer was placed.
    * </summary>
    */
    public string TargetPath
    {
        get => LoreString.ToNative(target_path);
    }

    /**
    * <summary>
    * Identifier of the source repository.
    * </summary>
    */
    public LoreRepositoryId SourceRepository
    {
        get => source_repository;
    }

    /**
    * <summary>
    * Path inside the source repository where the layer started.
    * </summary>
    */
    public string SourcePath
    {
        get => LoreString.ToNative(source_path);
    }

    /**
    * <summary>
    * Revision of the source repository.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Set when removal was forced.
    * </summary>
    */
    public bool Forced
    {
        get => Convert.ToBoolean(forced);
    }

    /**
    * <summary>
    * Set when the layer files were purged from disk.
    * </summary>
    */
    public bool Purged
    {
        get => Convert.ToBoolean(purged);
    }

    /**
    * <summary>
    * Number of files removed.
    * </summary>
    */
    public ulong FileCount
    {
        get => file_count;
    }

    /**
    * <summary>
    * Number of directories removed.
    * </summary>
    */
    public ulong DirectoryCount
    {
        get => directory_count;
    }

    /**
    * <summary>
    * Number of modified files encountered.
    * </summary>
    */
    public ulong ModifiedCount
    {
        get => modified_count;
    }
}

public sealed unsafe class LoreLayerRemoveEventDataFFI : IDisposable
{
    private _LoreLayerRemoveEventData* loreEvent;
    private bool disposed = false;

    private LoreLayerRemoveEventDataFFI(_LoreLayerRemoveEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLayerRemoveEventDataFFI From(_LoreLayerRemoveEventData* input) =>
        new LoreLayerRemoveEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string TargetPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetPath;
        }
    }

    public LoreRepositoryId SourceRepository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourceRepository;
        }
    }

    public string SourcePath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourcePath;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public bool Forced
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Forced;
        }
    }

    public bool Purged
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Purged;
        }
    }

    public ulong FileCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FileCount;
        }
    }

    public ulong DirectoryCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->DirectoryCount;
        }
    }

    public ulong ModifiedCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ModifiedCount;
        }
    }

    public LoreLayerRemoveEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLayerRemoveEventData
        {
            TargetPath = TargetPath,

            SourceRepository = SourceRepository.Data,

            SourcePath = SourcePath,

            Revision = Revision.Data,

            Forced = Forced,

            Purged = Purged,

            FileCount = FileCount,

            DirectoryCount = DirectoryCount,

            ModifiedCount = ModifiedCount,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLayerRemoveEventData : LoreEvent
{
    public string TargetPath { get; set; } = string.Empty;

    public byte[] SourceRepository { get; set; } = Array.Empty<byte>();

    public string SourcePath { get; set; } = string.Empty;

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public bool Forced { get; set; }

    public bool Purged { get; set; }

    public ulong FileCount { get; set; }

    public ulong DirectoryCount { get; set; }

    public ulong ModifiedCount { get; set; }

    public LoreLayerRemoveEventData()
        : base(LoreEventTag.LAYER_REMOVE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLayerStagedEntryEventData
{
    private LoreString target_path;

    private LoreRepositoryId source_repository;

    private ulong staged_file_count;

    /**
    * <summary>
    * Path in the outer repository where the layer is placed.
    * </summary>
    */
    public string TargetPath
    {
        get => LoreString.ToNative(target_path);
    }

    /**
    * <summary>
    * Identifier of the source repository.
    * </summary>
    */
    public LoreRepositoryId SourceRepository
    {
        get => source_repository;
    }

    /**
    * <summary>
    * Number of staged files in the layer.
    * </summary>
    */
    public ulong StagedFileCount
    {
        get => staged_file_count;
    }
}

public sealed unsafe class LoreLayerStagedEntryEventDataFFI : IDisposable
{
    private _LoreLayerStagedEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreLayerStagedEntryEventDataFFI(_LoreLayerStagedEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLayerStagedEntryEventDataFFI From(_LoreLayerStagedEntryEventData* input) =>
        new LoreLayerStagedEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string TargetPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetPath;
        }
    }

    public LoreRepositoryId SourceRepository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourceRepository;
        }
    }

    public ulong StagedFileCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->StagedFileCount;
        }
    }

    public LoreLayerStagedEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLayerStagedEntryEventData
        {
            TargetPath = TargetPath,

            SourceRepository = SourceRepository.Data,

            StagedFileCount = StagedFileCount,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLayerStagedEntryEventData : LoreEvent
{
    public string TargetPath { get; set; } = string.Empty;

    public byte[] SourceRepository { get; set; } = Array.Empty<byte>();

    public ulong StagedFileCount { get; set; }

    public LoreLayerStagedEntryEventData()
        : base(LoreEventTag.LAYER_STAGED_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLinkChangeEventData
{
    private LoreString link_path;

    private LoreRepositoryId link_repository;

    private LoreBranchId branch;

    private LoreHash revision;

    private LoreFileAction action;

    /**
    * <summary>
    * Path of the link within the parent repository.
    * </summary>
    */
    public string LinkPath
    {
        get => LoreString.ToNative(link_path);
    }

    /**
    * <summary>
    * Identifier of the repository the link points to.
    * </summary>
    */
    public LoreRepositoryId LinkRepository
    {
        get => link_repository;
    }

    /**
    * <summary>
    * Identifier of the branch the link is pinned to.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Hash of the revision the link is pinned to.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Kind of change applied to the link.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }
}

public sealed unsafe class LoreLinkChangeEventDataFFI : IDisposable
{
    private _LoreLinkChangeEventData* loreEvent;
    private bool disposed = false;

    private LoreLinkChangeEventDataFFI(_LoreLinkChangeEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLinkChangeEventDataFFI From(_LoreLinkChangeEventData* input) =>
        new LoreLinkChangeEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string LinkPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LinkPath;
        }
    }

    public LoreRepositoryId LinkRepository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LinkRepository;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public LoreLinkChangeEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLinkChangeEventData
        {
            LinkPath = LinkPath,

            LinkRepository = LinkRepository.Data,

            Branch = Branch.Data,

            Revision = Revision.Data,

            Action = Action,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLinkChangeEventData : LoreEvent
{
    public string LinkPath { get; set; } = string.Empty;

    public byte[] LinkRepository { get; set; } = Array.Empty<byte>();

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public LoreLinkChangeEventData()
        : base(LoreEventTag.LINK_CHANGE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLinkEntryEventData
{
    private LoreRepositoryId link;

    private uint link_node;

    private LoreString link_path;

    private uint source_node;

    private LoreString source_path;

    private LoreBranchId branch;

    private LoreString branch_name;

    private LoreHash revision;

    private uint flags;

    /**
    * <summary>
    * Identifier of the repository the link points to.
    * </summary>
    */
    public LoreRepositoryId Link
    {
        get => link;
    }

    /**
    * <summary>
    * Identifier of the link node in the parent repository.
    * </summary>
    */
    public uint LinkNode
    {
        get => link_node;
    }

    /**
    * <summary>
    * Path of the link within the parent repository.
    * </summary>
    */
    public string LinkPath
    {
        get => LoreString.ToNative(link_path);
    }

    /**
    * <summary>
    * Identifier of the source node in the linked repository.
    * </summary>
    */
    public uint SourceNode
    {
        get => source_node;
    }

    /**
    * <summary>
    * Path of the source within the linked repository.
    * </summary>
    */
    public string SourcePath
    {
        get => LoreString.ToNative(source_path);
    }

    /**
    * <summary>
    * Identifier of the branch the link is pinned to.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Name of the branch the link is pinned to.
    * </summary>
    */
    public string BranchName
    {
        get => LoreString.ToNative(branch_name);
    }

    /**
    * <summary>
    * Hash of the revision the link is pinned to.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Link flags.
    * </summary>
    */
    public uint Flags
    {
        get => flags;
    }
}

public sealed unsafe class LoreLinkEntryEventDataFFI : IDisposable
{
    private _LoreLinkEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreLinkEntryEventDataFFI(_LoreLinkEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLinkEntryEventDataFFI From(_LoreLinkEntryEventData* input) =>
        new LoreLinkEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Link
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Link;
        }
    }

    public uint LinkNode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LinkNode;
        }
    }

    public string LinkPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LinkPath;
        }
    }

    public uint SourceNode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourceNode;
        }
    }

    public string SourcePath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourcePath;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public string BranchName
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BranchName;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public uint Flags
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Flags;
        }
    }

    public LoreLinkEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLinkEntryEventData
        {
            Link = Link.Data,

            LinkNode = LinkNode,

            LinkPath = LinkPath,

            SourceNode = SourceNode,

            SourcePath = SourcePath,

            Branch = Branch.Data,

            BranchName = BranchName,

            Revision = Revision.Data,

            Flags = Flags,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLinkEntryEventData : LoreEvent
{
    public byte[] Link { get; set; } = Array.Empty<byte>();

    public uint LinkNode { get; set; }

    public string LinkPath { get; set; } = string.Empty;

    public uint SourceNode { get; set; }

    public string SourcePath { get; set; } = string.Empty;

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public string BranchName { get; set; } = string.Empty;

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public uint Flags { get; set; }

    public LoreLinkEntryEventData()
        : base(LoreEventTag.LINK_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLockFileAcquireBeginEventData
{
    private ulong count;

    private byte ignored;

    /**
    * <summary>
    * Number of acquire entries that follow.
    * </summary>
    */
    public ulong Count
    {
        get => count;
    }

    /**
    * <summary>
    * Whether the entries that follow were already owned.
    * </summary>
    */
    public bool Ignored
    {
        get => Convert.ToBoolean(ignored);
    }
}

public sealed unsafe class LoreLockFileAcquireBeginEventDataFFI : IDisposable
{
    private _LoreLockFileAcquireBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreLockFileAcquireBeginEventDataFFI(_LoreLockFileAcquireBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLockFileAcquireBeginEventDataFFI From(
        _LoreLockFileAcquireBeginEventData* input
    ) => new LoreLockFileAcquireBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public bool Ignored
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Ignored;
        }
    }

    public LoreLockFileAcquireBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLockFileAcquireBeginEventData
        {
            Count = Count,

            Ignored = Ignored,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLockFileAcquireBeginEventData : LoreEvent
{
    public ulong Count { get; set; }

    public bool Ignored { get; set; }

    public LoreLockFileAcquireBeginEventData()
        : base(LoreEventTag.LOCK_FILE_ACQUIRE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLockFileAcquireEventData
{
    private LoreString path;

    /**
    * <summary>
    * The path whose lock is being acquired.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreLockFileAcquireEventDataFFI : IDisposable
{
    private _LoreLockFileAcquireEventData* loreEvent;
    private bool disposed = false;

    private LoreLockFileAcquireEventDataFFI(_LoreLockFileAcquireEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLockFileAcquireEventDataFFI From(_LoreLockFileAcquireEventData* input) =>
        new LoreLockFileAcquireEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreLockFileAcquireEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLockFileAcquireEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLockFileAcquireEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreLockFileAcquireEventData()
        : base(LoreEventTag.LOCK_FILE_ACQUIRE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLockFileStatusBeginEventData
{
    private ulong count;

    /**
    * <summary>
    * Number of status entries that follow.
    * </summary>
    */
    public ulong Count
    {
        get => count;
    }
}

public sealed unsafe class LoreLockFileStatusBeginEventDataFFI : IDisposable
{
    private _LoreLockFileStatusBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreLockFileStatusBeginEventDataFFI(_LoreLockFileStatusBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLockFileStatusBeginEventDataFFI From(
        _LoreLockFileStatusBeginEventData* input
    ) => new LoreLockFileStatusBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreLockFileStatusBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLockFileStatusBeginEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLockFileStatusBeginEventData : LoreEvent
{
    public ulong Count { get; set; }

    public LoreLockFileStatusBeginEventData()
        : base(LoreEventTag.LOCK_FILE_STATUS_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLockFileStatusEventData
{
    private LoreString path;

    private LoreString owner;

    private ulong locked_at;

    /**
    * <summary>
    * Path the status applies to.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Identifier of the user that holds the lock.
    * </summary>
    */
    public string Owner
    {
        get => LoreString.ToNative(owner);
    }

    /**
    * <summary>
    * Timestamp recorded when the lock was acquired.
    * </summary>
    */
    public ulong LockedAt
    {
        get => locked_at;
    }
}

public sealed unsafe class LoreLockFileStatusEventDataFFI : IDisposable
{
    private _LoreLockFileStatusEventData* loreEvent;
    private bool disposed = false;

    private LoreLockFileStatusEventDataFFI(_LoreLockFileStatusEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLockFileStatusEventDataFFI From(_LoreLockFileStatusEventData* input) =>
        new LoreLockFileStatusEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public string Owner
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Owner;
        }
    }

    public ulong LockedAt
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LockedAt;
        }
    }

    public LoreLockFileStatusEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLockFileStatusEventData
        {
            Path = Path,

            Owner = Owner,

            LockedAt = LockedAt,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLockFileStatusEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public string Owner { get; set; } = string.Empty;

    public ulong LockedAt { get; set; }

    public LoreLockFileStatusEventData()
        : base(LoreEventTag.LOCK_FILE_STATUS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLockFileQueryBeginEventData
{
    private ulong count;

    /**
    * <summary>
    * Number of query entries that follow.
    * </summary>
    */
    public ulong Count
    {
        get => count;
    }
}

public sealed unsafe class LoreLockFileQueryBeginEventDataFFI : IDisposable
{
    private _LoreLockFileQueryBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreLockFileQueryBeginEventDataFFI(_LoreLockFileQueryBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLockFileQueryBeginEventDataFFI From(
        _LoreLockFileQueryBeginEventData* input
    ) => new LoreLockFileQueryBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreLockFileQueryBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLockFileQueryBeginEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLockFileQueryBeginEventData : LoreEvent
{
    public ulong Count { get; set; }

    public LoreLockFileQueryBeginEventData()
        : base(LoreEventTag.LOCK_FILE_QUERY_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLockFileQueryEventData
{
    private LoreBranchId branch;

    private LoreString path;

    private LoreString owner;

    private ulong locked_at;

    /**
    * <summary>
    * Identifier of the branch the lock belongs to.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Path the lock applies to.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Identifier of the user that holds the lock.
    * </summary>
    */
    public string Owner
    {
        get => LoreString.ToNative(owner);
    }

    /**
    * <summary>
    * Timestamp recorded when the lock was acquired.
    * </summary>
    */
    public ulong LockedAt
    {
        get => locked_at;
    }
}

public sealed unsafe class LoreLockFileQueryEventDataFFI : IDisposable
{
    private _LoreLockFileQueryEventData* loreEvent;
    private bool disposed = false;

    private LoreLockFileQueryEventDataFFI(_LoreLockFileQueryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLockFileQueryEventDataFFI From(_LoreLockFileQueryEventData* input) =>
        new LoreLockFileQueryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public string Owner
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Owner;
        }
    }

    public ulong LockedAt
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LockedAt;
        }
    }

    public LoreLockFileQueryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLockFileQueryEventData
        {
            Branch = Branch.Data,

            Path = Path,

            Owner = Owner,

            LockedAt = LockedAt,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLockFileQueryEventData : LoreEvent
{
    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public string Path { get; set; } = string.Empty;

    public string Owner { get; set; } = string.Empty;

    public ulong LockedAt { get; set; }

    public LoreLockFileQueryEventData()
        : base(LoreEventTag.LOCK_FILE_QUERY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLockFileReleaseBeginEventData
{
    private ulong count;

    private byte not_found;

    /**
    * <summary>
    * Number of release entries that follow.
    * </summary>
    */
    public ulong Count
    {
        get => count;
    }

    /**
    * <summary>
    * Whether no matching lock was found to release.
    * </summary>
    */
    public bool NotFound
    {
        get => Convert.ToBoolean(not_found);
    }
}

public sealed unsafe class LoreLockFileReleaseBeginEventDataFFI : IDisposable
{
    private _LoreLockFileReleaseBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreLockFileReleaseBeginEventDataFFI(_LoreLockFileReleaseBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLockFileReleaseBeginEventDataFFI From(
        _LoreLockFileReleaseBeginEventData* input
    ) => new LoreLockFileReleaseBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public bool NotFound
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NotFound;
        }
    }

    public LoreLockFileReleaseBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLockFileReleaseBeginEventData
        {
            Count = Count,

            NotFound = NotFound,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLockFileReleaseBeginEventData : LoreEvent
{
    public ulong Count { get; set; }

    public bool NotFound { get; set; }

    public LoreLockFileReleaseBeginEventData()
        : base(LoreEventTag.LOCK_FILE_RELEASE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLockFileReleaseEventData
{
    private LoreString path;

    /**
    * <summary>
    * The path whose lock is being released.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreLockFileReleaseEventDataFFI : IDisposable
{
    private _LoreLockFileReleaseEventData* loreEvent;
    private bool disposed = false;

    private LoreLockFileReleaseEventDataFFI(_LoreLockFileReleaseEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLockFileReleaseEventDataFFI From(_LoreLockFileReleaseEventData* input) =>
        new LoreLockFileReleaseEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreLockFileReleaseEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLockFileReleaseEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLockFileReleaseEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreLockFileReleaseEventData()
        : base(LoreEventTag.LOCK_FILE_RELEASE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreMetadataClearFileEventData
{
    private LoreString path;

    /**
    * <summary>
    * Path of the file whose metadata was cleared.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreMetadataClearFileEventDataFFI : IDisposable
{
    private _LoreMetadataClearFileEventData* loreEvent;
    private bool disposed = false;

    private LoreMetadataClearFileEventDataFFI(_LoreMetadataClearFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreMetadataClearFileEventDataFFI From(
        _LoreMetadataClearFileEventData* input
    ) => new LoreMetadataClearFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreMetadataClearFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreMetadataClearFileEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreMetadataClearFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreMetadataClearFileEventData()
        : base(LoreEventTag.METADATA_CLEAR_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreMetadataClearRevisionEventData
{
    private LoreHash revision;

    /**
    * <summary>
    * Hash of the revision whose metadata was cleared.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreMetadataClearRevisionEventDataFFI : IDisposable
{
    private _LoreMetadataClearRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreMetadataClearRevisionEventDataFFI(_LoreMetadataClearRevisionEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreMetadataClearRevisionEventDataFFI From(
        _LoreMetadataClearRevisionEventData* input
    ) => new LoreMetadataClearRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreMetadataClearRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreMetadataClearRevisionEventData { Revision = Revision.Data };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreMetadataClearRevisionEventData : LoreEvent
{
    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreMetadataClearRevisionEventData()
        : base(LoreEventTag.METADATA_CLEAR_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LorePathIgnoreEventData
{
    private LoreString path;

    /**
    * <summary>
    * The ignored path
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LorePathIgnoreEventDataFFI : IDisposable
{
    private _LorePathIgnoreEventData* loreEvent;
    private bool disposed = false;

    private LorePathIgnoreEventDataFFI(_LorePathIgnoreEventData* input)
    {
        loreEvent = input;
    }

    internal static LorePathIgnoreEventDataFFI From(_LorePathIgnoreEventData* input) =>
        new LorePathIgnoreEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LorePathIgnoreEventData Clone()
    {
        VerifyPropertyAccess();
        return new LorePathIgnoreEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LorePathIgnoreEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LorePathIgnoreEventData()
        : base(LoreEventTag.PATH_IGNORE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryCreateEventData
{
    private LoreRepositoryId id;

    private LoreString name;

    private LoreString path;

    /**
    * <summary>
    * Identifier of the created repository.
    * </summary>
    */
    public LoreRepositoryId Id
    {
        get => id;
    }

    /**
    * <summary>
    * Name of the created repository.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * Local path of the created repository.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreRepositoryCreateEventDataFFI : IDisposable
{
    private _LoreRepositoryCreateEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryCreateEventDataFFI(_LoreRepositoryCreateEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryCreateEventDataFFI From(_LoreRepositoryCreateEventData* input) =>
        new LoreRepositoryCreateEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreRepositoryCreateEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryCreateEventData
        {
            Id = Id.Data,

            Name = Name,

            Path = Path,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryCreateEventData : LoreEvent
{
    public byte[] Id { get; set; } = Array.Empty<byte>();

    public string Name { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public LoreRepositoryCreateEventData()
        : base(LoreEventTag.REPOSITORY_CREATE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryCloneBeginEventData
{
    private LoreRepositoryId repository;

    private LoreString branch;

    private LoreHash revision;

    private LoreString path;

    /**
    * <summary>
    * Identifier of the repository being cloned.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Name of the branch being cloned.
    * </summary>
    */
    public string Branch
    {
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Revision being cloned.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Local path the clone is written to.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreRepositoryCloneBeginEventDataFFI : IDisposable
{
    private _LoreRepositoryCloneBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryCloneBeginEventDataFFI(_LoreRepositoryCloneBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryCloneBeginEventDataFFI From(
        _LoreRepositoryCloneBeginEventData* input
    ) => new LoreRepositoryCloneBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public string Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreRepositoryCloneBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryCloneBeginEventData
        {
            Repository = Repository.Data,

            Branch = Branch,

            Revision = Revision.Data,

            Path = Path,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryCloneBeginEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public string Branch { get; set; } = string.Empty;

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public string Path { get; set; } = string.Empty;

    public LoreRepositoryCloneBeginEventData()
        : base(LoreEventTag.REPOSITORY_CLONE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryCloneProgressEventData
{
    private LoreRepositoryCloneCountData count;

    /**
    * <summary>
    * Current progress counts.
    * </summary>
    */
    public LoreRepositoryCloneCountData Count
    {
        get => count;
    }
}

public sealed unsafe class LoreRepositoryCloneProgressEventDataFFI : IDisposable
{
    private _LoreRepositoryCloneProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryCloneProgressEventDataFFI(_LoreRepositoryCloneProgressEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryCloneProgressEventDataFFI From(
        _LoreRepositoryCloneProgressEventData* input
    ) => new LoreRepositoryCloneProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryCloneCountData Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreRepositoryCloneProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryCloneProgressEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryCloneProgressEventData : LoreEvent
{
    public LoreRepositoryCloneCountData Count { get; set; } = new();

    public LoreRepositoryCloneProgressEventData()
        : base(LoreEventTag.REPOSITORY_CLONE_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryCloneEndEventData
{
    private LoreString branch;

    private LoreHash revision;

    private LoreRepositoryCloneCountData count;

    /**
    * <summary>
    * Name of the branch that was cloned.
    * </summary>
    */
    public string Branch
    {
        get => LoreString.ToNative(branch);
    }

    /**
    * <summary>
    * Revision that was cloned.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Final progress counts.
    * </summary>
    */
    public LoreRepositoryCloneCountData Count
    {
        get => count;
    }
}

public sealed unsafe class LoreRepositoryCloneEndEventDataFFI : IDisposable
{
    private _LoreRepositoryCloneEndEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryCloneEndEventDataFFI(_LoreRepositoryCloneEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryCloneEndEventDataFFI From(
        _LoreRepositoryCloneEndEventData* input
    ) => new LoreRepositoryCloneEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreRepositoryCloneCountData Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreRepositoryCloneEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryCloneEndEventData
        {
            Branch = Branch,

            Revision = Revision.Data,

            Count = Count,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryCloneEndEventData : LoreEvent
{
    public string Branch { get; set; } = string.Empty;

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreRepositoryCloneCountData Count { get; set; } = new();

    public LoreRepositoryCloneEndEventData()
        : base(LoreEventTag.REPOSITORY_CLONE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreDependencyResolveBeginEventData
{
    private ulong root_count;

    /**
    * <summary>
    * Number of root files resolution starts from.
    * </summary>
    */
    public ulong RootCount
    {
        get => root_count;
    }
}

public sealed unsafe class LoreDependencyResolveBeginEventDataFFI : IDisposable
{
    private _LoreDependencyResolveBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreDependencyResolveBeginEventDataFFI(_LoreDependencyResolveBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreDependencyResolveBeginEventDataFFI From(
        _LoreDependencyResolveBeginEventData* input
    ) => new LoreDependencyResolveBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong RootCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RootCount;
        }
    }

    public LoreDependencyResolveBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreDependencyResolveBeginEventData { RootCount = RootCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreDependencyResolveBeginEventData : LoreEvent
{
    public ulong RootCount { get; set; }

    public LoreDependencyResolveBeginEventData()
        : base(LoreEventTag.DEPENDENCY_RESOLVE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreDependencyResolveItemEventData
{
    private LoreString source;

    private LoreString target;

    private LoreStringArray tags;

    /**
    * <summary>
    * Path of the file the dependency comes from.
    * </summary>
    */
    public string Source
    {
        get => LoreString.ToNative(source);
    }

    /**
    * <summary>
    * Path of the file the dependency points to.
    * </summary>
    */
    public string Target
    {
        get => LoreString.ToNative(target);
    }

    /**
    * <summary>
    * Tags on this dependency edge.
    * </summary>
    */
    public string[] Tags
    {
        get => LoreStringArray.ToNative(tags);
    }
}

public sealed unsafe class LoreDependencyResolveItemEventDataFFI : IDisposable
{
    private _LoreDependencyResolveItemEventData* loreEvent;
    private bool disposed = false;

    private LoreDependencyResolveItemEventDataFFI(_LoreDependencyResolveItemEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreDependencyResolveItemEventDataFFI From(
        _LoreDependencyResolveItemEventData* input
    ) => new LoreDependencyResolveItemEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Source
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Source;
        }
    }

    public string Target
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Target;
        }
    }

    public string[] Tags
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Tags;
        }
    }

    public LoreDependencyResolveItemEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreDependencyResolveItemEventData
        {
            Source = Source,

            Target = Target,

            Tags = Tags,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreDependencyResolveItemEventData : LoreEvent
{
    public string Source { get; set; } = string.Empty;

    public string Target { get; set; } = string.Empty;

    public string[] Tags { get; set; } = Array.Empty<string>();

    public LoreDependencyResolveItemEventData()
        : base(LoreEventTag.DEPENDENCY_RESOLVE_ITEM) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreDependencyResolveEndEventData
{
    private ulong resolved_count;

    /**
    * <summary>
    * Number of dependency edges that were resolved.
    * </summary>
    */
    public ulong ResolvedCount
    {
        get => resolved_count;
    }
}

public sealed unsafe class LoreDependencyResolveEndEventDataFFI : IDisposable
{
    private _LoreDependencyResolveEndEventData* loreEvent;
    private bool disposed = false;

    private LoreDependencyResolveEndEventDataFFI(_LoreDependencyResolveEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreDependencyResolveEndEventDataFFI From(
        _LoreDependencyResolveEndEventData* input
    ) => new LoreDependencyResolveEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong ResolvedCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ResolvedCount;
        }
    }

    public LoreDependencyResolveEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreDependencyResolveEndEventData { ResolvedCount = ResolvedCount };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreDependencyResolveEndEventData : LoreEvent
{
    public ulong ResolvedCount { get; set; }

    public LoreDependencyResolveEndEventData()
        : base(LoreEventTag.DEPENDENCY_RESOLVE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryDataEventData
{
    private LoreString remote_url;

    private LoreRepositoryId id;

    private LoreString name;

    private LoreString description;

    private LoreBranchId default_branch;

    private LoreString default_branch_name;

    private LoreString creator;

    private ulong created;

    /**
    * <summary>
    * Remote URL of the repository.
    * </summary>
    */
    public string RemoteUrl
    {
        get => LoreString.ToNative(remote_url);
    }

    /**
    * <summary>
    * Repository identifier.
    * </summary>
    */
    public LoreRepositoryId Id
    {
        get => id;
    }

    /**
    * <summary>
    * Repository name.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * Repository description.
    * </summary>
    */
    public string Description
    {
        get => LoreString.ToNative(description);
    }

    /**
    * <summary>
    * Identifier of the default branch.
    * </summary>
    */
    public LoreBranchId DefaultBranch
    {
        get => default_branch;
    }

    /**
    * <summary>
    * Name of the default branch.
    * </summary>
    */
    public string DefaultBranchName
    {
        get => LoreString.ToNative(default_branch_name);
    }

    /**
    * <summary>
    * Name of the user who created the repository.
    * </summary>
    */
    public string Creator
    {
        get => LoreString.ToNative(creator);
    }

    /**
    * <summary>
    * Creation time of the repository, in seconds since the Unix epoch.
    * </summary>
    */
    public ulong Created
    {
        get => created;
    }
}

public sealed unsafe class LoreRepositoryDataEventDataFFI : IDisposable
{
    private _LoreRepositoryDataEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryDataEventDataFFI(_LoreRepositoryDataEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryDataEventDataFFI From(_LoreRepositoryDataEventData* input) =>
        new LoreRepositoryDataEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string RemoteUrl
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteUrl;
        }
    }

    public LoreRepositoryId Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public string Description
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Description;
        }
    }

    public LoreBranchId DefaultBranch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->DefaultBranch;
        }
    }

    public string DefaultBranchName
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->DefaultBranchName;
        }
    }

    public string Creator
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Creator;
        }
    }

    public ulong Created
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Created;
        }
    }

    public LoreRepositoryDataEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryDataEventData
        {
            RemoteUrl = RemoteUrl,

            Id = Id.Data,

            Name = Name,

            Description = Description,

            DefaultBranch = DefaultBranch.Data,

            DefaultBranchName = DefaultBranchName,

            Creator = Creator,

            Created = Created,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryDataEventData : LoreEvent
{
    public string RemoteUrl { get; set; } = string.Empty;

    public byte[] Id { get; set; } = Array.Empty<byte>();

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public byte[] DefaultBranch { get; set; } = Array.Empty<byte>();

    public string DefaultBranchName { get; set; } = string.Empty;

    public string Creator { get; set; } = string.Empty;

    public ulong Created { get; set; }

    public LoreRepositoryDataEventData()
        : base(LoreEventTag.REPOSITORY_DATA) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryConfigGetEventData
{
    private LoreString key;

    private LoreString value;

    /**
    * <summary>
    * Configuration key.
    * </summary>
    */
    public string Key
    {
        get => LoreString.ToNative(key);
    }

    /**
    * <summary>
    * Configuration value for the key.
    * </summary>
    */
    public string Value
    {
        get => LoreString.ToNative(value);
    }
}

public sealed unsafe class LoreRepositoryConfigGetEventDataFFI : IDisposable
{
    private _LoreRepositoryConfigGetEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryConfigGetEventDataFFI(_LoreRepositoryConfigGetEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryConfigGetEventDataFFI From(
        _LoreRepositoryConfigGetEventData* input
    ) => new LoreRepositoryConfigGetEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Key
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Key;
        }
    }

    public string Value
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Value;
        }
    }

    public LoreRepositoryConfigGetEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryConfigGetEventData
        {
            Key = Key,

            Value = Value,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryConfigGetEventData : LoreEvent
{
    public string Key { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    public LoreRepositoryConfigGetEventData()
        : base(LoreEventTag.REPOSITORY_CONFIG_GET) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryDumpBeginEventData
{
    private LoreRepositoryId repository;

    private LoreHash revision;

    /**
    * <summary>
    * Repository identifier.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Revision being dumped.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }
}

public sealed unsafe class LoreRepositoryDumpBeginEventDataFFI : IDisposable
{
    private _LoreRepositoryDumpBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryDumpBeginEventDataFFI(_LoreRepositoryDumpBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryDumpBeginEventDataFFI From(
        _LoreRepositoryDumpBeginEventData* input
    ) => new LoreRepositoryDumpBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreRepositoryDumpBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryDumpBeginEventData
        {
            Repository = Repository.Data,

            Revision = Revision.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryDumpBeginEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreRepositoryDumpBeginEventData()
        : base(LoreEventTag.REPOSITORY_DUMP_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryDumpEndEventData
{
    private uint _unused;

    /**
    * <summary>
    * Placeholder field. The event carries no data.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreRepositoryDumpEndEventDataFFI : IDisposable
{
    private _LoreRepositoryDumpEndEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryDumpEndEventDataFFI(_LoreRepositoryDumpEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryDumpEndEventDataFFI From(
        _LoreRepositoryDumpEndEventData* input
    ) => new LoreRepositoryDumpEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreRepositoryDumpEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryDumpEndEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryDumpEndEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreRepositoryDumpEndEventData()
        : base(LoreEventTag.REPOSITORY_DUMP_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryListEntryEventData
{
    private LoreRepositoryId id;

    private LoreString name;

    /**
    * <summary>
    * Repository identifier.
    * </summary>
    */
    public LoreRepositoryId Id
    {
        get => id;
    }

    /**
    * <summary>
    * Repository name.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }
}

public sealed unsafe class LoreRepositoryListEntryEventDataFFI : IDisposable
{
    private _LoreRepositoryListEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryListEntryEventDataFFI(_LoreRepositoryListEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryListEntryEventDataFFI From(
        _LoreRepositoryListEntryEventData* input
    ) => new LoreRepositoryListEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public LoreRepositoryListEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryListEntryEventData
        {
            Id = Id.Data,

            Name = Name,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryListEntryEventData : LoreEvent
{
    public byte[] Id { get; set; } = Array.Empty<byte>();

    public string Name { get; set; } = string.Empty;

    public LoreRepositoryListEntryEventData()
        : base(LoreEventTag.REPOSITORY_LIST_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryInstanceEventData
{
    private LoreInstanceId instance_id;

    private LoreString path;

    private LoreString branch_name;

    private LoreBranchId branch;

    private LoreHash revision;

    private byte stale;

    /**
    * <summary>
    * Identifier of the instance
    * </summary>
    */
    public LoreInstanceId InstanceId
    {
        get => instance_id;
    }

    /**
    * <summary>
    * Filesystem path of the instance
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Name of the branch the instance has checked out
    * </summary>
    */
    public string BranchName
    {
        get => LoreString.ToNative(branch_name);
    }

    /**
    * <summary>
    * Identifier of the branch the instance has checked out
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Current revision hash for the instance
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Non-zero if the instance path no longer exists on disk
    * </summary>
    */
    public bool Stale
    {
        get => Convert.ToBoolean(stale);
    }
}

public sealed unsafe class LoreRepositoryInstanceEventDataFFI : IDisposable
{
    private _LoreRepositoryInstanceEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryInstanceEventDataFFI(_LoreRepositoryInstanceEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryInstanceEventDataFFI From(
        _LoreRepositoryInstanceEventData* input
    ) => new LoreRepositoryInstanceEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreInstanceId InstanceId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->InstanceId;
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public string BranchName
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BranchName;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public bool Stale
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Stale;
        }
    }

    public LoreRepositoryInstanceEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryInstanceEventData
        {
            InstanceId = InstanceId.Data,

            Path = Path,

            BranchName = BranchName,

            Branch = Branch.Data,

            Revision = Revision.Data,

            Stale = Stale,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryInstanceEventData : LoreEvent
{
    public byte[] InstanceId { get; set; } = Array.Empty<byte>();

    public string Path { get; set; } = string.Empty;

    public string BranchName { get; set; } = string.Empty;

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public bool Stale { get; set; }

    public LoreRepositoryInstanceEventData()
        : base(LoreEventTag.REPOSITORY_INSTANCE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryVerifyStateBeginEventData
{
    private uint _unused;

    /**
    * <summary>
    * Placeholder field. The event carries no data.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreRepositoryVerifyStateBeginEventDataFFI : IDisposable
{
    private _LoreRepositoryVerifyStateBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryVerifyStateBeginEventDataFFI(
        _LoreRepositoryVerifyStateBeginEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRepositoryVerifyStateBeginEventDataFFI From(
        _LoreRepositoryVerifyStateBeginEventData* input
    ) => new LoreRepositoryVerifyStateBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreRepositoryVerifyStateBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryVerifyStateBeginEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryVerifyStateBeginEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreRepositoryVerifyStateBeginEventData()
        : base(LoreEventTag.REPOSITORY_VERIFY_STATE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryVerifyStateEndEventData
{
    private LoreHash healed_staged_state;

    /**
    * <summary>
    * Identifier of the staged state after healing. Zero when nothing was healed.
    * </summary>
    */
    public LoreHash HealedStagedState
    {
        get => healed_staged_state;
    }
}

public sealed unsafe class LoreRepositoryVerifyStateEndEventDataFFI : IDisposable
{
    private _LoreRepositoryVerifyStateEndEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryVerifyStateEndEventDataFFI(_LoreRepositoryVerifyStateEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryVerifyStateEndEventDataFFI From(
        _LoreRepositoryVerifyStateEndEventData* input
    ) => new LoreRepositoryVerifyStateEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash HealedStagedState
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->HealedStagedState;
        }
    }

    public LoreRepositoryVerifyStateEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryVerifyStateEndEventData
        {
            HealedStagedState = HealedStagedState.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryVerifyStateEndEventData : LoreEvent
{
    public byte[] HealedStagedState { get; set; } = Array.Empty<byte>();

    public LoreRepositoryVerifyStateEndEventData()
        : base(LoreEventTag.REPOSITORY_VERIFY_STATE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryVerifyFragmentMatchEventData
{
    private uint slot;

    private uint index;

    private LoreRepositoryId repository;

    private LoreHash address_hash;

    private LoreContext address_context;

    private uint flags;

    private uint size_payload;

    private ulong size_content;

    private uint pack_offset;

    private uint pack_file;

    private ulong last_access;

    /**
    * <summary>
    * Slot the match was found in.
    * </summary>
    */
    public uint Slot
    {
        get => slot;
    }

    /**
    * <summary>
    * Index of the match within the slot.
    * </summary>
    */
    public uint Index
    {
        get => index;
    }

    /**
    * <summary>
    * Identifier of the repository the match belongs to.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Hash part of the fragment address.
    * </summary>
    */
    public LoreHash AddressHash
    {
        get => address_hash;
    }

    /**
    * <summary>
    * Context part of the fragment address.
    * </summary>
    */
    public LoreContext AddressContext
    {
        get => address_context;
    }

    /**
    * <summary>
    * Storage flags recorded for the fragment.
    * </summary>
    */
    public uint Flags
    {
        get => flags;
    }

    /**
    * <summary>
    * Stored size of the fragment payload in bytes.
    * </summary>
    */
    public uint SizePayload
    {
        get => size_payload;
    }

    /**
    * <summary>
    * Size of the fragment content in bytes.
    * </summary>
    */
    public ulong SizeContent
    {
        get => size_content;
    }

    /**
    * <summary>
    * Offset of the fragment within its pack file.
    * </summary>
    */
    public uint PackOffset
    {
        get => pack_offset;
    }

    /**
    * <summary>
    * Index of the pack file holding the fragment.
    * </summary>
    */
    public uint PackFile
    {
        get => pack_file;
    }

    /**
    * <summary>
    * Time the fragment was last accessed, in seconds since the Unix epoch.
    * </summary>
    */
    public ulong LastAccess
    {
        get => last_access;
    }
}

public sealed unsafe class LoreRepositoryVerifyFragmentMatchEventDataFFI : IDisposable
{
    private _LoreRepositoryVerifyFragmentMatchEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryVerifyFragmentMatchEventDataFFI(
        _LoreRepositoryVerifyFragmentMatchEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRepositoryVerifyFragmentMatchEventDataFFI From(
        _LoreRepositoryVerifyFragmentMatchEventData* input
    ) => new LoreRepositoryVerifyFragmentMatchEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Slot
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Slot;
        }
    }

    public uint Index
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Index;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash AddressHash
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->AddressHash;
        }
    }

    public LoreContext AddressContext
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->AddressContext;
        }
    }

    public uint Flags
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Flags;
        }
    }

    public uint SizePayload
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SizePayload;
        }
    }

    public ulong SizeContent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SizeContent;
        }
    }

    public uint PackOffset
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->PackOffset;
        }
    }

    public uint PackFile
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->PackFile;
        }
    }

    public ulong LastAccess
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LastAccess;
        }
    }

    public LoreRepositoryVerifyFragmentMatchEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryVerifyFragmentMatchEventData
        {
            Slot = Slot,

            Index = Index,

            Repository = Repository.Data,

            AddressHash = AddressHash.Data,

            AddressContext = AddressContext.Data,

            Flags = Flags,

            SizePayload = SizePayload,

            SizeContent = SizeContent,

            PackOffset = PackOffset,

            PackFile = PackFile,

            LastAccess = LastAccess,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryVerifyFragmentMatchEventData : LoreEvent
{
    public uint Slot { get; set; }

    public uint Index { get; set; }

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] AddressHash { get; set; } = Array.Empty<byte>();

    public byte[] AddressContext { get; set; } = Array.Empty<byte>();

    public uint Flags { get; set; }

    public uint SizePayload { get; set; }

    public ulong SizeContent { get; set; }

    public uint PackOffset { get; set; }

    public uint PackFile { get; set; }

    public ulong LastAccess { get; set; }

    public LoreRepositoryVerifyFragmentMatchEventData()
        : base(LoreEventTag.REPOSITORY_VERIFY_FRAGMENT_MATCH) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryVerifyFragmentEventData
{
    private LoreHash hash;

    private uint group_index;

    private uint bucket_index;

    private LoreString index_path;

    private uint entry_count;

    private uint packfile_entry_count;

    private uint match_count;

    private _LoreRepositoryVerifyFragmentMatchEventDataArray matches;

    private LoreString error;

    /**
    * <summary>
    * Hash of the fragment that was verified.
    * </summary>
    */
    public LoreHash Hash
    {
        get => hash;
    }

    /**
    * <summary>
    * Index of the group the fragment belongs to.
    * </summary>
    */
    public uint GroupIndex
    {
        get => group_index;
    }

    /**
    * <summary>
    * Index of the bucket the fragment belongs to.
    * </summary>
    */
    public uint BucketIndex
    {
        get => bucket_index;
    }

    /**
    * <summary>
    * Path of the index file examined for the fragment.
    * </summary>
    */
    public string IndexPath
    {
        get => LoreString.ToNative(index_path);
    }

    /**
    * <summary>
    * Number of entries in the index.
    * </summary>
    */
    public uint EntryCount
    {
        get => entry_count;
    }

    /**
    * <summary>
    * Number of entries in the pack file.
    * </summary>
    */
    public uint PackfileEntryCount
    {
        get => packfile_entry_count;
    }

    /**
    * <summary>
    * Number of stored copies found for the fragment.
    * </summary>
    */
    public uint MatchCount
    {
        get => match_count;
    }

    /**
    * <summary>
    * The stored copies found for the fragment.
    * </summary>
    */
    public ref _LoreRepositoryVerifyFragmentMatchEventDataArray Matches
    {
        get => ref matches;
    }

    /**
    * <summary>
    * Error message produced during verification. Empty on success.
    * </summary>
    */
    public string Error
    {
        get => LoreString.ToNative(error);
    }
}

public sealed unsafe class LoreRepositoryVerifyFragmentEventDataFFI : IDisposable
{
    private _LoreRepositoryVerifyFragmentEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryVerifyFragmentEventDataFFI(_LoreRepositoryVerifyFragmentEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryVerifyFragmentEventDataFFI From(
        _LoreRepositoryVerifyFragmentEventData* input
    ) => new LoreRepositoryVerifyFragmentEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash Hash
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Hash;
        }
    }

    public uint GroupIndex
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->GroupIndex;
        }
    }

    public uint BucketIndex
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BucketIndex;
        }
    }

    public string IndexPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IndexPath;
        }
    }

    public uint EntryCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->EntryCount;
        }
    }

    public uint PackfileEntryCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->PackfileEntryCount;
        }
    }

    public uint MatchCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->MatchCount;
        }
    }

    public LoreRepositoryVerifyFragmentMatchEventDataArrayFFI Matches
    {
        get
        {
            VerifyPropertyAccess();
            fixed (_LoreRepositoryVerifyFragmentMatchEventDataArray* ptr = &loreEvent->Matches)
            {
                return LoreRepositoryVerifyFragmentMatchEventDataArrayFFI.From(ptr);
            }
        }
    }

    public string Error
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Error;
        }
    }

    public LoreRepositoryVerifyFragmentEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryVerifyFragmentEventData
        {
            Hash = Hash.Data,

            GroupIndex = GroupIndex,

            BucketIndex = BucketIndex,

            IndexPath = IndexPath,

            EntryCount = EntryCount,

            PackfileEntryCount = PackfileEntryCount,

            MatchCount = MatchCount,

            Matches = Matches.Clone(),

            Error = Error,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryVerifyFragmentEventData : LoreEvent
{
    public byte[] Hash { get; set; } = Array.Empty<byte>();

    public uint GroupIndex { get; set; }

    public uint BucketIndex { get; set; }

    public string IndexPath { get; set; } = string.Empty;

    public uint EntryCount { get; set; }

    public uint PackfileEntryCount { get; set; }

    public uint MatchCount { get; set; }

    public LoreRepositoryVerifyFragmentMatchEventData[] Matches { get; set; } =
        Array.Empty<LoreRepositoryVerifyFragmentMatchEventData>();

    public string Error { get; set; } = string.Empty;

    public LoreRepositoryVerifyFragmentEventData()
        : base(LoreEventTag.REPOSITORY_VERIFY_FRAGMENT) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryVerifyFragmentRemoteEventData
{
    private LoreHash address_hash;

    private LoreContext address_context;

    private byte corrupted;

    private byte healed;

    private LoreString error;

    /**
    * <summary>
    * Hash part of the fragment address.
    * </summary>
    */
    public LoreHash AddressHash
    {
        get => address_hash;
    }

    /**
    * <summary>
    * Context part of the fragment address.
    * </summary>
    */
    public LoreContext AddressContext
    {
        get => address_context;
    }

    /**
    * <summary>
    * Non-zero when the fragment was found to be corrupted.
    * </summary>
    */
    public bool Corrupted
    {
        get => Convert.ToBoolean(corrupted);
    }

    /**
    * <summary>
    * Non-zero when the fragment was healed.
    * </summary>
    */
    public bool Healed
    {
        get => Convert.ToBoolean(healed);
    }

    /**
    * <summary>
    * Error message produced during verification. Empty on success.
    * </summary>
    */
    public string Error
    {
        get => LoreString.ToNative(error);
    }
}

public sealed unsafe class LoreRepositoryVerifyFragmentRemoteEventDataFFI : IDisposable
{
    private _LoreRepositoryVerifyFragmentRemoteEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryVerifyFragmentRemoteEventDataFFI(
        _LoreRepositoryVerifyFragmentRemoteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRepositoryVerifyFragmentRemoteEventDataFFI From(
        _LoreRepositoryVerifyFragmentRemoteEventData* input
    ) => new LoreRepositoryVerifyFragmentRemoteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash AddressHash
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->AddressHash;
        }
    }

    public LoreContext AddressContext
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->AddressContext;
        }
    }

    public bool Corrupted
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Corrupted;
        }
    }

    public bool Healed
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Healed;
        }
    }

    public string Error
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Error;
        }
    }

    public LoreRepositoryVerifyFragmentRemoteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryVerifyFragmentRemoteEventData
        {
            AddressHash = AddressHash.Data,

            AddressContext = AddressContext.Data,

            Corrupted = Corrupted,

            Healed = Healed,

            Error = Error,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryVerifyFragmentRemoteEventData : LoreEvent
{
    public byte[] AddressHash { get; set; } = Array.Empty<byte>();

    public byte[] AddressContext { get; set; } = Array.Empty<byte>();

    public bool Corrupted { get; set; }

    public bool Healed { get; set; }

    public string Error { get; set; } = string.Empty;

    public LoreRepositoryVerifyFragmentRemoteEventData()
        : base(LoreEventTag.REPOSITORY_VERIFY_FRAGMENT_REMOTE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryStateDumpEventData
{
    private ulong revision_number;

    private LoreHash revision;

    private LoreHash tree_hash;

    private ulong tree_size;

    /**
    * <summary>
    * Sequence number of the revision.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }

    /**
    * <summary>
    * Hash of the revision.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Hash of the state's node tree.
    * </summary>
    */
    public LoreHash TreeHash
    {
        get => tree_hash;
    }

    /**
    * <summary>
    * Size of the node tree in bytes.
    * </summary>
    */
    public ulong TreeSize
    {
        get => tree_size;
    }
}

public sealed unsafe class LoreRepositoryStateDumpEventDataFFI : IDisposable
{
    private _LoreRepositoryStateDumpEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryStateDumpEventDataFFI(_LoreRepositoryStateDumpEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryStateDumpEventDataFFI From(
        _LoreRepositoryStateDumpEventData* input
    ) => new LoreRepositoryStateDumpEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreHash TreeHash
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TreeHash;
        }
    }

    public ulong TreeSize
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TreeSize;
        }
    }

    public LoreRepositoryStateDumpEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryStateDumpEventData
        {
            RevisionNumber = RevisionNumber,

            Revision = Revision.Data,

            TreeHash = TreeHash.Data,

            TreeSize = TreeSize,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryStateDumpEventData : LoreEvent
{
    public ulong RevisionNumber { get; set; }

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public byte[] TreeHash { get; set; } = Array.Empty<byte>();

    public ulong TreeSize { get; set; }

    public LoreRepositoryStateDumpEventData()
        : base(LoreEventTag.REPOSITORY_STATE_DUMP) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryStateDumpNodeEventData
{
    private LoreString name;

    private uint id;

    private uint parent;

    private uint sibling;

    private short mode;

    private ulong size;

    private short flags;

    private LoreString type_data;

    /**
    * <summary>
    * Name of the node.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * Identifier of the node.
    * </summary>
    */
    public uint Id
    {
        get => id;
    }

    /**
    * <summary>
    * Identifier of the parent node.
    * </summary>
    */
    public uint Parent
    {
        get => parent;
    }

    /**
    * <summary>
    * Identifier of the next sibling node.
    * </summary>
    */
    public uint Sibling
    {
        get => sibling;
    }

    /**
    * <summary>
    * File mode of the node.
    * </summary>
    */
    public short Mode
    {
        get => mode;
    }

    /**
    * <summary>
    * Size of the node's content in bytes.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * Node flags.
    * </summary>
    */
    public short Flags
    {
        get => flags;
    }

    /**
    * <summary>
    * Type-specific detail for the node.
    * </summary>
    */
    public string TypeData
    {
        get => LoreString.ToNative(type_data);
    }
}

public sealed unsafe class LoreRepositoryStateDumpNodeEventDataFFI : IDisposable
{
    private _LoreRepositoryStateDumpNodeEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryStateDumpNodeEventDataFFI(_LoreRepositoryStateDumpNodeEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryStateDumpNodeEventDataFFI From(
        _LoreRepositoryStateDumpNodeEventData* input
    ) => new LoreRepositoryStateDumpNodeEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public uint Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public uint Parent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Parent;
        }
    }

    public uint Sibling
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Sibling;
        }
    }

    public short Mode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Mode;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public short Flags
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Flags;
        }
    }

    public string TypeData
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TypeData;
        }
    }

    public LoreRepositoryStateDumpNodeEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryStateDumpNodeEventData
        {
            Name = Name,

            Id = Id,

            Parent = Parent,

            Sibling = Sibling,

            Mode = Mode,

            Size = Size,

            Flags = Flags,

            TypeData = TypeData,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryStateDumpNodeEventData : LoreEvent
{
    public string Name { get; set; } = string.Empty;

    public uint Id { get; set; }

    public uint Parent { get; set; }

    public uint Sibling { get; set; }

    public short Mode { get; set; }

    public ulong Size { get; set; }

    public short Flags { get; set; }

    public string TypeData { get; set; } = string.Empty;

    public LoreRepositoryStateDumpNodeEventData()
        : base(LoreEventTag.REPOSITORY_STATE_DUMP_NODE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryStatusRevisionEventData
{
    private LoreRepositoryId repository;

    private LoreBranchId branch;

    private LoreString branch_name;

    private LoreHash revision;

    private ulong revision_number;

    private LoreHash revision_staged;

    private LoreHash revision_merged;

    private LoreHash revision_merged_parent_branch;

    private LoreHash revision_local;

    private ulong revision_local_number;

    private LoreHash revision_remote;

    private ulong revision_remote_number;

    private byte is_local_ahead;

    private byte is_remote_ahead;

    private byte remote_available;

    private byte remote_authorized;

    private byte remote_branch_exist;

    /**
    * <summary>
    * Repository identifier
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Current branch identifier
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Current branch name
    * </summary>
    */
    public string BranchName
    {
        get => LoreString.ToNative(branch_name);
    }

    /**
    * <summary>
    * Current revision identifier
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Current revision number
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }

    /**
    * <summary>
    * Staged revision identifier (zero when nothing is staged)
    * </summary>
    */
    public LoreHash RevisionStaged
    {
        get => revision_staged;
    }

    /**
    * <summary>
    * Incoming revision identifier of a pending merge (zero when none)
    * </summary>
    */
    public LoreHash RevisionMerged
    {
        get => revision_merged;
    }

    /**
    * <summary>
    * Last revision merged in from the parent branch (calculated and reported if sync point option is set).
    * </summary>
    */
    public LoreHash RevisionMergedParentBranch
    {
        get => revision_merged_parent_branch;
    }

    /**
    * <summary>
    * Local branch latest revision identifier
    * </summary>
    */
    public LoreHash RevisionLocal
    {
        get => revision_local;
    }

    /**
    * <summary>
    * Local branch latest revision number
    * </summary>
    */
    public ulong RevisionLocalNumber
    {
        get => revision_local_number;
    }

    /**
    * <summary>
    * Remote branch latest revision identifier (zero if unknown, branch not existing on remote or remote not available)
    * </summary>
    */
    public LoreHash RevisionRemote
    {
        get => revision_remote;
    }

    /**
    * <summary>
    * Remote branch latest revision number (zero if corresponding identifier is zero)
    * </summary>
    */
    public ulong RevisionRemoteNumber
    {
        get => revision_remote_number;
    }

    /**
    * <summary>
    * Local holds revisions not on the remote history line
    * </summary>
    */
    public bool IsLocalAhead
    {
        get => Convert.ToBoolean(is_local_ahead);
    }

    /**
    * <summary>
    * Remote holds revisions not present locally
    * </summary>
    */
    public bool IsRemoteAhead
    {
        get => Convert.ToBoolean(is_remote_ahead);
    }

    /**
    * <summary>
    * Remote configured and reachable with a local identity; connectivity only, not authorization
    * </summary>
    */
    public bool RemoteAvailable
    {
        get => Convert.ToBoolean(remote_available);
    }

    /**
    * <summary>
    * Remote revision query returned an authoritative answer, identity is authorized to access the repository
    * </summary>
    */
    public bool RemoteAuthorized
    {
        get => Convert.ToBoolean(remote_authorized);
    }

    /**
    * <summary>
    * Branch exists on the remote and the query returned a latest revisoin (possibly zero if branch does not exist on remote)
    * </summary>
    */
    public bool RemoteBranchExist
    {
        get => Convert.ToBoolean(remote_branch_exist);
    }
}

public sealed unsafe class LoreRepositoryStatusRevisionEventDataFFI : IDisposable
{
    private _LoreRepositoryStatusRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryStatusRevisionEventDataFFI(_LoreRepositoryStatusRevisionEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryStatusRevisionEventDataFFI From(
        _LoreRepositoryStatusRevisionEventData* input
    ) => new LoreRepositoryStatusRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public string BranchName
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BranchName;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public LoreHash RevisionStaged
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionStaged;
        }
    }

    public LoreHash RevisionMerged
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionMerged;
        }
    }

    public LoreHash RevisionMergedParentBranch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionMergedParentBranch;
        }
    }

    public LoreHash RevisionLocal
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionLocal;
        }
    }

    public ulong RevisionLocalNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionLocalNumber;
        }
    }

    public LoreHash RevisionRemote
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionRemote;
        }
    }

    public ulong RevisionRemoteNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionRemoteNumber;
        }
    }

    public bool IsLocalAhead
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsLocalAhead;
        }
    }

    public bool IsRemoteAhead
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsRemoteAhead;
        }
    }

    public bool RemoteAvailable
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteAvailable;
        }
    }

    public bool RemoteAuthorized
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteAuthorized;
        }
    }

    public bool RemoteBranchExist
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteBranchExist;
        }
    }

    public LoreRepositoryStatusRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryStatusRevisionEventData
        {
            Repository = Repository.Data,

            Branch = Branch.Data,

            BranchName = BranchName,

            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,

            RevisionStaged = RevisionStaged.Data,

            RevisionMerged = RevisionMerged.Data,

            RevisionMergedParentBranch = RevisionMergedParentBranch.Data,

            RevisionLocal = RevisionLocal.Data,

            RevisionLocalNumber = RevisionLocalNumber,

            RevisionRemote = RevisionRemote.Data,

            RevisionRemoteNumber = RevisionRemoteNumber,

            IsLocalAhead = IsLocalAhead,

            IsRemoteAhead = IsRemoteAhead,

            RemoteAvailable = RemoteAvailable,

            RemoteAuthorized = RemoteAuthorized,

            RemoteBranchExist = RemoteBranchExist,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryStatusRevisionEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public string BranchName { get; set; } = string.Empty;

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public byte[] RevisionStaged { get; set; } = Array.Empty<byte>();

    public byte[] RevisionMerged { get; set; } = Array.Empty<byte>();

    public byte[] RevisionMergedParentBranch { get; set; } = Array.Empty<byte>();

    public byte[] RevisionLocal { get; set; } = Array.Empty<byte>();

    public ulong RevisionLocalNumber { get; set; }

    public byte[] RevisionRemote { get; set; } = Array.Empty<byte>();

    public ulong RevisionRemoteNumber { get; set; }

    public bool IsLocalAhead { get; set; }

    public bool IsRemoteAhead { get; set; }

    public bool RemoteAvailable { get; set; }

    public bool RemoteAuthorized { get; set; }

    public bool RemoteBranchExist { get; set; }

    public LoreRepositoryStatusRevisionEventData()
        : base(LoreEventTag.REPOSITORY_STATUS_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryStatusFileEventData
{
    private LoreString path;

    private ulong size;

    private LoreFileAction action;

    private LoreNodeType type;

    private byte flag_staged;

    private byte flag_merged;

    private byte flag_conflict;

    private byte flag_conflict_unresolved;

    private byte flag_conflict_automerged;

    private byte flag_conflict_mine;

    private byte flag_conflict_theirs;

    private byte flag_dirty;

    private LoreString from_path;

    /**
    * <summary>
    * Path of the file relative to the repository root.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Size of the file in bytes.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * Change applied to the file, such as add, modify, delete, or move.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }

    /**
    * <summary>
    * Kind of node: file, directory, or link.
    * </summary>
    */
    public LoreNodeType Type
    {
        get => type;
    }

    /**
    * <summary>
    * Non-zero when the change is staged.
    * </summary>
    */
    public bool FlagStaged
    {
        get => Convert.ToBoolean(flag_staged);
    }

    /**
    * <summary>
    * Non-zero when the change comes from a merge.
    * </summary>
    */
    public bool FlagMerged
    {
        get => Convert.ToBoolean(flag_merged);
    }

    /**
    * <summary>
    * Non-zero when the file is in conflict.
    * </summary>
    */
    public bool FlagConflict
    {
        get => Convert.ToBoolean(flag_conflict);
    }

    /**
    * <summary>
    * Non-zero when the conflict is not yet resolved.
    * </summary>
    */
    public bool FlagConflictUnresolved
    {
        get => Convert.ToBoolean(flag_conflict_unresolved);
    }

    /**
    * <summary>
    * Non-zero when the conflict was resolved automatically.
    * </summary>
    */
    public bool FlagConflictAutomerged
    {
        get => Convert.ToBoolean(flag_conflict_automerged);
    }

    /**
    * <summary>
    * Non-zero when the local side was chosen to resolve the conflict.
    * </summary>
    */
    public bool FlagConflictMine
    {
        get => Convert.ToBoolean(flag_conflict_mine);
    }

    /**
    * <summary>
    * Non-zero when the incoming side was chosen to resolve the conflict.
    * </summary>
    */
    public bool FlagConflictTheirs
    {
        get => Convert.ToBoolean(flag_conflict_theirs);
    }

    /**
    * <summary>
    * Non-zero when the file differs from the recorded state.
    * </summary>
    */
    public bool FlagDirty
    {
        get => Convert.ToBoolean(flag_dirty);
    }

    /**
    * <summary>
    * Previous path of the file when it was moved or copied. Empty otherwise.
    * </summary>
    */
    public string FromPath
    {
        get => LoreString.ToNative(from_path);
    }
}

public sealed unsafe class LoreRepositoryStatusFileEventDataFFI : IDisposable
{
    private _LoreRepositoryStatusFileEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryStatusFileEventDataFFI(_LoreRepositoryStatusFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryStatusFileEventDataFFI From(
        _LoreRepositoryStatusFileEventData* input
    ) => new LoreRepositoryStatusFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public LoreNodeType Type
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Type;
        }
    }

    public bool FlagStaged
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagStaged;
        }
    }

    public bool FlagMerged
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagMerged;
        }
    }

    public bool FlagConflict
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagConflict;
        }
    }

    public bool FlagConflictUnresolved
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagConflictUnresolved;
        }
    }

    public bool FlagConflictAutomerged
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagConflictAutomerged;
        }
    }

    public bool FlagConflictMine
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagConflictMine;
        }
    }

    public bool FlagConflictTheirs
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagConflictTheirs;
        }
    }

    public bool FlagDirty
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagDirty;
        }
    }

    public string FromPath
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FromPath;
        }
    }

    public LoreRepositoryStatusFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryStatusFileEventData
        {
            Path = Path,

            Size = Size,

            Action = Action,

            Type = Type,

            FlagStaged = FlagStaged,

            FlagMerged = FlagMerged,

            FlagConflict = FlagConflict,

            FlagConflictUnresolved = FlagConflictUnresolved,

            FlagConflictAutomerged = FlagConflictAutomerged,

            FlagConflictMine = FlagConflictMine,

            FlagConflictTheirs = FlagConflictTheirs,

            FlagDirty = FlagDirty,

            FromPath = FromPath,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryStatusFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public ulong Size { get; set; }

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public LoreNodeType Type { get; set; } = LoreNodeType.DIRECTORY;

    public bool FlagStaged { get; set; }

    public bool FlagMerged { get; set; }

    public bool FlagConflict { get; set; }

    public bool FlagConflictUnresolved { get; set; }

    public bool FlagConflictAutomerged { get; set; }

    public bool FlagConflictMine { get; set; }

    public bool FlagConflictTheirs { get; set; }

    public bool FlagDirty { get; set; }

    public string FromPath { get; set; } = string.Empty;

    public LoreRepositoryStatusFileEventData()
        : base(LoreEventTag.REPOSITORY_STATUS_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryStatusCountEventData
{
    private ulong directories;

    private ulong files;

    /**
    * <summary>
    * Number of directories in the tree, view-filtered (staged state if
* present, otherwise the current revision)
    * </summary>
    */
    public ulong Directories
    {
        get => directories;
    }

    /**
    * <summary>
    * Number of files in the tree, view-filtered (staged state if present,
* otherwise the current revision)
    * </summary>
    */
    public ulong Files
    {
        get => files;
    }
}

public sealed unsafe class LoreRepositoryStatusCountEventDataFFI : IDisposable
{
    private _LoreRepositoryStatusCountEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryStatusCountEventDataFFI(_LoreRepositoryStatusCountEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryStatusCountEventDataFFI From(
        _LoreRepositoryStatusCountEventData* input
    ) => new LoreRepositoryStatusCountEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Directories
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Directories;
        }
    }

    public ulong Files
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Files;
        }
    }

    public LoreRepositoryStatusCountEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryStatusCountEventData
        {
            Directories = Directories,

            Files = Files,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryStatusCountEventData : LoreEvent
{
    public ulong Directories { get; set; }

    public ulong Files { get; set; }

    public LoreRepositoryStatusCountEventData()
        : base(LoreEventTag.REPOSITORY_STATUS_COUNT) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryStatusSummaryEventData
{
    private ulong adds;

    private ulong deletes;

    private ulong modifies;

    private ulong moves;

    private ulong copies;

    /**
    * <summary>
    * Number of files added.
    * </summary>
    */
    public ulong Adds
    {
        get => adds;
    }

    /**
    * <summary>
    * Number of files deleted.
    * </summary>
    */
    public ulong Deletes
    {
        get => deletes;
    }

    /**
    * <summary>
    * Number of files modified.
    * </summary>
    */
    public ulong Modifies
    {
        get => modifies;
    }

    /**
    * <summary>
    * Number of files moved.
    * </summary>
    */
    public ulong Moves
    {
        get => moves;
    }

    /**
    * <summary>
    * Number of files copied.
    * </summary>
    */
    public ulong Copies
    {
        get => copies;
    }
}

public sealed unsafe class LoreRepositoryStatusSummaryEventDataFFI : IDisposable
{
    private _LoreRepositoryStatusSummaryEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryStatusSummaryEventDataFFI(_LoreRepositoryStatusSummaryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRepositoryStatusSummaryEventDataFFI From(
        _LoreRepositoryStatusSummaryEventData* input
    ) => new LoreRepositoryStatusSummaryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Adds
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Adds;
        }
    }

    public ulong Deletes
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Deletes;
        }
    }

    public ulong Modifies
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Modifies;
        }
    }

    public ulong Moves
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Moves;
        }
    }

    public ulong Copies
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Copies;
        }
    }

    public LoreRepositoryStatusSummaryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryStatusSummaryEventData
        {
            Adds = Adds,

            Deletes = Deletes,

            Modifies = Modifies,

            Moves = Moves,

            Copies = Copies,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryStatusSummaryEventData : LoreEvent
{
    public ulong Adds { get; set; }

    public ulong Deletes { get; set; }

    public ulong Modifies { get; set; }

    public ulong Moves { get; set; }

    public ulong Copies { get; set; }

    public LoreRepositoryStatusSummaryEventData()
        : base(LoreEventTag.REPOSITORY_STATUS_SUMMARY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryStoreImmutableQueryEventData
{
    private LoreAddress address;

    private byte remote;

    private uint status;

    private byte payload;

    private byte subfragment;

    private uint flags;

    private uint payload_size;

    private ulong content_size;

    /**
    * <summary>
    * Address of fragment
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * Remote flag, true if results are from remote store, false if local store
    * </summary>
    */
    public bool Remote
    {
        get => Convert.ToBoolean(remote);
    }

    /**
    * <summary>
    * Status, where
* 0 = exact address exist
* 1 = hash exist in repository
* 2 = hash exist in other repository
* 3 = hash does not exist
    * </summary>
    */
    public uint Status
    {
        get => status;
    }

    /**
    * <summary>
    * Payload flag, true if payload data is present in the store, false if not
    * </summary>
    */
    public bool Payload
    {
        get => Convert.ToBoolean(payload);
    }

    /**
    * <summary>
    * Subfragment flag, true if this fragment was a subfragment of the original query, false if not
    * </summary>
    */
    public bool Subfragment
    {
        get => Convert.ToBoolean(subfragment);
    }

    /**
    * <summary>
    * Internal flags
    * </summary>
    */
    public uint Flags
    {
        get => flags;
    }

    /**
    * <summary>
    * Payload size
    * </summary>
    */
    public uint PayloadSize
    {
        get => payload_size;
    }

    /**
    * <summary>
    * Content size
    * </summary>
    */
    public ulong ContentSize
    {
        get => content_size;
    }
}

public sealed unsafe class LoreRepositoryStoreImmutableQueryEventDataFFI : IDisposable
{
    private _LoreRepositoryStoreImmutableQueryEventData* loreEvent;
    private bool disposed = false;

    private LoreRepositoryStoreImmutableQueryEventDataFFI(
        _LoreRepositoryStoreImmutableQueryEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRepositoryStoreImmutableQueryEventDataFFI From(
        _LoreRepositoryStoreImmutableQueryEventData* input
    ) => new LoreRepositoryStoreImmutableQueryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public bool Remote
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Remote;
        }
    }

    public uint Status
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Status;
        }
    }

    public bool Payload
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Payload;
        }
    }

    public bool Subfragment
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Subfragment;
        }
    }

    public uint Flags
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Flags;
        }
    }

    public uint PayloadSize
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->PayloadSize;
        }
    }

    public ulong ContentSize
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ContentSize;
        }
    }

    public LoreRepositoryStoreImmutableQueryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRepositoryStoreImmutableQueryEventData
        {
            Address = Address.Clone(),

            Remote = Remote,

            Status = Status,

            Payload = Payload,

            Subfragment = Subfragment,

            Flags = Flags,

            PayloadSize = PayloadSize,

            ContentSize = ContentSize,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRepositoryStoreImmutableQueryEventData : LoreEvent
{
    public LoreAddress Address { get; set; } = new();

    public bool Remote { get; set; }

    public uint Status { get; set; }

    public bool Payload { get; set; }

    public bool Subfragment { get; set; }

    public uint Flags { get; set; }

    public uint PayloadSize { get; set; }

    public ulong ContentSize { get; set; }

    public LoreRepositoryStoreImmutableQueryEventData()
        : base(LoreEventTag.REPOSITORY_STORE_IMMUTABLE_QUERY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionCommitBeginEventData
{
    private uint _unused;

    /**
    * <summary>
    * Unused placeholder field.
    * </summary>
    */
    public uint Unused
    {
        get => _unused;
    }
}

public sealed unsafe class LoreRevisionCommitBeginEventDataFFI : IDisposable
{
    private _LoreRevisionCommitBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionCommitBeginEventDataFFI(_LoreRevisionCommitBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionCommitBeginEventDataFFI From(
        _LoreRevisionCommitBeginEventData* input
    ) => new LoreRevisionCommitBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public uint Unused
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Unused;
        }
    }

    public LoreRevisionCommitBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionCommitBeginEventData { Unused = Unused };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionCommitBeginEventData : LoreEvent
{
    public uint Unused { get; set; }

    public LoreRevisionCommitBeginEventData()
        : base(LoreEventTag.REVISION_COMMIT_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionCommitProgressEventData
{
    private LoreRevisionCommitCountData count;

    /**
    * <summary>
    * Current progress counters.
    * </summary>
    */
    public LoreRevisionCommitCountData Count
    {
        get => count;
    }
}

public sealed unsafe class LoreRevisionCommitProgressEventDataFFI : IDisposable
{
    private _LoreRevisionCommitProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionCommitProgressEventDataFFI(_LoreRevisionCommitProgressEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionCommitProgressEventDataFFI From(
        _LoreRevisionCommitProgressEventData* input
    ) => new LoreRevisionCommitProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRevisionCommitCountData Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreRevisionCommitProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionCommitProgressEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionCommitProgressEventData : LoreEvent
{
    public LoreRevisionCommitCountData Count { get; set; } = new();

    public LoreRevisionCommitProgressEventData()
        : base(LoreEventTag.REVISION_COMMIT_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionCommitEndEventData
{
    private LoreRevisionCommitCountData count;

    /**
    * <summary>
    * Final progress counters.
    * </summary>
    */
    public LoreRevisionCommitCountData Count
    {
        get => count;
    }
}

public sealed unsafe class LoreRevisionCommitEndEventDataFFI : IDisposable
{
    private _LoreRevisionCommitEndEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionCommitEndEventDataFFI(_LoreRevisionCommitEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionCommitEndEventDataFFI From(
        _LoreRevisionCommitEndEventData* input
    ) => new LoreRevisionCommitEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRevisionCommitCountData Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreRevisionCommitEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionCommitEndEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionCommitEndEventData : LoreEvent
{
    public LoreRevisionCommitCountData Count { get; set; } = new();

    public LoreRevisionCommitEndEventData()
        : base(LoreEventTag.REVISION_COMMIT_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionCommitRevisionEventData
{
    private LoreRepositoryId repository;

    private LoreBranchId branch;

    private LoreHash revision;

    private ulong revision_number;

    private LoreHash parent;

    private LoreHash parent_other;

    /**
    * <summary>
    * Identifier of the repository the revision belongs to.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Identifier of the branch the revision was committed on.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Signature of the committed revision.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Sequential number of the revision.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }

    /**
    * <summary>
    * Signature of the first parent revision.
    * </summary>
    */
    public LoreHash Parent
    {
        get => parent;
    }

    /**
    * <summary>
    * Signature of the second parent revision, set for a merge.
    * </summary>
    */
    public LoreHash ParentOther
    {
        get => parent_other;
    }
}

public sealed unsafe class LoreRevisionCommitRevisionEventDataFFI : IDisposable
{
    private _LoreRevisionCommitRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionCommitRevisionEventDataFFI(_LoreRevisionCommitRevisionEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionCommitRevisionEventDataFFI From(
        _LoreRevisionCommitRevisionEventData* input
    ) => new LoreRevisionCommitRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public LoreHash Parent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Parent;
        }
    }

    public LoreHash ParentOther
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ParentOther;
        }
    }

    public LoreRevisionCommitRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionCommitRevisionEventData
        {
            Repository = Repository.Data,

            Branch = Branch.Data,

            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,

            Parent = Parent.Data,

            ParentOther = ParentOther.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionCommitRevisionEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public byte[] Parent { get; set; } = Array.Empty<byte>();

    public byte[] ParentOther { get; set; } = Array.Empty<byte>();

    public LoreRevisionCommitRevisionEventData()
        : base(LoreEventTag.REVISION_COMMIT_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionInfoEventData
{
    private LoreRepositoryId repository;

    private LoreHash revision;

    private ulong revision_number;

    private LoreHashArray parent;

    /**
    * <summary>
    * Repository identifier the revision belongs to.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Revision hash signature.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Revision number.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }

    /**
    * <summary>
    * Parent revision hashes; the first is the direct parent and the second
* is the other parent of a merge, or zero when there is none.
    * </summary>
    */
    public byte[][] Parent
    {
        get => LoreHashArray.ToNative(parent);
    }
}

public sealed unsafe class LoreRevisionInfoEventDataFFI : IDisposable
{
    private _LoreRevisionInfoEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionInfoEventDataFFI(_LoreRevisionInfoEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionInfoEventDataFFI From(_LoreRevisionInfoEventData* input) =>
        new LoreRevisionInfoEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public byte[][] Parent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Parent;
        }
    }

    public LoreRevisionInfoEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionInfoEventData
        {
            Repository = Repository.Data,

            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,

            Parent = Parent,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionInfoEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public byte[][] Parent { get; set; } = Array.Empty<byte[]>();

    public LoreRevisionInfoEventData()
        : base(LoreEventTag.REVISION_INFO) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionInfoDeltaEventData
{
    private LoreString path;

    private ulong size;

    private LoreFileAction action;

    private byte flag_modify;

    private byte flag_merged;

    private byte flag_file;

    /**
    * <summary>
    * Path of the file relative to the repository root.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Size of the file in bytes.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * Action applied to the file.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }

    /**
    * <summary>
    * Flag indicating the file content was modified.
    * </summary>
    */
    public bool FlagModify
    {
        get => Convert.ToBoolean(flag_modify);
    }

    /**
    * <summary>
    * Flag indicating the change came from a merge.
    * </summary>
    */
    public bool FlagMerged
    {
        get => Convert.ToBoolean(flag_merged);
    }

    /**
    * <summary>
    * Flag indicating the entry is a file rather than a directory.
    * </summary>
    */
    public bool FlagFile
    {
        get => Convert.ToBoolean(flag_file);
    }
}

public sealed unsafe class LoreRevisionInfoDeltaEventDataFFI : IDisposable
{
    private _LoreRevisionInfoDeltaEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionInfoDeltaEventDataFFI(_LoreRevisionInfoDeltaEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionInfoDeltaEventDataFFI From(
        _LoreRevisionInfoDeltaEventData* input
    ) => new LoreRevisionInfoDeltaEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public bool FlagModify
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagModify;
        }
    }

    public bool FlagMerged
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagMerged;
        }
    }

    public bool FlagFile
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagFile;
        }
    }

    public LoreRevisionInfoDeltaEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionInfoDeltaEventData
        {
            Path = Path,

            Size = Size,

            Action = Action,

            FlagModify = FlagModify,

            FlagMerged = FlagMerged,

            FlagFile = FlagFile,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionInfoDeltaEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public ulong Size { get; set; }

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public bool FlagModify { get; set; }

    public bool FlagMerged { get; set; }

    public bool FlagFile { get; set; }

    public LoreRevisionInfoDeltaEventData()
        : base(LoreEventTag.REVISION_INFO_DELTA) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionDiffFileEventData
{
    private LoreString path;

    private LoreFileAction action;

    private byte old_is_file;

    private byte new_is_file;

    private LoreAddress old_address;

    private LoreAddress new_address;

    /**
    * <summary>
    * Path of the file relative to the repository root.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Action applied to the file.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }

    /**
    * <summary>
    * Flag indicating the entry on the source side is a file rather than a directory.
    * </summary>
    */
    public bool OldIsFile
    {
        get => Convert.ToBoolean(old_is_file);
    }

    /**
    * <summary>
    * Flag indicating the entry on the target side is a file rather than a directory.
    * </summary>
    */
    public bool NewIsFile
    {
        get => Convert.ToBoolean(new_is_file);
    }

    /**
    * <summary>
    * Address of the file content on the source side.
    * </summary>
    */
    public LoreAddress OldAddress
    {
        get => old_address;
    }

    /**
    * <summary>
    * Address of the file content on the target side.
    * </summary>
    */
    public LoreAddress NewAddress
    {
        get => new_address;
    }
}

public sealed unsafe class LoreRevisionDiffFileEventDataFFI : IDisposable
{
    private _LoreRevisionDiffFileEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionDiffFileEventDataFFI(_LoreRevisionDiffFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionDiffFileEventDataFFI From(_LoreRevisionDiffFileEventData* input) =>
        new LoreRevisionDiffFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public bool OldIsFile
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->OldIsFile;
        }
    }

    public bool NewIsFile
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NewIsFile;
        }
    }

    public LoreAddress OldAddress
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->OldAddress;
        }
    }

    public LoreAddress NewAddress
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NewAddress;
        }
    }

    public LoreRevisionDiffFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionDiffFileEventData
        {
            Path = Path,

            Action = Action,

            OldIsFile = OldIsFile,

            NewIsFile = NewIsFile,

            OldAddress = OldAddress.Clone(),

            NewAddress = NewAddress.Clone(),
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionDiffFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public bool OldIsFile { get; set; }

    public bool NewIsFile { get; set; }

    public LoreAddress OldAddress { get; set; } = new();

    public LoreAddress NewAddress { get; set; } = new();

    public LoreRevisionDiffFileEventData()
        : base(LoreEventTag.REVISION_DIFF_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionFindEventData
{
    private LoreHash signature;

    /**
    * <summary>
    * Signature of the revision that was found.
    * </summary>
    */
    public LoreHash Signature
    {
        get => signature;
    }
}

public sealed unsafe class LoreRevisionFindEventDataFFI : IDisposable
{
    private _LoreRevisionFindEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionFindEventDataFFI(_LoreRevisionFindEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionFindEventDataFFI From(_LoreRevisionFindEventData* input) =>
        new LoreRevisionFindEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash Signature
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Signature;
        }
    }

    public LoreRevisionFindEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionFindEventData { Signature = Signature.Data };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionFindEventData : LoreEvent
{
    public byte[] Signature { get; set; } = Array.Empty<byte>();

    public LoreRevisionFindEventData()
        : base(LoreEventTag.REVISION_FIND) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionHistoryEventData
{
    private LoreRepositoryId repository;

    private LoreBranchId branch;

    /**
    * <summary>
    * Repository identifier the history belongs to.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Branch identifier the history is listed for.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }
}

public sealed unsafe class LoreRevisionHistoryEventDataFFI : IDisposable
{
    private _LoreRevisionHistoryEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionHistoryEventDataFFI(_LoreRevisionHistoryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionHistoryEventDataFFI From(_LoreRevisionHistoryEventData* input) =>
        new LoreRevisionHistoryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreRevisionHistoryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionHistoryEventData
        {
            Repository = Repository.Data,

            Branch = Branch.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionHistoryEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public LoreRevisionHistoryEventData()
        : base(LoreEventTag.REVISION_HISTORY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionHistoryEntryEventData
{
    private LoreHash revision;

    private ulong revision_number;

    private LoreHashArray parent;

    /**
    * <summary>
    * Revision hash signature.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Revision number.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }

    /**
    * <summary>
    * Parent revision hashes; the first is the direct parent and the second
* is the other parent of a merge, or zero when there is none.
    * </summary>
    */
    public byte[][] Parent
    {
        get => LoreHashArray.ToNative(parent);
    }
}

public sealed unsafe class LoreRevisionHistoryEntryEventDataFFI : IDisposable
{
    private _LoreRevisionHistoryEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionHistoryEntryEventDataFFI(_LoreRevisionHistoryEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionHistoryEntryEventDataFFI From(
        _LoreRevisionHistoryEntryEventData* input
    ) => new LoreRevisionHistoryEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public byte[][] Parent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Parent;
        }
    }

    public LoreRevisionHistoryEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionHistoryEntryEventData
        {
            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,

            Parent = Parent,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionHistoryEntryEventData : LoreEvent
{
    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public byte[][] Parent { get; set; } = Array.Empty<byte[]>();

    public LoreRevisionHistoryEntryEventData()
        : base(LoreEventTag.REVISION_HISTORY_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionRestoreFileBeginEventData
{
    private nuint count;

    /**
    * <summary>
    * Number of files to process.
    * </summary>
    */
    public nuint Count
    {
        get => count;
    }
}

public sealed unsafe class LoreRevisionRestoreFileBeginEventDataFFI : IDisposable
{
    private _LoreRevisionRestoreFileBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionRestoreFileBeginEventDataFFI(_LoreRevisionRestoreFileBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionRestoreFileBeginEventDataFFI From(
        _LoreRevisionRestoreFileBeginEventData* input
    ) => new LoreRevisionRestoreFileBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreRevisionRestoreFileBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionRestoreFileBeginEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionRestoreFileBeginEventData : LoreEvent
{
    public nuint Count { get; set; } = 0;

    public LoreRevisionRestoreFileBeginEventData()
        : base(LoreEventTag.REVISION_RESTORE_FILE_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionRestoreFileEventData
{
    private LoreString path;

    private LoreFileAction action;

    private ulong size;

    private byte is_file;

    private byte is_directory;

    private byte is_module;

    /**
    * <summary>
    * Path of the file.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Action applied to the file.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }

    /**
    * <summary>
    * Size of the file in bytes.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * Flag indicating the entry is a file.
    * </summary>
    */
    public bool IsFile
    {
        get => Convert.ToBoolean(is_file);
    }

    /**
    * <summary>
    * Flag indicating the entry is a directory.
    * </summary>
    */
    public bool IsDirectory
    {
        get => Convert.ToBoolean(is_directory);
    }

    /**
    * <summary>
    * Flag indicating the entry is a module.
    * </summary>
    */
    public bool IsModule
    {
        get => Convert.ToBoolean(is_module);
    }
}

public sealed unsafe class LoreRevisionRestoreFileEventDataFFI : IDisposable
{
    private _LoreRevisionRestoreFileEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionRestoreFileEventDataFFI(_LoreRevisionRestoreFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionRestoreFileEventDataFFI From(
        _LoreRevisionRestoreFileEventData* input
    ) => new LoreRevisionRestoreFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public bool IsFile
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsFile;
        }
    }

    public bool IsDirectory
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsDirectory;
        }
    }

    public bool IsModule
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsModule;
        }
    }

    public LoreRevisionRestoreFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionRestoreFileEventData
        {
            Path = Path,

            Action = Action,

            Size = Size,

            IsFile = IsFile,

            IsDirectory = IsDirectory,

            IsModule = IsModule,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionRestoreFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public ulong Size { get; set; }

    public bool IsFile { get; set; }

    public bool IsDirectory { get; set; }

    public bool IsModule { get; set; }

    public LoreRevisionRestoreFileEventData()
        : base(LoreEventTag.REVISION_RESTORE_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionRestoreFileEndEventData
{
    private nuint count;

    /**
    * <summary>
    * Number of files processed.
    * </summary>
    */
    public nuint Count
    {
        get => count;
    }
}

public sealed unsafe class LoreRevisionRestoreFileEndEventDataFFI : IDisposable
{
    private _LoreRevisionRestoreFileEndEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionRestoreFileEndEventDataFFI(_LoreRevisionRestoreFileEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionRestoreFileEndEventDataFFI From(
        _LoreRevisionRestoreFileEndEventData* input
    ) => new LoreRevisionRestoreFileEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreRevisionRestoreFileEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionRestoreFileEndEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionRestoreFileEndEventData : LoreEvent
{
    public nuint Count { get; set; } = 0;

    public LoreRevisionRestoreFileEndEventData()
        : base(LoreEventTag.REVISION_RESTORE_FILE_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionRestoreFragmentBeginEventData
{
    private ulong fragments;

    /**
    * <summary>
    * Number of fragments to transfer.
    * </summary>
    */
    public ulong Fragments
    {
        get => fragments;
    }
}

public sealed unsafe class LoreRevisionRestoreFragmentBeginEventDataFFI : IDisposable
{
    private _LoreRevisionRestoreFragmentBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionRestoreFragmentBeginEventDataFFI(
        _LoreRevisionRestoreFragmentBeginEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionRestoreFragmentBeginEventDataFFI From(
        _LoreRevisionRestoreFragmentBeginEventData* input
    ) => new LoreRevisionRestoreFragmentBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Fragments
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Fragments;
        }
    }

    public LoreRevisionRestoreFragmentBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionRestoreFragmentBeginEventData { Fragments = Fragments };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionRestoreFragmentBeginEventData : LoreEvent
{
    public ulong Fragments { get; set; }

    public LoreRevisionRestoreFragmentBeginEventData()
        : base(LoreEventTag.REVISION_RESTORE_FRAGMENT_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionRestoreFragmentProgressEventData
{
    private ulong complete;

    private ulong count;

    /**
    * <summary>
    * Number of fragments completed.
    * </summary>
    */
    public ulong Complete
    {
        get => complete;
    }

    /**
    * <summary>
    * Total number of fragments.
    * </summary>
    */
    public ulong Count
    {
        get => count;
    }
}

public sealed unsafe class LoreRevisionRestoreFragmentProgressEventDataFFI : IDisposable
{
    private _LoreRevisionRestoreFragmentProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionRestoreFragmentProgressEventDataFFI(
        _LoreRevisionRestoreFragmentProgressEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionRestoreFragmentProgressEventDataFFI From(
        _LoreRevisionRestoreFragmentProgressEventData* input
    ) => new LoreRevisionRestoreFragmentProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Complete
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Complete;
        }
    }

    public ulong Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreRevisionRestoreFragmentProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionRestoreFragmentProgressEventData
        {
            Complete = Complete,

            Count = Count,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionRestoreFragmentProgressEventData : LoreEvent
{
    public ulong Complete { get; set; }

    public ulong Count { get; set; }

    public LoreRevisionRestoreFragmentProgressEventData()
        : base(LoreEventTag.REVISION_RESTORE_FRAGMENT_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionRestoreFragmentEndEventData
{
    private ulong fragments;

    /**
    * <summary>
    * Number of fragments transferred.
    * </summary>
    */
    public ulong Fragments
    {
        get => fragments;
    }
}

public sealed unsafe class LoreRevisionRestoreFragmentEndEventDataFFI : IDisposable
{
    private _LoreRevisionRestoreFragmentEndEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionRestoreFragmentEndEventDataFFI(
        _LoreRevisionRestoreFragmentEndEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionRestoreFragmentEndEventDataFFI From(
        _LoreRevisionRestoreFragmentEndEventData* input
    ) => new LoreRevisionRestoreFragmentEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Fragments
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Fragments;
        }
    }

    public LoreRevisionRestoreFragmentEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionRestoreFragmentEndEventData { Fragments = Fragments };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionRestoreFragmentEndEventData : LoreEvent
{
    public ulong Fragments { get; set; }

    public LoreRevisionRestoreFragmentEndEventData()
        : base(LoreEventTag.REVISION_RESTORE_FRAGMENT_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionRestoreRevisionEventData
{
    private LoreHash revision;

    private ulong revision_number;

    /**
    * <summary>
    * Resulting revision hash signature.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Resulting revision number.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }
}

public sealed unsafe class LoreRevisionRestoreRevisionEventDataFFI : IDisposable
{
    private _LoreRevisionRestoreRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionRestoreRevisionEventDataFFI(_LoreRevisionRestoreRevisionEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionRestoreRevisionEventDataFFI From(
        _LoreRevisionRestoreRevisionEventData* input
    ) => new LoreRevisionRestoreRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public LoreRevisionRestoreRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionRestoreRevisionEventData
        {
            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionRestoreRevisionEventData : LoreEvent
{
    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public LoreRevisionRestoreRevisionEventData()
        : base(LoreEventTag.REVISION_RESTORE_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionRestoreSyncBeginEventData
{
    private nuint count;

    /**
    * <summary>
    * Number of changes to apply.
    * </summary>
    */
    public nuint Count
    {
        get => count;
    }
}

public sealed unsafe class LoreRevisionRestoreSyncBeginEventDataFFI : IDisposable
{
    private _LoreRevisionRestoreSyncBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionRestoreSyncBeginEventDataFFI(_LoreRevisionRestoreSyncBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionRestoreSyncBeginEventDataFFI From(
        _LoreRevisionRestoreSyncBeginEventData* input
    ) => new LoreRevisionRestoreSyncBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreRevisionRestoreSyncBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionRestoreSyncBeginEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionRestoreSyncBeginEventData : LoreEvent
{
    public nuint Count { get; set; } = 0;

    public LoreRevisionRestoreSyncBeginEventData()
        : base(LoreEventTag.REVISION_RESTORE_SYNC_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionRestoreSyncEndEventData
{
    private nuint count;

    /**
    * <summary>
    * Number of changes applied.
    * </summary>
    */
    public nuint Count
    {
        get => count;
    }
}

public sealed unsafe class LoreRevisionRestoreSyncEndEventDataFFI : IDisposable
{
    private _LoreRevisionRestoreSyncEndEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionRestoreSyncEndEventDataFFI(_LoreRevisionRestoreSyncEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionRestoreSyncEndEventDataFFI From(
        _LoreRevisionRestoreSyncEndEventData* input
    ) => new LoreRevisionRestoreSyncEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public nuint Count
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Count;
        }
    }

    public LoreRevisionRestoreSyncEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionRestoreSyncEndEventData { Count = Count };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionRestoreSyncEndEventData : LoreEvent
{
    public nuint Count { get; set; } = 0;

    public LoreRevisionRestoreSyncEndEventData()
        : base(LoreEventTag.REVISION_RESTORE_SYNC_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionResolveEventData
{
    private LoreRepositoryId repository;

    private LoreBranchId branch;

    private LoreString revision;

    private ulong revision_number;

    private byte remote;

    private byte local;

    /**
    * <summary>
    * Repository identifier in which repository
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Identifier of the branch on which resolution is being done
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * If set to non-empty, the partial hash being resolved
    * </summary>
    */
    public string Revision
    {
        get => LoreString.ToNative(revision);
    }

    /**
    * <summary>
    * If set to non-zero, the revision number being resolved
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }

    /**
    * <summary>
    * Resolving using remote data
    * </summary>
    */
    public bool Remote
    {
        get => Convert.ToBoolean(remote);
    }

    /**
    * <summary>
    * Resolving using local data
    * </summary>
    */
    public bool Local
    {
        get => Convert.ToBoolean(local);
    }
}

public sealed unsafe class LoreRevisionResolveEventDataFFI : IDisposable
{
    private _LoreRevisionResolveEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionResolveEventDataFFI(_LoreRevisionResolveEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionResolveEventDataFFI From(_LoreRevisionResolveEventData* input) =>
        new LoreRevisionResolveEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public string Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public bool Remote
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Remote;
        }
    }

    public bool Local
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Local;
        }
    }

    public LoreRevisionResolveEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionResolveEventData
        {
            Repository = Repository.Data,

            Branch = Branch.Data,

            Revision = Revision,

            RevisionNumber = RevisionNumber,

            Remote = Remote,

            Local = Local,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionResolveEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public string Revision { get; set; } = string.Empty;

    public ulong RevisionNumber { get; set; }

    public bool Remote { get; set; }

    public bool Local { get; set; }

    public LoreRevisionResolveEventData()
        : base(LoreEventTag.REVISION_RESOLVE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionSyncTargetEventData
{
    private LoreString remote;

    private LoreRepositoryId repository;

    private LoreBranchId branch;

    private LoreString branch_name;

    private LoreHash source_revision;

    private ulong source_revision_number;

    private LoreHash target_revision;

    private ulong target_revision_number;

    private byte is_latest;

    private byte local;

    /**
    * <summary>
    * Remote URL
    * </summary>
    */
    public string Remote
    {
        get => LoreString.ToNative(remote);
    }

    /**
    * <summary>
    * Repository identifier
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Branch identifier (if any)
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Branch name (if any)
    * </summary>
    */
    public string BranchName
    {
        get => LoreString.ToNative(branch_name);
    }

    /**
    * <summary>
    * Current (source) revision identifier
    * </summary>
    */
    public LoreHash SourceRevision
    {
        get => source_revision;
    }

    /**
    * <summary>
    * Current (source) revision number
    * </summary>
    */
    public ulong SourceRevisionNumber
    {
        get => source_revision_number;
    }

    /**
    * <summary>
    * Target revision identifier
    * </summary>
    */
    public LoreHash TargetRevision
    {
        get => target_revision;
    }

    /**
    * <summary>
    * Target revision number
    * </summary>
    */
    public ulong TargetRevisionNumber
    {
        get => target_revision_number;
    }

    /**
    * <summary>
    * Flag indicating revision is the latest revision of the branch
    * </summary>
    */
    public bool IsLatest
    {
        get => Convert.ToBoolean(is_latest);
    }

    /**
    * <summary>
    * Flag indicating revision was from local revision history, not remote
    * </summary>
    */
    public bool Local
    {
        get => Convert.ToBoolean(local);
    }
}

public sealed unsafe class LoreRevisionSyncTargetEventDataFFI : IDisposable
{
    private _LoreRevisionSyncTargetEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionSyncTargetEventDataFFI(_LoreRevisionSyncTargetEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionSyncTargetEventDataFFI From(
        _LoreRevisionSyncTargetEventData* input
    ) => new LoreRevisionSyncTargetEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Remote
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Remote;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public string BranchName
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->BranchName;
        }
    }

    public LoreHash SourceRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourceRevision;
        }
    }

    public ulong SourceRevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourceRevisionNumber;
        }
    }

    public LoreHash TargetRevision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetRevision;
        }
    }

    public ulong TargetRevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetRevisionNumber;
        }
    }

    public bool IsLatest
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->IsLatest;
        }
    }

    public bool Local
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Local;
        }
    }

    public LoreRevisionSyncTargetEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionSyncTargetEventData
        {
            Remote = Remote,

            Repository = Repository.Data,

            Branch = Branch.Data,

            BranchName = BranchName,

            SourceRevision = SourceRevision.Data,

            SourceRevisionNumber = SourceRevisionNumber,

            TargetRevision = TargetRevision.Data,

            TargetRevisionNumber = TargetRevisionNumber,

            IsLatest = IsLatest,

            Local = Local,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionSyncTargetEventData : LoreEvent
{
    public string Remote { get; set; } = string.Empty;

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public string BranchName { get; set; } = string.Empty;

    public byte[] SourceRevision { get; set; } = Array.Empty<byte>();

    public ulong SourceRevisionNumber { get; set; }

    public byte[] TargetRevision { get; set; } = Array.Empty<byte>();

    public ulong TargetRevisionNumber { get; set; }

    public bool IsLatest { get; set; }

    public bool Local { get; set; }

    public LoreRevisionSyncTargetEventData()
        : base(LoreEventTag.REVISION_SYNC_TARGET) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionSyncFileEventData
{
    private LoreString path;

    private ulong size;

    private LoreFileAction action;

    private byte flag_file;

    /**
    * <summary>
    * Path of the file relative to the repository root.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Size of the file in bytes.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * Action applied to the file.
    * </summary>
    */
    public LoreFileAction Action
    {
        get => action;
    }

    /**
    * <summary>
    * Flag indicating the entry is a file rather than a directory.
    * </summary>
    */
    public bool FlagFile
    {
        get => Convert.ToBoolean(flag_file);
    }
}

public sealed unsafe class LoreRevisionSyncFileEventDataFFI : IDisposable
{
    private _LoreRevisionSyncFileEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionSyncFileEventDataFFI(_LoreRevisionSyncFileEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionSyncFileEventDataFFI From(_LoreRevisionSyncFileEventData* input) =>
        new LoreRevisionSyncFileEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public LoreFileAction Action
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Action;
        }
    }

    public bool FlagFile
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagFile;
        }
    }

    public LoreRevisionSyncFileEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionSyncFileEventData
        {
            Path = Path,

            Size = Size,

            Action = Action,

            FlagFile = FlagFile,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionSyncFileEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public ulong Size { get; set; }

    public LoreFileAction Action { get; set; } = LoreFileAction.KEEP;

    public bool FlagFile { get; set; }

    public LoreRevisionSyncFileEventData()
        : base(LoreEventTag.REVISION_SYNC_FILE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionSyncRevisionEventData
{
    private LoreBranchId branch;

    private LoreHash revision;

    private ulong revision_number;

    private byte flag_merge;

    private byte flag_conflict;

    /**
    * <summary>
    * Branch (if any)
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Resulting revision hash signature
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Resulting revision number, or 0 if sync resulted in a merge
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }

    /**
    * <summary>
    * Sync resulted in a staged merge revision
    * </summary>
    */
    public bool FlagMerge
    {
        get => Convert.ToBoolean(flag_merge);
    }

    /**
    * <summary>
    * Sync resulted in a staged merged revision with conflicts
    * </summary>
    */
    public bool FlagConflict
    {
        get => Convert.ToBoolean(flag_conflict);
    }
}

public sealed unsafe class LoreRevisionSyncRevisionEventDataFFI : IDisposable
{
    private _LoreRevisionSyncRevisionEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionSyncRevisionEventDataFFI(_LoreRevisionSyncRevisionEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionSyncRevisionEventDataFFI From(
        _LoreRevisionSyncRevisionEventData* input
    ) => new LoreRevisionSyncRevisionEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public bool FlagMerge
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagMerge;
        }
    }

    public bool FlagConflict
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FlagConflict;
        }
    }

    public LoreRevisionSyncRevisionEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionSyncRevisionEventData
        {
            Branch = Branch.Data,

            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,

            FlagMerge = FlagMerge,

            FlagConflict = FlagConflict,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionSyncRevisionEventData : LoreEvent
{
    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public bool FlagMerge { get; set; }

    public bool FlagConflict { get; set; }

    public LoreRevisionSyncRevisionEventData()
        : base(LoreEventTag.REVISION_SYNC_REVISION) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionBisectEventData
{
    private ulong start_revision_number;

    private ulong target_revision_number;

    private ulong end_revision_number;

    private byte done;

    /**
    * <summary>
    * Revision number at the start of the search range.
    * </summary>
    */
    public ulong StartRevisionNumber
    {
        get => start_revision_number;
    }

    /**
    * <summary>
    * Revision number selected to test next.
    * </summary>
    */
    public ulong TargetRevisionNumber
    {
        get => target_revision_number;
    }

    /**
    * <summary>
    * Revision number at the end of the search range.
    * </summary>
    */
    public ulong EndRevisionNumber
    {
        get => end_revision_number;
    }

    /**
    * <summary>
    * Flag indicating the search has finished.
    * </summary>
    */
    public bool Done
    {
        get => Convert.ToBoolean(done);
    }
}

public sealed unsafe class LoreRevisionBisectEventDataFFI : IDisposable
{
    private _LoreRevisionBisectEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionBisectEventDataFFI(_LoreRevisionBisectEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionBisectEventDataFFI From(_LoreRevisionBisectEventData* input) =>
        new LoreRevisionBisectEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong StartRevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->StartRevisionNumber;
        }
    }

    public ulong TargetRevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetRevisionNumber;
        }
    }

    public ulong EndRevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->EndRevisionNumber;
        }
    }

    public bool Done
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Done;
        }
    }

    public LoreRevisionBisectEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionBisectEventData
        {
            StartRevisionNumber = StartRevisionNumber,

            TargetRevisionNumber = TargetRevisionNumber,

            EndRevisionNumber = EndRevisionNumber,

            Done = Done,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionBisectEventData : LoreEvent
{
    public ulong StartRevisionNumber { get; set; }

    public ulong TargetRevisionNumber { get; set; }

    public ulong EndRevisionNumber { get; set; }

    public bool Done { get; set; }

    public LoreRevisionBisectEventData()
        : base(LoreEventTag.REVISION_BISECT) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreNotificationBranchCreatedEventData
{
    private LoreBranchId branch;

    /**
    * <summary>
    * Identifier of the created branch.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }
}

public sealed unsafe class LoreNotificationBranchCreatedEventDataFFI : IDisposable
{
    private _LoreNotificationBranchCreatedEventData* loreEvent;
    private bool disposed = false;

    private LoreNotificationBranchCreatedEventDataFFI(
        _LoreNotificationBranchCreatedEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreNotificationBranchCreatedEventDataFFI From(
        _LoreNotificationBranchCreatedEventData* input
    ) => new LoreNotificationBranchCreatedEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreNotificationBranchCreatedEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreNotificationBranchCreatedEventData { Branch = Branch.Data };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreNotificationBranchCreatedEventData : LoreEvent
{
    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public LoreNotificationBranchCreatedEventData()
        : base(LoreEventTag.NOTIFICATION_BRANCH_CREATED) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreNotificationBranchDeletedEventData
{
    private LoreBranchId branch;

    /**
    * <summary>
    * Identifier of the deleted branch.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }
}

public sealed unsafe class LoreNotificationBranchDeletedEventDataFFI : IDisposable
{
    private _LoreNotificationBranchDeletedEventData* loreEvent;
    private bool disposed = false;

    private LoreNotificationBranchDeletedEventDataFFI(
        _LoreNotificationBranchDeletedEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreNotificationBranchDeletedEventDataFFI From(
        _LoreNotificationBranchDeletedEventData* input
    ) => new LoreNotificationBranchDeletedEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public LoreNotificationBranchDeletedEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreNotificationBranchDeletedEventData { Branch = Branch.Data };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreNotificationBranchDeletedEventData : LoreEvent
{
    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public LoreNotificationBranchDeletedEventData()
        : base(LoreEventTag.NOTIFICATION_BRANCH_DELETED) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreNotificationBranchPushedEventData
{
    private LoreHash revision;

    private ulong revision_number;

    private LoreBranchId branch;

    private LoreString user_id;

    /**
    * <summary>
    * Hash of the pushed revision.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * Sequence number of the pushed revision.
    * </summary>
    */
    public ulong RevisionNumber
    {
        get => revision_number;
    }

    /**
    * <summary>
    * Identifier of the branch that received the revision.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Identifier of the user that pushed the revision.
    * </summary>
    */
    public string UserId
    {
        get => LoreString.ToNative(user_id);
    }
}

public sealed unsafe class LoreNotificationBranchPushedEventDataFFI : IDisposable
{
    private _LoreNotificationBranchPushedEventData* loreEvent;
    private bool disposed = false;

    private LoreNotificationBranchPushedEventDataFFI(_LoreNotificationBranchPushedEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreNotificationBranchPushedEventDataFFI From(
        _LoreNotificationBranchPushedEventData* input
    ) => new LoreNotificationBranchPushedEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public ulong RevisionNumber
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionNumber;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public string UserId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->UserId;
        }
    }

    public LoreNotificationBranchPushedEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreNotificationBranchPushedEventData
        {
            Revision = Revision.Data,

            RevisionNumber = RevisionNumber,

            Branch = Branch.Data,

            UserId = UserId,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreNotificationBranchPushedEventData : LoreEvent
{
    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public ulong RevisionNumber { get; set; }

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public string UserId { get; set; } = string.Empty;

    public LoreNotificationBranchPushedEventData()
        : base(LoreEventTag.NOTIFICATION_BRANCH_PUSHED) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreNotificationResourceLockedEventData
{
    private LoreString user_id;

    private LoreBranchId branch;

    private LoreStringArray paths;

    /**
    * <summary>
    * Identifier of the user that locked the resources.
    * </summary>
    */
    public string UserId
    {
        get => LoreString.ToNative(user_id);
    }

    /**
    * <summary>
    * Identifier of the branch the resources belong to.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Paths of the locked resources.
    * </summary>
    */
    public string[] Paths
    {
        get => LoreStringArray.ToNative(paths);
    }
}

public sealed unsafe class LoreNotificationResourceLockedEventDataFFI : IDisposable
{
    private _LoreNotificationResourceLockedEventData* loreEvent;
    private bool disposed = false;

    private LoreNotificationResourceLockedEventDataFFI(
        _LoreNotificationResourceLockedEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreNotificationResourceLockedEventDataFFI From(
        _LoreNotificationResourceLockedEventData* input
    ) => new LoreNotificationResourceLockedEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string UserId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->UserId;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public string[] Paths
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Paths;
        }
    }

    public LoreNotificationResourceLockedEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreNotificationResourceLockedEventData
        {
            UserId = UserId,

            Branch = Branch.Data,

            Paths = Paths,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreNotificationResourceLockedEventData : LoreEvent
{
    public string UserId { get; set; } = string.Empty;

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public string[] Paths { get; set; } = Array.Empty<string>();

    public LoreNotificationResourceLockedEventData()
        : base(LoreEventTag.NOTIFICATION_RESOURCE_LOCKED) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreNotificationResourceUnlockedEventData
{
    private LoreString user_id;

    private LoreBranchId branch;

    private LoreStringArray paths;

    /**
    * <summary>
    * Identifier of the user that unlocked the resources.
    * </summary>
    */
    public string UserId
    {
        get => LoreString.ToNative(user_id);
    }

    /**
    * <summary>
    * Identifier of the branch the resources belong to.
    * </summary>
    */
    public LoreBranchId Branch
    {
        get => branch;
    }

    /**
    * <summary>
    * Paths of the unlocked resources.
    * </summary>
    */
    public string[] Paths
    {
        get => LoreStringArray.ToNative(paths);
    }
}

public sealed unsafe class LoreNotificationResourceUnlockedEventDataFFI : IDisposable
{
    private _LoreNotificationResourceUnlockedEventData* loreEvent;
    private bool disposed = false;

    private LoreNotificationResourceUnlockedEventDataFFI(
        _LoreNotificationResourceUnlockedEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreNotificationResourceUnlockedEventDataFFI From(
        _LoreNotificationResourceUnlockedEventData* input
    ) => new LoreNotificationResourceUnlockedEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string UserId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->UserId;
        }
    }

    public LoreBranchId Branch
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Branch;
        }
    }

    public string[] Paths
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Paths;
        }
    }

    public LoreNotificationResourceUnlockedEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreNotificationResourceUnlockedEventData
        {
            UserId = UserId,

            Branch = Branch.Data,

            Paths = Paths,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreNotificationResourceUnlockedEventData : LoreEvent
{
    public string UserId { get; set; } = string.Empty;

    public byte[] Branch { get; set; } = Array.Empty<byte>();

    public string[] Paths { get; set; } = Array.Empty<string>();

    public LoreNotificationResourceUnlockedEventData()
        : base(LoreEventTag.NOTIFICATION_RESOURCE_UNLOCKED) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreNotificationSubscribedEventData
{
    private LoreRepositoryId repository;

    /**
    * <summary>
    * Identifier of the subscribed repository.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }
}

public sealed unsafe class LoreNotificationSubscribedEventDataFFI : IDisposable
{
    private _LoreNotificationSubscribedEventData* loreEvent;
    private bool disposed = false;

    private LoreNotificationSubscribedEventDataFFI(_LoreNotificationSubscribedEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreNotificationSubscribedEventDataFFI From(
        _LoreNotificationSubscribedEventData* input
    ) => new LoreNotificationSubscribedEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreNotificationSubscribedEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreNotificationSubscribedEventData { Repository = Repository.Data };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreNotificationSubscribedEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public LoreNotificationSubscribedEventData()
        : base(LoreEventTag.NOTIFICATION_SUBSCRIBED) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreNotificationUnsubscribedEventData
{
    private LoreRepositoryId repository;

    /**
    * <summary>
    * Identifier of the unsubscribed repository.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }
}

public sealed unsafe class LoreNotificationUnsubscribedEventDataFFI : IDisposable
{
    private _LoreNotificationUnsubscribedEventData* loreEvent;
    private bool disposed = false;

    private LoreNotificationUnsubscribedEventDataFFI(_LoreNotificationUnsubscribedEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreNotificationUnsubscribedEventDataFFI From(
        _LoreNotificationUnsubscribedEventData* input
    ) => new LoreNotificationUnsubscribedEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreNotificationUnsubscribedEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreNotificationUnsubscribedEventData { Repository = Repository.Data };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreNotificationUnsubscribedEventData : LoreEvent
{
    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public LoreNotificationUnsubscribedEventData()
        : base(LoreEventTag.NOTIFICATION_UNSUBSCRIBED) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreSharedStoreCreateEventData
{
    private LoreString path;

    /**
    * <summary>
    * Filesystem path of the created shared store.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }
}

public sealed unsafe class LoreSharedStoreCreateEventDataFFI : IDisposable
{
    private _LoreSharedStoreCreateEventData* loreEvent;
    private bool disposed = false;

    private LoreSharedStoreCreateEventDataFFI(_LoreSharedStoreCreateEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreSharedStoreCreateEventDataFFI From(
        _LoreSharedStoreCreateEventData* input
    ) => new LoreSharedStoreCreateEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreSharedStoreCreateEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreSharedStoreCreateEventData { Path = Path };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreSharedStoreCreateEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public LoreSharedStoreCreateEventData()
        : base(LoreEventTag.SHARED_STORE_CREATE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreSharedStoreInfoEventData
{
    private byte use_automatically;

    private LoreStringArray remote_urls;

    private LoreStringArray paths;

    private LoreUint8Array exists;

    /**
    * <summary>
    * Nonzero when a shared store is used automatically for the repository.
    * </summary>
    */
    public bool UseAutomatically
    {
        get => Convert.ToBoolean(use_automatically);
    }

    /**
    * <summary>
    * Remote URLs of the shared stores.
    * </summary>
    */
    public string[] RemoteUrls
    {
        get => LoreStringArray.ToNative(remote_urls);
    }

    /**
    * <summary>
    * Filesystem paths of the shared stores.
    * </summary>
    */
    public string[] Paths
    {
        get => LoreStringArray.ToNative(paths);
    }

    /**
    * <summary>
    * Per-store flag, nonzero when the store exists on disk.
    * </summary>
    */
    public bool[] Exists
    {
        get => LoreUint8Array.ToNative(exists);
    }
}

public sealed unsafe class LoreSharedStoreInfoEventDataFFI : IDisposable
{
    private _LoreSharedStoreInfoEventData* loreEvent;
    private bool disposed = false;

    private LoreSharedStoreInfoEventDataFFI(_LoreSharedStoreInfoEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreSharedStoreInfoEventDataFFI From(_LoreSharedStoreInfoEventData* input) =>
        new LoreSharedStoreInfoEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public bool UseAutomatically
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->UseAutomatically;
        }
    }

    public string[] RemoteUrls
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteUrls;
        }
    }

    public string[] Paths
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Paths;
        }
    }

    public bool[] Exists
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Exists;
        }
    }

    public LoreSharedStoreInfoEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreSharedStoreInfoEventData
        {
            UseAutomatically = UseAutomatically,

            RemoteUrls = RemoteUrls,

            Paths = Paths,

            Exists = Exists,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreSharedStoreInfoEventData : LoreEvent
{
    public bool UseAutomatically { get; set; }

    public string[] RemoteUrls { get; set; } = Array.Empty<string>();

    public string[] Paths { get; set; } = Array.Empty<string>();

    public bool[] Exists { get; set; } = Array.Empty<bool>();

    public LoreSharedStoreInfoEventData()
        : base(LoreEventTag.SHARED_STORE_INFO) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreLinkStagedEntryEventData
{
    private LoreString path;

    private LoreRepositoryId repository;

    private ulong staged_file_count;

    /**
    * <summary>
    * Path of the link within the parent repository.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * Identifier of the repository the link points to.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Number of staged files inside the link.
    * </summary>
    */
    public ulong StagedFileCount
    {
        get => staged_file_count;
    }
}

public sealed unsafe class LoreLinkStagedEntryEventDataFFI : IDisposable
{
    private _LoreLinkStagedEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreLinkStagedEntryEventDataFFI(_LoreLinkStagedEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreLinkStagedEntryEventDataFFI From(_LoreLinkStagedEntryEventData* input) =>
        new LoreLinkStagedEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public ulong StagedFileCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->StagedFileCount;
        }
    }

    public LoreLinkStagedEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreLinkStagedEntryEventData
        {
            Path = Path,

            Repository = Repository.Data,

            StagedFileCount = StagedFileCount,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreLinkStagedEntryEventData : LoreEvent
{
    public string Path { get; set; } = string.Empty;

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public ulong StagedFileCount { get; set; }

    public LoreLinkStagedEntryEventData()
        : base(LoreEventTag.LINK_STAGED_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageOpenedEventData
{
    private ulong handle_id;

    /**
    * <summary>
    * Handle id for the opened store.
    * </summary>
    */
    public ulong HandleId
    {
        get => handle_id;
    }
}

public sealed unsafe class LoreStorageOpenedEventDataFFI : IDisposable
{
    private _LoreStorageOpenedEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageOpenedEventDataFFI(_LoreStorageOpenedEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreStorageOpenedEventDataFFI From(_LoreStorageOpenedEventData* input) =>
        new LoreStorageOpenedEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong HandleId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->HandleId;
        }
    }

    public LoreStorageOpenedEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageOpenedEventData { HandleId = HandleId };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageOpenedEventData : LoreEvent
{
    public ulong HandleId { get; set; }

    public LoreStorageOpenedEventData()
        : base(LoreEventTag.STORAGE_OPENED) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStoragePutItemCompleteEventData
{
    private ulong id;

    private LoreAddress address;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The computed content address of the stored item.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * The outcome for the item.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreStoragePutItemCompleteEventDataFFI : IDisposable
{
    private _LoreStoragePutItemCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreStoragePutItemCompleteEventDataFFI(_LoreStoragePutItemCompleteEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreStoragePutItemCompleteEventDataFFI From(
        _LoreStoragePutItemCompleteEventData* input
    ) => new LoreStoragePutItemCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreStoragePutItemCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStoragePutItemCompleteEventData
        {
            Id = Id,

            Address = Address.Clone(),

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStoragePutItemCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreAddress Address { get; set; } = new();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreStoragePutItemCompleteEventData()
        : base(LoreEventTag.STORAGE_PUT_ITEM_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageGetHeaderEventData
{
    private ulong id;

    private LoreAddress address;

    private ulong size_content;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The content address of the item.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * The total reassembled content size in bytes.
    * </summary>
    */
    public ulong SizeContent
    {
        get => size_content;
    }
}

public sealed unsafe class LoreStorageGetHeaderEventDataFFI : IDisposable
{
    private _LoreStorageGetHeaderEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageGetHeaderEventDataFFI(_LoreStorageGetHeaderEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreStorageGetHeaderEventDataFFI From(_LoreStorageGetHeaderEventData* input) =>
        new LoreStorageGetHeaderEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public ulong SizeContent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SizeContent;
        }
    }

    public LoreStorageGetHeaderEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageGetHeaderEventData
        {
            Id = Id,

            Address = Address.Clone(),

            SizeContent = SizeContent,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageGetHeaderEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreAddress Address { get; set; } = new();

    public ulong SizeContent { get; set; }

    public LoreStorageGetHeaderEventData()
        : base(LoreEventTag.STORAGE_GET_HEADER) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageGetDataEventData
{
    private ulong id;

    private LoreAddress address;

    private ulong offset;

    private LoreBytes bytes;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The content address of the item.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * The byte offset of this payload within the item's content.
    * </summary>
    */
    public ulong Offset
    {
        get => offset;
    }

    /**
    * <summary>
    * The payload bytes for this part of the item.
    * </summary>
    */
    public byte[] Bytes
    {
        get => LoreBytes.ToNative(bytes);
    }
}

public sealed unsafe class LoreStorageGetDataEventDataFFI : IDisposable
{
    private _LoreStorageGetDataEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageGetDataEventDataFFI(_LoreStorageGetDataEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreStorageGetDataEventDataFFI From(_LoreStorageGetDataEventData* input) =>
        new LoreStorageGetDataEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public ulong Offset
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Offset;
        }
    }

    public byte[] Bytes
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Bytes;
        }
    }

    public LoreStorageGetDataEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageGetDataEventData
        {
            Id = Id,

            Address = Address.Clone(),

            Offset = Offset,

            Bytes = Bytes,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageGetDataEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreAddress Address { get; set; } = new();

    public ulong Offset { get; set; }

    public byte[] Bytes { get; set; } = Array.Empty<byte>();

    public LoreStorageGetDataEventData()
        : base(LoreEventTag.STORAGE_GET_DATA) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageGetItemCompleteEventData
{
    private ulong id;

    private LoreAddress address;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The content address of the item.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * The outcome for the item.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreStorageGetItemCompleteEventDataFFI : IDisposable
{
    private _LoreStorageGetItemCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageGetItemCompleteEventDataFFI(_LoreStorageGetItemCompleteEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreStorageGetItemCompleteEventDataFFI From(
        _LoreStorageGetItemCompleteEventData* input
    ) => new LoreStorageGetItemCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreStorageGetItemCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageGetItemCompleteEventData
        {
            Id = Id,

            Address = Address.Clone(),

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageGetItemCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreAddress Address { get; set; } = new();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreStorageGetItemCompleteEventData()
        : base(LoreEventTag.STORAGE_GET_ITEM_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageGetMetadataItemCompleteEventData
{
    private ulong id;

    private LoreAddress address;

    private LoreFragment fragment;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The content address of the item.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * The metadata fragment for the item.
    * </summary>
    */
    public LoreFragment Fragment
    {
        get => fragment;
    }

    /**
    * <summary>
    * The outcome for the item.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreStorageGetMetadataItemCompleteEventDataFFI : IDisposable
{
    private _LoreStorageGetMetadataItemCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageGetMetadataItemCompleteEventDataFFI(
        _LoreStorageGetMetadataItemCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreStorageGetMetadataItemCompleteEventDataFFI From(
        _LoreStorageGetMetadataItemCompleteEventData* input
    ) => new LoreStorageGetMetadataItemCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public LoreFragment Fragment
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Fragment;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreStorageGetMetadataItemCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageGetMetadataItemCompleteEventData
        {
            Id = Id,

            Address = Address.Clone(),

            Fragment = Fragment.Clone(),

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageGetMetadataItemCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreAddress Address { get; set; } = new();

    public LoreFragment Fragment { get; set; } = new();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreStorageGetMetadataItemCompleteEventData()
        : base(LoreEventTag.STORAGE_GET_METADATA_ITEM_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageCopyItemCompleteEventData
{
    private ulong id;

    private LorePartition source_partition;

    private LorePartition target_partition;

    private LoreAddress source_address;

    private LoreContext target_context;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The partition the item was copied from.
    * </summary>
    */
    public LorePartition SourcePartition
    {
        get => source_partition;
    }

    /**
    * <summary>
    * The partition the item was copied to.
    * </summary>
    */
    public LorePartition TargetPartition
    {
        get => target_partition;
    }

    /**
    * <summary>
    * The address of the item in the source.
    * </summary>
    */
    public LoreAddress SourceAddress
    {
        get => source_address;
    }

    /**
    * <summary>
    * The context of the item in the target.
    * </summary>
    */
    public LoreContext TargetContext
    {
        get => target_context;
    }

    /**
    * <summary>
    * The outcome for the item.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreStorageCopyItemCompleteEventDataFFI : IDisposable
{
    private _LoreStorageCopyItemCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageCopyItemCompleteEventDataFFI(_LoreStorageCopyItemCompleteEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreStorageCopyItemCompleteEventDataFFI From(
        _LoreStorageCopyItemCompleteEventData* input
    ) => new LoreStorageCopyItemCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LorePartition SourcePartition
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourcePartition;
        }
    }

    public LorePartition TargetPartition
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetPartition;
        }
    }

    public LoreAddress SourceAddress
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->SourceAddress;
        }
    }

    public LoreContext TargetContext
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetContext;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreStorageCopyItemCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageCopyItemCompleteEventData
        {
            Id = Id,

            SourcePartition = SourcePartition.Data,

            TargetPartition = TargetPartition.Data,

            SourceAddress = SourceAddress.Clone(),

            TargetContext = TargetContext.Data,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageCopyItemCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public byte[] SourcePartition { get; set; } = Array.Empty<byte>();

    public byte[] TargetPartition { get; set; } = Array.Empty<byte>();

    public LoreAddress SourceAddress { get; set; } = new();

    public byte[] TargetContext { get; set; } = Array.Empty<byte>();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreStorageCopyItemCompleteEventData()
        : base(LoreEventTag.STORAGE_COPY_ITEM_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageObliterateItemCompleteEventData
{
    private ulong id;

    private LoreAddress address;

    private byte local_success;

    private byte remote_success;

    private byte local_skipped;

    private byte remote_skipped;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The content address of the item.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * 1 when the local side completed without error.
    * </summary>
    */
    public bool LocalSuccess
    {
        get => Convert.ToBoolean(local_success);
    }

    /**
    * <summary>
    * 1 when the remote side completed without error.
    * </summary>
    */
    public bool RemoteSuccess
    {
        get => Convert.ToBoolean(remote_success);
    }

    /**
    * <summary>
    * 1 when the local side was skipped.
    * </summary>
    */
    public bool LocalSkipped
    {
        get => Convert.ToBoolean(local_skipped);
    }

    /**
    * <summary>
    * 1 when the remote side was skipped.
    * </summary>
    */
    public bool RemoteSkipped
    {
        get => Convert.ToBoolean(remote_skipped);
    }

    /**
    * <summary>
    * The outcome for the item.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreStorageObliterateItemCompleteEventDataFFI : IDisposable
{
    private _LoreStorageObliterateItemCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageObliterateItemCompleteEventDataFFI(
        _LoreStorageObliterateItemCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreStorageObliterateItemCompleteEventDataFFI From(
        _LoreStorageObliterateItemCompleteEventData* input
    ) => new LoreStorageObliterateItemCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public bool LocalSuccess
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LocalSuccess;
        }
    }

    public bool RemoteSuccess
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteSuccess;
        }
    }

    public bool LocalSkipped
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->LocalSkipped;
        }
    }

    public bool RemoteSkipped
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RemoteSkipped;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreStorageObliterateItemCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageObliterateItemCompleteEventData
        {
            Id = Id,

            Address = Address.Clone(),

            LocalSuccess = LocalSuccess,

            RemoteSuccess = RemoteSuccess,

            LocalSkipped = LocalSkipped,

            RemoteSkipped = RemoteSkipped,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageObliterateItemCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreAddress Address { get; set; } = new();

    public bool LocalSuccess { get; set; }

    public bool RemoteSuccess { get; set; }

    public bool LocalSkipped { get; set; }

    public bool RemoteSkipped { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreStorageObliterateItemCompleteEventData()
        : base(LoreEventTag.STORAGE_OBLITERATE_ITEM_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageUploadItemCompleteEventData
{
    private ulong id;

    private LoreAddress address;

    private byte already_durable;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The content address of the item.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * 1 when the item was already durable and no upload was performed.
    * </summary>
    */
    public bool AlreadyDurable
    {
        get => Convert.ToBoolean(already_durable);
    }

    /**
    * <summary>
    * The outcome for the item.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreStorageUploadItemCompleteEventDataFFI : IDisposable
{
    private _LoreStorageUploadItemCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageUploadItemCompleteEventDataFFI(
        _LoreStorageUploadItemCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreStorageUploadItemCompleteEventDataFFI From(
        _LoreStorageUploadItemCompleteEventData* input
    ) => new LoreStorageUploadItemCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public bool AlreadyDurable
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->AlreadyDurable;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreStorageUploadItemCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageUploadItemCompleteEventData
        {
            Id = Id,

            Address = Address.Clone(),

            AlreadyDurable = AlreadyDurable,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageUploadItemCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreAddress Address { get; set; } = new();

    public bool AlreadyDurable { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreStorageUploadItemCompleteEventData()
        : base(LoreEventTag.STORAGE_UPLOAD_ITEM_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeLoadedEventData
{
    private ulong handle_id;

    /**
    * <summary>
    * Registry id for the loaded revision tree.
    * </summary>
    */
    public ulong HandleId
    {
        get => handle_id;
    }
}

public sealed unsafe class LoreRevisionTreeLoadedEventDataFFI : IDisposable
{
    private _LoreRevisionTreeLoadedEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeLoadedEventDataFFI(_LoreRevisionTreeLoadedEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeLoadedEventDataFFI From(
        _LoreRevisionTreeLoadedEventData* input
    ) => new LoreRevisionTreeLoadedEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong HandleId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->HandleId;
        }
    }

    public LoreRevisionTreeLoadedEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeLoadedEventData { HandleId = HandleId };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeLoadedEventData : LoreEvent
{
    public ulong HandleId { get; set; }

    public LoreRevisionTreeLoadedEventData()
        : base(LoreEventTag.REVISION_TREE_LOADED) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeResolvePathCompleteEventData
{
    private ulong id;

    private uint node_id;

    private LoreRepositoryId repository;

    private LoreHash revision;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The resolved node.
    * </summary>
    */
    public uint NodeId
    {
        get => node_id;
    }

    /**
    * <summary>
    * Repository the resolved node belongs to.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Revision the resolved node belongs to.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeResolvePathCompleteEventDataFFI : IDisposable
{
    private _LoreRevisionTreeResolvePathCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeResolvePathCompleteEventDataFFI(
        _LoreRevisionTreeResolvePathCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeResolvePathCompleteEventDataFFI From(
        _LoreRevisionTreeResolvePathCompleteEventData* input
    ) => new LoreRevisionTreeResolvePathCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public uint NodeId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NodeId;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeResolvePathCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeResolvePathCompleteEventData
        {
            Id = Id,

            NodeId = NodeId,

            Repository = Repository.Data,

            Revision = Revision.Data,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeResolvePathCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public uint NodeId { get; set; }

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeResolvePathCompleteEventData()
        : base(LoreEventTag.REVISION_TREE_RESOLVE_PATH_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeChildEventData
{
    private ulong id;

    private uint node_id;

    private LoreString name;

    private uint parent_id;

    private uint kind;

    private short mode;

    private ulong size;

    private LoreAddress address;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The child node.
    * </summary>
    */
    public uint NodeId
    {
        get => node_id;
    }

    /**
    * <summary>
    * The name of the child node.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * The parent node.
    * </summary>
    */
    public uint ParentId
    {
        get => parent_id;
    }

    /**
    * <summary>
    * The kind of node.
    * </summary>
    */
    public uint Kind
    {
        get => kind;
    }

    /**
    * <summary>
    * The file mode bits.
    * </summary>
    */
    public short Mode
    {
        get => mode;
    }

    /**
    * <summary>
    * The size of the node's content in bytes.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * The address of the node's content.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeChildEventDataFFI : IDisposable
{
    private _LoreRevisionTreeChildEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeChildEventDataFFI(_LoreRevisionTreeChildEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeChildEventDataFFI From(
        _LoreRevisionTreeChildEventData* input
    ) => new LoreRevisionTreeChildEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public uint NodeId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NodeId;
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public uint ParentId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ParentId;
        }
    }

    public uint Kind
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Kind;
        }
    }

    public short Mode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Mode;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeChildEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeChildEventData
        {
            Id = Id,

            NodeId = NodeId,

            Name = Name,

            ParentId = ParentId,

            Kind = Kind,

            Mode = Mode,

            Size = Size,

            Address = Address.Clone(),

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeChildEventData : LoreEvent
{
    public ulong Id { get; set; }

    public uint NodeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public uint ParentId { get; set; }

    public uint Kind { get; set; }

    public short Mode { get; set; }

    public ulong Size { get; set; }

    public LoreAddress Address { get; set; } = new();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeChildEventData()
        : base(LoreEventTag.REVISION_TREE_CHILD) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeNodeInfoEventData
{
    private ulong id;

    private uint node_id;

    private LoreRepositoryId repository;

    private LoreHash revision;

    private LoreString name;

    private uint parent_id;

    private uint kind;

    private short mode;

    private ulong size;

    private LoreAddress address;

    private LoreContext file_id;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The queried node.
    * </summary>
    */
    public uint NodeId
    {
        get => node_id;
    }

    /**
    * <summary>
    * Repository the node belongs to.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Revision the node belongs to.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * The name of the node.
    * </summary>
    */
    public string Name
    {
        get => LoreString.ToNative(name);
    }

    /**
    * <summary>
    * The parent node.
    * </summary>
    */
    public uint ParentId
    {
        get => parent_id;
    }

    /**
    * <summary>
    * The kind of node.
    * </summary>
    */
    public uint Kind
    {
        get => kind;
    }

    /**
    * <summary>
    * The file mode bits.
    * </summary>
    */
    public short Mode
    {
        get => mode;
    }

    /**
    * <summary>
    * The size of the node's content in bytes.
    * </summary>
    */
    public ulong Size
    {
        get => size;
    }

    /**
    * <summary>
    * The address of the node's content.
    * </summary>
    */
    public LoreAddress Address
    {
        get => address;
    }

    /**
    * <summary>
    * The preserved file id of the node.
    * </summary>
    */
    public LoreContext FileId
    {
        get => file_id;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeNodeInfoEventDataFFI : IDisposable
{
    private _LoreRevisionTreeNodeInfoEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeNodeInfoEventDataFFI(_LoreRevisionTreeNodeInfoEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeNodeInfoEventDataFFI From(
        _LoreRevisionTreeNodeInfoEventData* input
    ) => new LoreRevisionTreeNodeInfoEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public uint NodeId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NodeId;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public string Name
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Name;
        }
    }

    public uint ParentId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ParentId;
        }
    }

    public uint Kind
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Kind;
        }
    }

    public short Mode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Mode;
        }
    }

    public ulong Size
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Size;
        }
    }

    public LoreAddress Address
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Address;
        }
    }

    public LoreContext FileId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->FileId;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeNodeInfoEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeNodeInfoEventData
        {
            Id = Id,

            NodeId = NodeId,

            Repository = Repository.Data,

            Revision = Revision.Data,

            Name = Name,

            ParentId = ParentId,

            Kind = Kind,

            Mode = Mode,

            Size = Size,

            Address = Address.Clone(),

            FileId = FileId.Data,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeNodeInfoEventData : LoreEvent
{
    public ulong Id { get; set; }

    public uint NodeId { get; set; }

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public string Name { get; set; } = string.Empty;

    public uint ParentId { get; set; }

    public uint Kind { get; set; }

    public short Mode { get; set; }

    public ulong Size { get; set; }

    public LoreAddress Address { get; set; } = new();

    public byte[] FileId { get; set; } = Array.Empty<byte>();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeNodeInfoEventData()
        : base(LoreEventTag.REVISION_TREE_NODE_INFO) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeNodePathEventData
{
    private ulong id;

    private LoreRepositoryId repository;

    private LoreHash revision;

    private LoreString path;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * Repository the path was reconstructed in.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Revision the path was reconstructed in.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * The reconstructed path from the root to the queried node.
    * </summary>
    */
    public string Path
    {
        get => LoreString.ToNative(path);
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeNodePathEventDataFFI : IDisposable
{
    private _LoreRevisionTreeNodePathEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeNodePathEventDataFFI(_LoreRevisionTreeNodePathEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeNodePathEventDataFFI From(
        _LoreRevisionTreeNodePathEventData* input
    ) => new LoreRevisionTreeNodePathEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public string Path
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Path;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeNodePathEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeNodePathEventData
        {
            Id = Id,

            Repository = Repository.Data,

            Revision = Revision.Data,

            Path = Path,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeNodePathEventData : LoreEvent
{
    public ulong Id { get; set; }

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public string Path { get; set; } = string.Empty;

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeNodePathEventData()
        : base(LoreEventTag.REVISION_TREE_NODE_PATH) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeAddCompleteEventData
{
    private ulong id;

    private uint node_id;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The newly-added node.
    * </summary>
    */
    public uint NodeId
    {
        get => node_id;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeAddCompleteEventDataFFI : IDisposable
{
    private _LoreRevisionTreeAddCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeAddCompleteEventDataFFI(_LoreRevisionTreeAddCompleteEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeAddCompleteEventDataFFI From(
        _LoreRevisionTreeAddCompleteEventData* input
    ) => new LoreRevisionTreeAddCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public uint NodeId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NodeId;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeAddCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeAddCompleteEventData
        {
            Id = Id,

            NodeId = NodeId,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeAddCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public uint NodeId { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeAddCompleteEventData()
        : base(LoreEventTag.REVISION_TREE_ADD_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeDeleteCompleteEventData
{
    private ulong id;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeDeleteCompleteEventDataFFI : IDisposable
{
    private _LoreRevisionTreeDeleteCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeDeleteCompleteEventDataFFI(
        _LoreRevisionTreeDeleteCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeDeleteCompleteEventDataFFI From(
        _LoreRevisionTreeDeleteCompleteEventData* input
    ) => new LoreRevisionTreeDeleteCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeDeleteCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeDeleteCompleteEventData
        {
            Id = Id,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeDeleteCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeDeleteCompleteEventData()
        : base(LoreEventTag.REVISION_TREE_DELETE_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeModifyCompleteEventData
{
    private ulong id;

    private uint node_id;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The modified node.
    * </summary>
    */
    public uint NodeId
    {
        get => node_id;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeModifyCompleteEventDataFFI : IDisposable
{
    private _LoreRevisionTreeModifyCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeModifyCompleteEventDataFFI(
        _LoreRevisionTreeModifyCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeModifyCompleteEventDataFFI From(
        _LoreRevisionTreeModifyCompleteEventData* input
    ) => new LoreRevisionTreeModifyCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public uint NodeId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NodeId;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeModifyCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeModifyCompleteEventData
        {
            Id = Id,

            NodeId = NodeId,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeModifyCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public uint NodeId { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeModifyCompleteEventData()
        : base(LoreEventTag.REVISION_TREE_MODIFY_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeMoveCompleteEventData
{
    private ulong id;

    private uint node_id;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The moved node.
    * </summary>
    */
    public uint NodeId
    {
        get => node_id;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeMoveCompleteEventDataFFI : IDisposable
{
    private _LoreRevisionTreeMoveCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeMoveCompleteEventDataFFI(_LoreRevisionTreeMoveCompleteEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeMoveCompleteEventDataFFI From(
        _LoreRevisionTreeMoveCompleteEventData* input
    ) => new LoreRevisionTreeMoveCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public uint NodeId
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NodeId;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeMoveCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeMoveCompleteEventData
        {
            Id = Id,

            NodeId = NodeId,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeMoveCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public uint NodeId { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeMoveCompleteEventData()
        : base(LoreEventTag.REVISION_TREE_MOVE_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeMetadataSetCompleteEventData
{
    private ulong id;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeMetadataSetCompleteEventDataFFI : IDisposable
{
    private _LoreRevisionTreeMetadataSetCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeMetadataSetCompleteEventDataFFI(
        _LoreRevisionTreeMetadataSetCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeMetadataSetCompleteEventDataFFI From(
        _LoreRevisionTreeMetadataSetCompleteEventData* input
    ) => new LoreRevisionTreeMetadataSetCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeMetadataSetCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeMetadataSetCompleteEventData
        {
            Id = Id,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeMetadataSetCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeMetadataSetCompleteEventData()
        : base(LoreEventTag.REVISION_TREE_METADATA_SET_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeMetadataGetCompleteEventData
{
    private ulong id;

    private LoreString key;

    private LoreMetadata value;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The metadata key.
    * </summary>
    */
    public string Key
    {
        get => LoreString.ToNative(key);
    }

    /**
    * <summary>
    * The metadata value.
    * </summary>
    */
    public LoreMetadata Value
    {
        get => value;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeMetadataGetCompleteEventDataFFI : IDisposable
{
    private _LoreRevisionTreeMetadataGetCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeMetadataGetCompleteEventDataFFI(
        _LoreRevisionTreeMetadataGetCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeMetadataGetCompleteEventDataFFI From(
        _LoreRevisionTreeMetadataGetCompleteEventData* input
    ) => new LoreRevisionTreeMetadataGetCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public string Key
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Key;
        }
    }

    public LoreMetadata Value
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Value;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeMetadataGetCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeMetadataGetCompleteEventData
        {
            Id = Id,

            Key = Key,

            Value = Value.Clone(),

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeMetadataGetCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public string Key { get; set; } = string.Empty;

    public LoreMetadata Value { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeMetadataGetCompleteEventData()
        : base(LoreEventTag.REVISION_TREE_METADATA_GET_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeCommitCompleteEventData
{
    private ulong id;

    private LoreHash revision_hash;

    private LoreHash new_tip_hash;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The newly-committed revision.
    * </summary>
    */
    public LoreHash RevisionHash
    {
        get => revision_hash;
    }

    /**
    * <summary>
    * The observed branch tip when the branch had advanced.
    * </summary>
    */
    public LoreHash NewTipHash
    {
        get => new_tip_hash;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeCommitCompleteEventDataFFI : IDisposable
{
    private _LoreRevisionTreeCommitCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeCommitCompleteEventDataFFI(
        _LoreRevisionTreeCommitCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeCommitCompleteEventDataFFI From(
        _LoreRevisionTreeCommitCompleteEventData* input
    ) => new LoreRevisionTreeCommitCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreHash RevisionHash
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->RevisionHash;
        }
    }

    public LoreHash NewTipHash
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->NewTipHash;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeCommitCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeCommitCompleteEventData
        {
            Id = Id,

            RevisionHash = RevisionHash.Data,

            NewTipHash = NewTipHash.Data,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeCommitCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public byte[] RevisionHash { get; set; } = Array.Empty<byte>();

    public byte[] NewTipHash { get; set; } = Array.Empty<byte>();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeCommitCompleteEventData()
        : base(LoreEventTag.REVISION_TREE_COMMIT_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeCloseCompleteEventData
{
    private ulong id;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeCloseCompleteEventDataFFI : IDisposable
{
    private _LoreRevisionTreeCloseCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeCloseCompleteEventDataFFI(
        _LoreRevisionTreeCloseCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeCloseCompleteEventDataFFI From(
        _LoreRevisionTreeCloseCompleteEventData* input
    ) => new LoreRevisionTreeCloseCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeCloseCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeCloseCompleteEventData
        {
            Id = Id,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeCloseCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeCloseCompleteEventData()
        : base(LoreEventTag.REVISION_TREE_CLOSE_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeListChildrenBeginEventData
{
    private ulong id;

    private LoreRepositoryId repository;

    private LoreHash revision;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * Repository the listed children belong to.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * Revision the listed children belong to.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeListChildrenBeginEventDataFFI : IDisposable
{
    private _LoreRevisionTreeListChildrenBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeListChildrenBeginEventDataFFI(
        _LoreRevisionTreeListChildrenBeginEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeListChildrenBeginEventDataFFI From(
        _LoreRevisionTreeListChildrenBeginEventData* input
    ) => new LoreRevisionTreeListChildrenBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeListChildrenBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeListChildrenBeginEventData
        {
            Id = Id,

            Repository = Repository.Data,

            Revision = Revision.Data,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeListChildrenBeginEventData : LoreEvent
{
    public ulong Id { get; set; }

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeListChildrenBeginEventData()
        : base(LoreEventTag.REVISION_TREE_LIST_CHILDREN_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRevisionTreeInfoEventData
{
    private ulong id;

    private LoreRepositoryId repository;

    private LoreHash revision;

    private LoreHashArray parent;

    private long creation_timestamp;

    private LoreString author_identity;

    private uint metadata_key_count;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the originating call.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * Repository the revision belongs to.
    * </summary>
    */
    public LoreRepositoryId Repository
    {
        get => repository;
    }

    /**
    * <summary>
    * The loaded revision.
    * </summary>
    */
    public LoreHash Revision
    {
        get => revision;
    }

    /**
    * <summary>
    * The parent revision signatures.
    * </summary>
    */
    public byte[][] Parent
    {
        get => LoreHashArray.ToNative(parent);
    }

    /**
    * <summary>
    * The time the revision was created.
    * </summary>
    */
    public long CreationTimestamp
    {
        get => creation_timestamp;
    }

    /**
    * <summary>
    * The identity of the revision's author.
    * </summary>
    */
    public string AuthorIdentity
    {
        get => LoreString.ToNative(author_identity);
    }

    /**
    * <summary>
    * The number of metadata keys on the revision.
    * </summary>
    */
    public uint MetadataKeyCount
    {
        get => metadata_key_count;
    }

    /**
    * <summary>
    * The outcome of the call.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreRevisionTreeInfoEventDataFFI : IDisposable
{
    private _LoreRevisionTreeInfoEventData* loreEvent;
    private bool disposed = false;

    private LoreRevisionTreeInfoEventDataFFI(_LoreRevisionTreeInfoEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreRevisionTreeInfoEventDataFFI From(_LoreRevisionTreeInfoEventData* input) =>
        new LoreRevisionTreeInfoEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreRepositoryId Repository
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Repository;
        }
    }

    public LoreHash Revision
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Revision;
        }
    }

    public byte[][] Parent
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Parent;
        }
    }

    public long CreationTimestamp
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->CreationTimestamp;
        }
    }

    public string AuthorIdentity
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->AuthorIdentity;
        }
    }

    public uint MetadataKeyCount
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->MetadataKeyCount;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreRevisionTreeInfoEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreRevisionTreeInfoEventData
        {
            Id = Id,

            Repository = Repository.Data,

            Revision = Revision.Data,

            Parent = Parent,

            CreationTimestamp = CreationTimestamp,

            AuthorIdentity = AuthorIdentity,

            MetadataKeyCount = MetadataKeyCount,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreRevisionTreeInfoEventData : LoreEvent
{
    public ulong Id { get; set; }

    public byte[] Repository { get; set; } = Array.Empty<byte>();

    public byte[] Revision { get; set; } = Array.Empty<byte>();

    public byte[][] Parent { get; set; } = Array.Empty<byte[]>();

    public long CreationTimestamp { get; set; }

    public string AuthorIdentity { get; set; } = string.Empty;

    public uint MetadataKeyCount { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreRevisionTreeInfoEventData()
        : base(LoreEventTag.REVISION_TREE_INFO) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageMutableLoadItemCompleteEventData
{
    private ulong id;

    private LoreHash value;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The value stored for the key.
    * </summary>
    */
    public LoreHash Value
    {
        get => value;
    }

    /**
    * <summary>
    * The outcome for the item.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreStorageMutableLoadItemCompleteEventDataFFI : IDisposable
{
    private _LoreStorageMutableLoadItemCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageMutableLoadItemCompleteEventDataFFI(
        _LoreStorageMutableLoadItemCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreStorageMutableLoadItemCompleteEventDataFFI From(
        _LoreStorageMutableLoadItemCompleteEventData* input
    ) => new LoreStorageMutableLoadItemCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreHash Value
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Value;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreStorageMutableLoadItemCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageMutableLoadItemCompleteEventData
        {
            Id = Id,

            Value = Value.Data,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageMutableLoadItemCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public byte[] Value { get; set; } = Array.Empty<byte>();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreStorageMutableLoadItemCompleteEventData()
        : base(LoreEventTag.STORAGE_MUTABLE_LOAD_ITEM_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageMutableStoreItemCompleteEventData
{
    private ulong id;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The outcome for the item.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreStorageMutableStoreItemCompleteEventDataFFI : IDisposable
{
    private _LoreStorageMutableStoreItemCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageMutableStoreItemCompleteEventDataFFI(
        _LoreStorageMutableStoreItemCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreStorageMutableStoreItemCompleteEventDataFFI From(
        _LoreStorageMutableStoreItemCompleteEventData* input
    ) => new LoreStorageMutableStoreItemCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreStorageMutableStoreItemCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageMutableStoreItemCompleteEventData
        {
            Id = Id,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageMutableStoreItemCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreStorageMutableStoreItemCompleteEventData()
        : base(LoreEventTag.STORAGE_MUTABLE_STORE_ITEM_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageMutableCompareAndSwapItemCompleteEventData
{
    private ulong id;

    private LoreHash previous;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The value the key held before the swap.
    * </summary>
    */
    public LoreHash Previous
    {
        get => previous;
    }

    /**
    * <summary>
    * The outcome for the item.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreStorageMutableCompareAndSwapItemCompleteEventDataFFI : IDisposable
{
    private _LoreStorageMutableCompareAndSwapItemCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageMutableCompareAndSwapItemCompleteEventDataFFI(
        _LoreStorageMutableCompareAndSwapItemCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreStorageMutableCompareAndSwapItemCompleteEventDataFFI From(
        _LoreStorageMutableCompareAndSwapItemCompleteEventData* input
    ) => new LoreStorageMutableCompareAndSwapItemCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreHash Previous
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Previous;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreStorageMutableCompareAndSwapItemCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageMutableCompareAndSwapItemCompleteEventData
        {
            Id = Id,

            Previous = Previous.Data,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageMutableCompareAndSwapItemCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public byte[] Previous { get; set; } = Array.Empty<byte>();

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreStorageMutableCompareAndSwapItemCompleteEventData()
        : base(LoreEventTag.STORAGE_MUTABLE_COMPARE_AND_SWAP_ITEM_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageMutableListEntryEventData
{
    private ulong id;

    private LoreHash key;

    private LoreHash value;

    /**
    * <summary>
    * Correlation id of the listing item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The key of this entry.
    * </summary>
    */
    public LoreHash Key
    {
        get => key;
    }

    /**
    * <summary>
    * The value stored for the key.
    * </summary>
    */
    public LoreHash Value
    {
        get => value;
    }
}

public sealed unsafe class LoreStorageMutableListEntryEventDataFFI : IDisposable
{
    private _LoreStorageMutableListEntryEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageMutableListEntryEventDataFFI(_LoreStorageMutableListEntryEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreStorageMutableListEntryEventDataFFI From(
        _LoreStorageMutableListEntryEventData* input
    ) => new LoreStorageMutableListEntryEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreHash Key
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Key;
        }
    }

    public LoreHash Value
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Value;
        }
    }

    public LoreStorageMutableListEntryEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageMutableListEntryEventData
        {
            Id = Id,

            Key = Key.Data,

            Value = Value.Data,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageMutableListEntryEventData : LoreEvent
{
    public ulong Id { get; set; }

    public byte[] Key { get; set; } = Array.Empty<byte>();

    public byte[] Value { get; set; } = Array.Empty<byte>();

    public LoreStorageMutableListEntryEventData()
        : base(LoreEventTag.STORAGE_MUTABLE_LIST_ENTRY) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreStorageMutableListItemCompleteEventData
{
    private ulong id;

    private LoreErrorCode error_code;

    /**
    * <summary>
    * Correlation id of the listing item.
    * </summary>
    */
    public ulong Id
    {
        get => id;
    }

    /**
    * <summary>
    * The outcome for the item.
    * </summary>
    */
    public LoreErrorCode ErrorCode
    {
        get => error_code;
    }
}

public sealed unsafe class LoreStorageMutableListItemCompleteEventDataFFI : IDisposable
{
    private _LoreStorageMutableListItemCompleteEventData* loreEvent;
    private bool disposed = false;

    private LoreStorageMutableListItemCompleteEventDataFFI(
        _LoreStorageMutableListItemCompleteEventData* input
    )
    {
        loreEvent = input;
    }

    internal static LoreStorageMutableListItemCompleteEventDataFFI From(
        _LoreStorageMutableListItemCompleteEventData* input
    ) => new LoreStorageMutableListItemCompleteEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Id
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Id;
        }
    }

    public LoreErrorCode ErrorCode
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->ErrorCode;
        }
    }

    public LoreStorageMutableListItemCompleteEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreStorageMutableListItemCompleteEventData
        {
            Id = Id,

            ErrorCode = ErrorCode,
        };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreStorageMutableListItemCompleteEventData : LoreEvent
{
    public ulong Id { get; set; }

    public LoreErrorCode ErrorCode { get; set; } = LoreErrorCode.NONE;

    public LoreStorageMutableListItemCompleteEventData()
        : base(LoreEventTag.STORAGE_MUTABLE_LIST_ITEM_COMPLETE) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreEvictionBeginEventData
{
    private ulong target_fragments;

    /**
    * <summary>
    * Fragment capacity the pass is reducing the store toward.
    * </summary>
    */
    public ulong TargetFragments
    {
        get => target_fragments;
    }
}

public sealed unsafe class LoreEvictionBeginEventDataFFI : IDisposable
{
    private _LoreEvictionBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreEvictionBeginEventDataFFI(_LoreEvictionBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreEvictionBeginEventDataFFI From(_LoreEvictionBeginEventData* input) =>
        new LoreEvictionBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong TargetFragments
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetFragments;
        }
    }

    public LoreEvictionBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreEvictionBeginEventData { TargetFragments = TargetFragments };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreEvictionBeginEventData : LoreEvent
{
    public ulong TargetFragments { get; set; }

    public LoreEvictionBeginEventData()
        : base(LoreEventTag.EVICTION_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreEvictionProgressEventData
{
    private ulong evicted;

    /**
    * <summary>
    * Fragments evicted from this bucket.
    * </summary>
    */
    public ulong Evicted
    {
        get => evicted;
    }
}

public sealed unsafe class LoreEvictionProgressEventDataFFI : IDisposable
{
    private _LoreEvictionProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreEvictionProgressEventDataFFI(_LoreEvictionProgressEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreEvictionProgressEventDataFFI From(_LoreEvictionProgressEventData* input) =>
        new LoreEvictionProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong Evicted
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Evicted;
        }
    }

    public LoreEvictionProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreEvictionProgressEventData { Evicted = Evicted };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreEvictionProgressEventData : LoreEvent
{
    public ulong Evicted { get; set; }

    public LoreEvictionProgressEventData()
        : base(LoreEventTag.EVICTION_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreEvictionEndEventData
{
    private ulong total_evicted;

    /**
    * <summary>
    * Total fragments evicted across the pass.
    * </summary>
    */
    public ulong TotalEvicted
    {
        get => total_evicted;
    }
}

public sealed unsafe class LoreEvictionEndEventDataFFI : IDisposable
{
    private _LoreEvictionEndEventData* loreEvent;
    private bool disposed = false;

    private LoreEvictionEndEventDataFFI(_LoreEvictionEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreEvictionEndEventDataFFI From(_LoreEvictionEndEventData* input) =>
        new LoreEvictionEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong TotalEvicted
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TotalEvicted;
        }
    }

    public LoreEvictionEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreEvictionEndEventData { TotalEvicted = TotalEvicted };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreEvictionEndEventData : LoreEvent
{
    public ulong TotalEvicted { get; set; }

    public LoreEvictionEndEventData()
        : base(LoreEventTag.EVICTION_END) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCompactionBeginEventData
{
    private ulong target_bytes;

    /**
    * <summary>
    * Store size in bytes the pass is reducing the store toward.
    * </summary>
    */
    public ulong TargetBytes
    {
        get => target_bytes;
    }
}

public sealed unsafe class LoreCompactionBeginEventDataFFI : IDisposable
{
    private _LoreCompactionBeginEventData* loreEvent;
    private bool disposed = false;

    private LoreCompactionBeginEventDataFFI(_LoreCompactionBeginEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCompactionBeginEventDataFFI From(_LoreCompactionBeginEventData* input) =>
        new LoreCompactionBeginEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong TargetBytes
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TargetBytes;
        }
    }

    public LoreCompactionBeginEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCompactionBeginEventData { TargetBytes = TargetBytes };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCompactionBeginEventData : LoreEvent
{
    public ulong TargetBytes { get; set; }

    public LoreCompactionBeginEventData()
        : base(LoreEventTag.COMPACTION_BEGIN) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCompactionProgressEventData
{
    private ulong compacted_bytes;

    /**
    * <summary>
    * Bytes reclaimed from this group.
    * </summary>
    */
    public ulong CompactedBytes
    {
        get => compacted_bytes;
    }
}

public sealed unsafe class LoreCompactionProgressEventDataFFI : IDisposable
{
    private _LoreCompactionProgressEventData* loreEvent;
    private bool disposed = false;

    private LoreCompactionProgressEventDataFFI(_LoreCompactionProgressEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCompactionProgressEventDataFFI From(
        _LoreCompactionProgressEventData* input
    ) => new LoreCompactionProgressEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong CompactedBytes
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->CompactedBytes;
        }
    }

    public LoreCompactionProgressEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCompactionProgressEventData { CompactedBytes = CompactedBytes };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCompactionProgressEventData : LoreEvent
{
    public ulong CompactedBytes { get; set; }

    public LoreCompactionProgressEventData()
        : base(LoreEventTag.COMPACTION_PROGRESS) { }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreCompactionEndEventData
{
    private ulong total_compacted_bytes;

    /**
    * <summary>
    * Total bytes reclaimed across the pass.
    * </summary>
    */
    public ulong TotalCompactedBytes
    {
        get => total_compacted_bytes;
    }
}

public sealed unsafe class LoreCompactionEndEventDataFFI : IDisposable
{
    private _LoreCompactionEndEventData* loreEvent;
    private bool disposed = false;

    private LoreCompactionEndEventDataFFI(_LoreCompactionEndEventData* input)
    {
        loreEvent = input;
    }

    internal static LoreCompactionEndEventDataFFI From(_LoreCompactionEndEventData* input) =>
        new LoreCompactionEndEventDataFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public ulong TotalCompactedBytes
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->TotalCompactedBytes;
        }
    }

    public LoreCompactionEndEventData Clone()
    {
        VerifyPropertyAccess();
        return new LoreCompactionEndEventData { TotalCompactedBytes = TotalCompactedBytes };
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed class LoreCompactionEndEventData : LoreEvent
{
    public ulong TotalCompactedBytes { get; set; }

    public LoreCompactionEndEventData()
        : base(LoreEventTag.COMPACTION_END) { }
}

[StructLayout(LayoutKind.Explicit)]
internal unsafe struct _LoreEvent
{
    [FieldOffset(0)]
    private LoreEventTag tag;

    [FieldOffset(8)]
    private _LoreProgressEventData progress;

    [FieldOffset(8)]
    private _LoreErrorEventData error;

    [FieldOffset(8)]
    private _LoreCompleteEventData complete;

    [FieldOffset(8)]
    private _LoreMetadataEventData metadata;

    [FieldOffset(8)]
    private _LoreLogEventData log;

    [FieldOffset(8)]
    private _LoreEndEventData end;

    [FieldOffset(8)]
    private _LoreMaintenanceEventData maintenance;

    [FieldOffset(8)]
    private _LoreAuthUrlEventData auth_url;

    [FieldOffset(8)]
    private _LoreAuthUserInfoEventData auth_user_info;

    [FieldOffset(8)]
    private _LoreAuthUserTokenEventData auth_user_token;

    [FieldOffset(8)]
    private _LoreAuthIdentityEventData auth_identity;

    [FieldOffset(8)]
    private _LoreBranchCreateEventData branch_create;

    [FieldOffset(8)]
    private _LoreBranchMultipleInstanceEventData branch_multiple_instance;

    [FieldOffset(8)]
    private _LoreBranchArchiveEventData branch_archive;

    [FieldOffset(8)]
    private _LoreBranchListBeginEventData branch_list_begin;

    [FieldOffset(8)]
    private _LoreBranchListEntryEventData branch_list_entry;

    [FieldOffset(8)]
    private _LoreBranchListEndEventData branch_list_end;

    [FieldOffset(8)]
    private _LoreBranchMergeAbortBeginEventData branch_merge_abort_begin;

    [FieldOffset(8)]
    private _LoreBranchMergeAbortEndEventData branch_merge_abort_end;

    [FieldOffset(8)]
    private _LoreBranchInfoEventData branch_info;

    [FieldOffset(8)]
    private _LoreBranchDiffBeginEventData branch_diff_begin;

    [FieldOffset(8)]
    private _LoreBranchDiffChangeBeginEventData branch_diff_change_begin;

    [FieldOffset(8)]
    private _LoreBranchDiffChangeEventData branch_diff_change;

    [FieldOffset(8)]
    private _LoreBranchDiffChangeEndEventData branch_diff_change_end;

    [FieldOffset(8)]
    private _LoreBranchDiffConflictBeginEventData branch_diff_conflict_begin;

    [FieldOffset(8)]
    private _LoreBranchDiffConflictEventData branch_diff_conflict;

    [FieldOffset(8)]
    private _LoreBranchDiffConflictEndEventData branch_diff_conflict_end;

    [FieldOffset(8)]
    private _LoreBranchDiffEndEventData branch_diff_end;

    [FieldOffset(8)]
    private _LoreBranchLatestListEntryEventData branch_latest_list_entry;

    [FieldOffset(8)]
    private _LoreBranchMergeConflictFileEventData branch_merge_conflict_file;

    [FieldOffset(8)]
    private _LoreBranchMergeLinkSkippedEventData branch_merge_link_skipped;

    [FieldOffset(8)]
    private _LoreBranchMergeUnresolveFileEventData branch_merge_unresolve_file;

    [FieldOffset(8)]
    private _LoreBranchMergeUnresolveRevisionEventData branch_merge_unresolve_revision;

    [FieldOffset(8)]
    private _LoreBranchMergeIntoFileBeginEventData branch_merge_into_file_begin;

    [FieldOffset(8)]
    private _LoreBranchMergeIntoFileEventData branch_merge_into_file;

    [FieldOffset(8)]
    private _LoreBranchMergeIntoFileEndEventData branch_merge_into_file_end;

    [FieldOffset(8)]
    private _LoreBranchMergeIntoFragmentBeginEventData branch_merge_into_fragment_begin;

    [FieldOffset(8)]
    private _LoreBranchMergeIntoFragmentProgressEventData branch_merge_into_fragment_progress;

    [FieldOffset(8)]
    private _LoreBranchMergeIntoFragmentEndEventData branch_merge_into_fragment_end;

    [FieldOffset(8)]
    private _LoreBranchMergeIntoRevisionEventData branch_merge_into_revision;

    [FieldOffset(8)]
    private _LoreBranchMergeIntoSyncBeginEventData branch_merge_into_sync_begin;

    [FieldOffset(8)]
    private _LoreBranchMergeIntoSyncEndEventData branch_merge_into_sync_end;

    [FieldOffset(8)]
    private _LoreBranchMergeResolveFileEventData branch_merge_resolve_file;

    [FieldOffset(8)]
    private _LoreBranchMergeResolveRevisionEventData branch_merge_resolve_revision;

    [FieldOffset(8)]
    private _LoreBranchMergeStartBeginEventData branch_merge_start_begin;

    [FieldOffset(8)]
    private _LoreBranchMergeStartEndEventData branch_merge_start_end;

    [FieldOffset(8)]
    private _LoreCherryPickStartBeginEventData cherry_pick_start_begin;

    [FieldOffset(8)]
    private _LoreCherryPickStartEndEventData cherry_pick_start_end;

    [FieldOffset(8)]
    private _LoreCherryPickAbortBeginEventData cherry_pick_abort_begin;

    [FieldOffset(8)]
    private _LoreCherryPickAbortEndEventData cherry_pick_abort_end;

    [FieldOffset(8)]
    private _LoreCherryPickConflictFileEventData cherry_pick_conflict_file;

    [FieldOffset(8)]
    private _LoreCherryPickUnresolveFileEventData cherry_pick_unresolve_file;

    [FieldOffset(8)]
    private _LoreCherryPickUnresolveRevisionEventData cherry_pick_unresolve_revision;

    [FieldOffset(8)]
    private _LoreCherryPickResolveFileEventData cherry_pick_resolve_file;

    [FieldOffset(8)]
    private _LoreCherryPickResolveRevisionEventData cherry_pick_resolve_revision;

    [FieldOffset(8)]
    private _LoreRevertStartBeginEventData revert_start_begin;

    [FieldOffset(8)]
    private _LoreRevertStartEndEventData revert_start_end;

    [FieldOffset(8)]
    private _LoreRevertAbortBeginEventData revert_abort_begin;

    [FieldOffset(8)]
    private _LoreRevertAbortEndEventData revert_abort_end;

    [FieldOffset(8)]
    private _LoreRevertResolveFileEventData revert_resolve_file;

    [FieldOffset(8)]
    private _LoreRevertResolveRevisionEventData revert_resolve_revision;

    [FieldOffset(8)]
    private _LoreRevertConflictFileEventData revert_conflict_file;

    [FieldOffset(8)]
    private _LoreRevertUnresolveFileEventData revert_unresolve_file;

    [FieldOffset(8)]
    private _LoreRevertUnresolveRevisionEventData revert_unresolve_revision;

    [FieldOffset(8)]
    private _LoreBranchProtectEventData branch_protect;

    [FieldOffset(8)]
    private _LoreBranchPushEventData branch_push;

    [FieldOffset(8)]
    private _LoreBranchPushRevisionUpdateBeginEventData branch_push_revision_update_begin;

    [FieldOffset(8)]
    private _LoreBranchPushRevisionUpdateEndEventData branch_push_revision_update_end;

    [FieldOffset(8)]
    private _LoreBranchPushFragmentBeginEventData branch_push_fragment_begin;

    [FieldOffset(8)]
    private _LoreBranchPushFragmentProgressEventData branch_push_fragment_progress;

    [FieldOffset(8)]
    private _LoreBranchPushFragmentEndEventData branch_push_fragment_end;

    [FieldOffset(8)]
    private _LoreBranchPushBranchCreateBeginEventData branch_push_branch_create_begin;

    [FieldOffset(8)]
    private _LoreBranchPushBranchCreateEndEventData branch_push_branch_create_end;

    [FieldOffset(8)]
    private _LoreBranchPushRevisionPushBeginEventData branch_push_revision_push_begin;

    [FieldOffset(8)]
    private _LoreBranchPushRevisionPushUpdateEventData branch_push_revision_push_update;

    [FieldOffset(8)]
    private _LoreBranchPushRevisionPushEndEventData branch_push_revision_push_end;

    [FieldOffset(8)]
    private _LoreBranchResetEventData branch_reset;

    [FieldOffset(8)]
    private _LoreBranchSwitchBeginEventData branch_switch_begin;

    [FieldOffset(8)]
    private _LoreBranchSwitchEndEventData branch_switch_end;

    [FieldOffset(8)]
    private _LoreBranchUnprotectEventData branch_unprotect;

    [FieldOffset(8)]
    private _LoreFileInfoEventData file_info;

    [FieldOffset(8)]
    private _LoreFileDiffEventData file_diff;

    [FieldOffset(8)]
    private _LoreFileHashEventData file_hash;

    [FieldOffset(8)]
    private _LoreFileHistoryEventData file_history;

    [FieldOffset(8)]
    private _LoreFileWriteEventData file_write;

    [FieldOffset(8)]
    private _LoreFileObliterateEventData file_obliterate;

    [FieldOffset(8)]
    private _LoreFileDumpEventData file_dump;

    [FieldOffset(8)]
    private _LoreFileDependencyAddBeginEventData file_dependency_add_begin;

    [FieldOffset(8)]
    private _LoreFileDependencyAddEntryEventData file_dependency_add_entry;

    [FieldOffset(8)]
    private _LoreFileDependencyAddEndEventData file_dependency_add_end;

    [FieldOffset(8)]
    private _LoreFileDependencyRemoveBeginEventData file_dependency_remove_begin;

    [FieldOffset(8)]
    private _LoreFileDependencyRemoveEntryEventData file_dependency_remove_entry;

    [FieldOffset(8)]
    private _LoreFileDependencyRemoveEndEventData file_dependency_remove_end;

    [FieldOffset(8)]
    private _LoreFileDependencyListBeginEventData file_dependency_list_begin;

    [FieldOffset(8)]
    private _LoreFileDependencyListFileEventData file_dependency_list_file;

    [FieldOffset(8)]
    private _LoreFileDependencyListEntryEventData file_dependency_list_entry;

    [FieldOffset(8)]
    private _LoreFileDependencyListFileEndEventData file_dependency_list_file_end;

    [FieldOffset(8)]
    private _LoreFileDependencyListEndEventData file_dependency_list_end;

    [FieldOffset(8)]
    private _LoreFileResetBeginEventData file_reset_begin;

    [FieldOffset(8)]
    private _LoreFileResetProgressEventData file_reset_progress;

    [FieldOffset(8)]
    private _LoreFileResetEndEventData file_reset_end;

    [FieldOffset(8)]
    private _LoreFileResetFileEventData file_reset_file;

    [FieldOffset(8)]
    private _LoreFilterExcludeEventData filter_exclude;

    [FieldOffset(8)]
    private _LoreFileStageBeginEventData file_stage_begin;

    [FieldOffset(8)]
    private _LoreFileStageProgressEventData file_stage_progress;

    [FieldOffset(8)]
    private _LoreFileStageEndEventData file_stage_end;

    [FieldOffset(8)]
    private _LoreFileStageRevisionEventData file_stage_revision;

    [FieldOffset(8)]
    private _LoreFileStageFileEventData file_stage_file;

    [FieldOffset(8)]
    private _LoreFileUnstageBeginEventData file_unstage_begin;

    [FieldOffset(8)]
    private _LoreFileUnstageProgressEventData file_unstage_progress;

    [FieldOffset(8)]
    private _LoreFileUnstageEndEventData file_unstage_end;

    [FieldOffset(8)]
    private _LoreFileUnstageRevisionEventData file_unstage_revision;

    [FieldOffset(8)]
    private _LoreFileUnstageFileEventData file_unstage_file;

    [FieldOffset(8)]
    private _LoreFragmentWriteEventData fragment_write;

    [FieldOffset(8)]
    private _LoreLayerAddEventData layer_add;

    [FieldOffset(8)]
    private _LoreLayerEntryEventData layer_entry;

    [FieldOffset(8)]
    private _LoreLayerRemoveEventData layer_remove;

    [FieldOffset(8)]
    private _LoreLayerStagedEntryEventData layer_staged_entry;

    [FieldOffset(8)]
    private _LoreLinkChangeEventData link_change;

    [FieldOffset(8)]
    private _LoreLinkEntryEventData link_entry;

    [FieldOffset(8)]
    private _LoreLockFileAcquireBeginEventData lock_file_acquire_begin;

    [FieldOffset(8)]
    private _LoreLockFileAcquireEventData lock_file_acquire;

    [FieldOffset(8)]
    private _LoreLockFileStatusBeginEventData lock_file_status_begin;

    [FieldOffset(8)]
    private _LoreLockFileStatusEventData lock_file_status;

    [FieldOffset(8)]
    private _LoreLockFileQueryBeginEventData lock_file_query_begin;

    [FieldOffset(8)]
    private _LoreLockFileQueryEventData lock_file_query;

    [FieldOffset(8)]
    private _LoreLockFileReleaseBeginEventData lock_file_release_begin;

    [FieldOffset(8)]
    private _LoreLockFileReleaseEventData lock_file_release;

    [FieldOffset(8)]
    private _LoreMetadataClearFileEventData metadata_clear_file;

    [FieldOffset(8)]
    private _LoreMetadataClearRevisionEventData metadata_clear_revision;

    [FieldOffset(8)]
    private _LorePathIgnoreEventData path_ignore;

    [FieldOffset(8)]
    private _LoreRepositoryCreateEventData repository_create;

    [FieldOffset(8)]
    private _LoreRepositoryCloneBeginEventData repository_clone_begin;

    [FieldOffset(8)]
    private _LoreRepositoryCloneProgressEventData repository_clone_progress;

    [FieldOffset(8)]
    private _LoreRepositoryCloneEndEventData repository_clone_end;

    [FieldOffset(8)]
    private _LoreDependencyResolveBeginEventData dependency_resolve_begin;

    [FieldOffset(8)]
    private _LoreDependencyResolveItemEventData dependency_resolve_item;

    [FieldOffset(8)]
    private _LoreDependencyResolveEndEventData dependency_resolve_end;

    [FieldOffset(8)]
    private _LoreRepositoryDataEventData repository_data;

    [FieldOffset(8)]
    private _LoreRepositoryConfigGetEventData repository_config_get;

    [FieldOffset(8)]
    private _LoreRepositoryDumpBeginEventData repository_dump_begin;

    [FieldOffset(8)]
    private _LoreRepositoryDumpEndEventData repository_dump_end;

    [FieldOffset(8)]
    private _LoreRepositoryListEntryEventData repository_list_entry;

    [FieldOffset(8)]
    private _LoreRepositoryInstanceEventData repository_instance;

    [FieldOffset(8)]
    private _LoreRepositoryVerifyStateBeginEventData repository_verify_state_begin;

    [FieldOffset(8)]
    private _LoreRepositoryVerifyStateEndEventData repository_verify_state_end;

    [FieldOffset(8)]
    private _LoreRepositoryVerifyFragmentEventData repository_verify_fragment;

    [FieldOffset(8)]
    private _LoreRepositoryVerifyFragmentMatchEventData repository_verify_fragment_match;

    [FieldOffset(8)]
    private _LoreRepositoryVerifyFragmentRemoteEventData repository_verify_fragment_remote;

    [FieldOffset(8)]
    private _LoreRepositoryStateDumpEventData repository_state_dump;

    [FieldOffset(8)]
    private _LoreRepositoryStateDumpNodeEventData repository_state_dump_node;

    [FieldOffset(8)]
    private _LoreRepositoryStatusRevisionEventData repository_status_revision;

    [FieldOffset(8)]
    private _LoreRepositoryStatusFileEventData repository_status_file;

    [FieldOffset(8)]
    private _LoreRepositoryStatusCountEventData repository_status_count;

    [FieldOffset(8)]
    private _LoreRepositoryStatusSummaryEventData repository_status_summary;

    [FieldOffset(8)]
    private _LoreRepositoryStoreImmutableQueryEventData repository_store_immutable_query;

    [FieldOffset(8)]
    private _LoreRevisionCommitBeginEventData revision_commit_begin;

    [FieldOffset(8)]
    private _LoreRevisionCommitProgressEventData revision_commit_progress;

    [FieldOffset(8)]
    private _LoreRevisionCommitEndEventData revision_commit_end;

    [FieldOffset(8)]
    private _LoreRevisionCommitRevisionEventData revision_commit_revision;

    [FieldOffset(8)]
    private _LoreRevisionInfoEventData revision_info;

    [FieldOffset(8)]
    private _LoreRevisionInfoDeltaEventData revision_info_delta;

    [FieldOffset(8)]
    private _LoreRevisionDiffFileEventData revision_diff_file;

    [FieldOffset(8)]
    private _LoreRevisionFindEventData revision_find;

    [FieldOffset(8)]
    private _LoreRevisionHistoryEventData revision_history;

    [FieldOffset(8)]
    private _LoreRevisionHistoryEntryEventData revision_history_entry;

    [FieldOffset(8)]
    private _LoreRevisionRestoreFileBeginEventData revision_restore_file_begin;

    [FieldOffset(8)]
    private _LoreRevisionRestoreFileEventData revision_restore_file;

    [FieldOffset(8)]
    private _LoreRevisionRestoreFileEndEventData revision_restore_file_end;

    [FieldOffset(8)]
    private _LoreRevisionRestoreFragmentBeginEventData revision_restore_fragment_begin;

    [FieldOffset(8)]
    private _LoreRevisionRestoreFragmentProgressEventData revision_restore_fragment_progress;

    [FieldOffset(8)]
    private _LoreRevisionRestoreFragmentEndEventData revision_restore_fragment_end;

    [FieldOffset(8)]
    private _LoreRevisionRestoreRevisionEventData revision_restore_revision;

    [FieldOffset(8)]
    private _LoreRevisionRestoreSyncBeginEventData revision_restore_sync_begin;

    [FieldOffset(8)]
    private _LoreRevisionRestoreSyncEndEventData revision_restore_sync_end;

    [FieldOffset(8)]
    private _LoreRevisionResolveEventData revision_resolve;

    [FieldOffset(8)]
    private _LoreRevisionSyncTargetEventData revision_sync_target;

    [FieldOffset(8)]
    private _LoreRevisionSyncFileEventData revision_sync_file;

    [FieldOffset(8)]
    private _LoreRevisionSyncProgressEventData revision_sync_progress;

    [FieldOffset(8)]
    private _LoreRevisionSyncRevisionEventData revision_sync_revision;

    [FieldOffset(8)]
    private _LoreRevisionBisectEventData revision_bisect;

    [FieldOffset(8)]
    private _LoreNotificationBranchCreatedEventData notification_branch_created;

    [FieldOffset(8)]
    private _LoreNotificationBranchDeletedEventData notification_branch_deleted;

    [FieldOffset(8)]
    private _LoreNotificationBranchPushedEventData notification_branch_pushed;

    [FieldOffset(8)]
    private _LoreNotificationResourceLockedEventData notification_resource_locked;

    [FieldOffset(8)]
    private _LoreNotificationResourceUnlockedEventData notification_resource_unlocked;

    [FieldOffset(8)]
    private _LoreNotificationSubscribedEventData notification_subscribed;

    [FieldOffset(8)]
    private _LoreNotificationUnsubscribedEventData notification_unsubscribed;

    [FieldOffset(8)]
    private _LoreSharedStoreCreateEventData shared_store_create;

    [FieldOffset(8)]
    private _LoreSharedStoreInfoEventData shared_store_info;

    [FieldOffset(8)]
    private _LoreLinkStagedEntryEventData link_staged_entry;

    [FieldOffset(8)]
    private _LoreStorageOpenedEventData storage_opened;

    [FieldOffset(8)]
    private _LoreStoragePutItemCompleteEventData storage_put_item_complete;

    [FieldOffset(8)]
    private _LoreStorageGetHeaderEventData storage_get_header;

    [FieldOffset(8)]
    private _LoreStorageGetDataEventData storage_get_data;

    [FieldOffset(8)]
    private _LoreStorageGetItemCompleteEventData storage_get_item_complete;

    [FieldOffset(8)]
    private _LoreStorageGetMetadataItemCompleteEventData storage_get_metadata_item_complete;

    [FieldOffset(8)]
    private _LoreStorageCopyItemCompleteEventData storage_copy_item_complete;

    [FieldOffset(8)]
    private _LoreStorageObliterateItemCompleteEventData storage_obliterate_item_complete;

    [FieldOffset(8)]
    private _LoreStorageUploadItemCompleteEventData storage_upload_item_complete;

    [FieldOffset(8)]
    private _LoreRevisionTreeLoadedEventData revision_tree_loaded;

    [FieldOffset(8)]
    private _LoreRevisionTreeResolvePathCompleteEventData revision_tree_resolve_path_complete;

    [FieldOffset(8)]
    private _LoreRevisionTreeChildEventData revision_tree_child;

    [FieldOffset(8)]
    private _LoreRevisionTreeNodeInfoEventData revision_tree_node_info;

    [FieldOffset(8)]
    private _LoreRevisionTreeNodePathEventData revision_tree_node_path;

    [FieldOffset(8)]
    private _LoreRevisionTreeAddCompleteEventData revision_tree_add_complete;

    [FieldOffset(8)]
    private _LoreRevisionTreeDeleteCompleteEventData revision_tree_delete_complete;

    [FieldOffset(8)]
    private _LoreRevisionTreeModifyCompleteEventData revision_tree_modify_complete;

    [FieldOffset(8)]
    private _LoreRevisionTreeMoveCompleteEventData revision_tree_move_complete;

    [FieldOffset(8)]
    private _LoreRevisionTreeMetadataSetCompleteEventData revision_tree_metadata_set_complete;

    [FieldOffset(8)]
    private _LoreRevisionTreeMetadataGetCompleteEventData revision_tree_metadata_get_complete;

    [FieldOffset(8)]
    private _LoreRevisionTreeCommitCompleteEventData revision_tree_commit_complete;

    [FieldOffset(8)]
    private _LoreRevisionTreeCloseCompleteEventData revision_tree_close_complete;

    [FieldOffset(8)]
    private _LoreRevisionTreeListChildrenBeginEventData revision_tree_list_children_begin;

    [FieldOffset(8)]
    private _LoreRevisionTreeInfoEventData revision_tree_info;

    [FieldOffset(8)]
    private _LoreStorageMutableLoadItemCompleteEventData storage_mutable_load_item_complete;

    [FieldOffset(8)]
    private _LoreStorageMutableStoreItemCompleteEventData storage_mutable_store_item_complete;

    [FieldOffset(8)]
    private _LoreStorageMutableCompareAndSwapItemCompleteEventData storage_mutable_compare_and_swap_item_complete;

    [FieldOffset(8)]
    private _LoreStorageMutableListEntryEventData storage_mutable_list_entry;

    [FieldOffset(8)]
    private _LoreStorageMutableListItemCompleteEventData storage_mutable_list_item_complete;

    [FieldOffset(8)]
    private _LoreEvictionBeginEventData eviction_begin;

    [FieldOffset(8)]
    private _LoreEvictionProgressEventData eviction_progress;

    [FieldOffset(8)]
    private _LoreEvictionEndEventData eviction_end;

    [FieldOffset(8)]
    private _LoreCompactionBeginEventData compaction_begin;

    [FieldOffset(8)]
    private _LoreCompactionProgressEventData compaction_progress;

    [FieldOffset(8)]
    private _LoreCompactionEndEventData compaction_end;

    public LoreEventTag Tag
    {
        get => tag;
    }

    public LoreProgressEventDataFFI Progress
    {
        get
        {
            fixed (_LoreProgressEventData* ptr = &progress)
            {
                return LoreProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreErrorEventDataFFI Error
    {
        get
        {
            fixed (_LoreErrorEventData* ptr = &error)
            {
                return LoreErrorEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCompleteEventDataFFI Complete
    {
        get
        {
            fixed (_LoreCompleteEventData* ptr = &complete)
            {
                return LoreCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreMetadataEventDataFFI Metadata
    {
        get
        {
            fixed (_LoreMetadataEventData* ptr = &metadata)
            {
                return LoreMetadataEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLogEventDataFFI Log
    {
        get
        {
            fixed (_LoreLogEventData* ptr = &log)
            {
                return LoreLogEventDataFFI.From(ptr);
            }
        }
    }
    public LoreEndEventDataFFI End
    {
        get
        {
            fixed (_LoreEndEventData* ptr = &end)
            {
                return LoreEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreMaintenanceEventDataFFI Maintenance
    {
        get
        {
            fixed (_LoreMaintenanceEventData* ptr = &maintenance)
            {
                return LoreMaintenanceEventDataFFI.From(ptr);
            }
        }
    }
    public LoreAuthUrlEventDataFFI AuthUrl
    {
        get
        {
            fixed (_LoreAuthUrlEventData* ptr = &auth_url)
            {
                return LoreAuthUrlEventDataFFI.From(ptr);
            }
        }
    }
    public LoreAuthUserInfoEventDataFFI AuthUserInfo
    {
        get
        {
            fixed (_LoreAuthUserInfoEventData* ptr = &auth_user_info)
            {
                return LoreAuthUserInfoEventDataFFI.From(ptr);
            }
        }
    }
    public LoreAuthUserTokenEventDataFFI AuthUserToken
    {
        get
        {
            fixed (_LoreAuthUserTokenEventData* ptr = &auth_user_token)
            {
                return LoreAuthUserTokenEventDataFFI.From(ptr);
            }
        }
    }
    public LoreAuthIdentityEventDataFFI AuthIdentity
    {
        get
        {
            fixed (_LoreAuthIdentityEventData* ptr = &auth_identity)
            {
                return LoreAuthIdentityEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchCreateEventDataFFI BranchCreate
    {
        get
        {
            fixed (_LoreBranchCreateEventData* ptr = &branch_create)
            {
                return LoreBranchCreateEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMultipleInstanceEventDataFFI BranchMultipleInstance
    {
        get
        {
            fixed (_LoreBranchMultipleInstanceEventData* ptr = &branch_multiple_instance)
            {
                return LoreBranchMultipleInstanceEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchArchiveEventDataFFI BranchArchive
    {
        get
        {
            fixed (_LoreBranchArchiveEventData* ptr = &branch_archive)
            {
                return LoreBranchArchiveEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchListBeginEventDataFFI BranchListBegin
    {
        get
        {
            fixed (_LoreBranchListBeginEventData* ptr = &branch_list_begin)
            {
                return LoreBranchListBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchListEntryEventDataFFI BranchListEntry
    {
        get
        {
            fixed (_LoreBranchListEntryEventData* ptr = &branch_list_entry)
            {
                return LoreBranchListEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchListEndEventDataFFI BranchListEnd
    {
        get
        {
            fixed (_LoreBranchListEndEventData* ptr = &branch_list_end)
            {
                return LoreBranchListEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeAbortBeginEventDataFFI BranchMergeAbortBegin
    {
        get
        {
            fixed (_LoreBranchMergeAbortBeginEventData* ptr = &branch_merge_abort_begin)
            {
                return LoreBranchMergeAbortBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeAbortEndEventDataFFI BranchMergeAbortEnd
    {
        get
        {
            fixed (_LoreBranchMergeAbortEndEventData* ptr = &branch_merge_abort_end)
            {
                return LoreBranchMergeAbortEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchInfoEventDataFFI BranchInfo
    {
        get
        {
            fixed (_LoreBranchInfoEventData* ptr = &branch_info)
            {
                return LoreBranchInfoEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchDiffBeginEventDataFFI BranchDiffBegin
    {
        get
        {
            fixed (_LoreBranchDiffBeginEventData* ptr = &branch_diff_begin)
            {
                return LoreBranchDiffBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchDiffChangeBeginEventDataFFI BranchDiffChangeBegin
    {
        get
        {
            fixed (_LoreBranchDiffChangeBeginEventData* ptr = &branch_diff_change_begin)
            {
                return LoreBranchDiffChangeBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchDiffChangeEventDataFFI BranchDiffChange
    {
        get
        {
            fixed (_LoreBranchDiffChangeEventData* ptr = &branch_diff_change)
            {
                return LoreBranchDiffChangeEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchDiffChangeEndEventDataFFI BranchDiffChangeEnd
    {
        get
        {
            fixed (_LoreBranchDiffChangeEndEventData* ptr = &branch_diff_change_end)
            {
                return LoreBranchDiffChangeEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchDiffConflictBeginEventDataFFI BranchDiffConflictBegin
    {
        get
        {
            fixed (_LoreBranchDiffConflictBeginEventData* ptr = &branch_diff_conflict_begin)
            {
                return LoreBranchDiffConflictBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchDiffConflictEventDataFFI BranchDiffConflict
    {
        get
        {
            fixed (_LoreBranchDiffConflictEventData* ptr = &branch_diff_conflict)
            {
                return LoreBranchDiffConflictEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchDiffConflictEndEventDataFFI BranchDiffConflictEnd
    {
        get
        {
            fixed (_LoreBranchDiffConflictEndEventData* ptr = &branch_diff_conflict_end)
            {
                return LoreBranchDiffConflictEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchDiffEndEventDataFFI BranchDiffEnd
    {
        get
        {
            fixed (_LoreBranchDiffEndEventData* ptr = &branch_diff_end)
            {
                return LoreBranchDiffEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchLatestListEntryEventDataFFI BranchLatestListEntry
    {
        get
        {
            fixed (_LoreBranchLatestListEntryEventData* ptr = &branch_latest_list_entry)
            {
                return LoreBranchLatestListEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeConflictFileEventDataFFI BranchMergeConflictFile
    {
        get
        {
            fixed (_LoreBranchMergeConflictFileEventData* ptr = &branch_merge_conflict_file)
            {
                return LoreBranchMergeConflictFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeLinkSkippedEventDataFFI BranchMergeLinkSkipped
    {
        get
        {
            fixed (_LoreBranchMergeLinkSkippedEventData* ptr = &branch_merge_link_skipped)
            {
                return LoreBranchMergeLinkSkippedEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeUnresolveFileEventDataFFI BranchMergeUnresolveFile
    {
        get
        {
            fixed (_LoreBranchMergeUnresolveFileEventData* ptr = &branch_merge_unresolve_file)
            {
                return LoreBranchMergeUnresolveFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeUnresolveRevisionEventDataFFI BranchMergeUnresolveRevision
    {
        get
        {
            fixed (
                _LoreBranchMergeUnresolveRevisionEventData* ptr = &branch_merge_unresolve_revision
            )
            {
                return LoreBranchMergeUnresolveRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeIntoFileBeginEventDataFFI BranchMergeIntoFileBegin
    {
        get
        {
            fixed (_LoreBranchMergeIntoFileBeginEventData* ptr = &branch_merge_into_file_begin)
            {
                return LoreBranchMergeIntoFileBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeIntoFileEventDataFFI BranchMergeIntoFile
    {
        get
        {
            fixed (_LoreBranchMergeIntoFileEventData* ptr = &branch_merge_into_file)
            {
                return LoreBranchMergeIntoFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeIntoFileEndEventDataFFI BranchMergeIntoFileEnd
    {
        get
        {
            fixed (_LoreBranchMergeIntoFileEndEventData* ptr = &branch_merge_into_file_end)
            {
                return LoreBranchMergeIntoFileEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeIntoFragmentBeginEventDataFFI BranchMergeIntoFragmentBegin
    {
        get
        {
            fixed (
                _LoreBranchMergeIntoFragmentBeginEventData* ptr = &branch_merge_into_fragment_begin
            )
            {
                return LoreBranchMergeIntoFragmentBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeIntoFragmentProgressEventDataFFI BranchMergeIntoFragmentProgress
    {
        get
        {
            fixed (
                _LoreBranchMergeIntoFragmentProgressEventData* ptr =
                    &branch_merge_into_fragment_progress
            )
            {
                return LoreBranchMergeIntoFragmentProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeIntoFragmentEndEventDataFFI BranchMergeIntoFragmentEnd
    {
        get
        {
            fixed (_LoreBranchMergeIntoFragmentEndEventData* ptr = &branch_merge_into_fragment_end)
            {
                return LoreBranchMergeIntoFragmentEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeIntoRevisionEventDataFFI BranchMergeIntoRevision
    {
        get
        {
            fixed (_LoreBranchMergeIntoRevisionEventData* ptr = &branch_merge_into_revision)
            {
                return LoreBranchMergeIntoRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeIntoSyncBeginEventDataFFI BranchMergeIntoSyncBegin
    {
        get
        {
            fixed (_LoreBranchMergeIntoSyncBeginEventData* ptr = &branch_merge_into_sync_begin)
            {
                return LoreBranchMergeIntoSyncBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeIntoSyncEndEventDataFFI BranchMergeIntoSyncEnd
    {
        get
        {
            fixed (_LoreBranchMergeIntoSyncEndEventData* ptr = &branch_merge_into_sync_end)
            {
                return LoreBranchMergeIntoSyncEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeResolveFileEventDataFFI BranchMergeResolveFile
    {
        get
        {
            fixed (_LoreBranchMergeResolveFileEventData* ptr = &branch_merge_resolve_file)
            {
                return LoreBranchMergeResolveFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeResolveRevisionEventDataFFI BranchMergeResolveRevision
    {
        get
        {
            fixed (_LoreBranchMergeResolveRevisionEventData* ptr = &branch_merge_resolve_revision)
            {
                return LoreBranchMergeResolveRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeStartBeginEventDataFFI BranchMergeStartBegin
    {
        get
        {
            fixed (_LoreBranchMergeStartBeginEventData* ptr = &branch_merge_start_begin)
            {
                return LoreBranchMergeStartBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchMergeStartEndEventDataFFI BranchMergeStartEnd
    {
        get
        {
            fixed (_LoreBranchMergeStartEndEventData* ptr = &branch_merge_start_end)
            {
                return LoreBranchMergeStartEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCherryPickStartBeginEventDataFFI CherryPickStartBegin
    {
        get
        {
            fixed (_LoreCherryPickStartBeginEventData* ptr = &cherry_pick_start_begin)
            {
                return LoreCherryPickStartBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCherryPickStartEndEventDataFFI CherryPickStartEnd
    {
        get
        {
            fixed (_LoreCherryPickStartEndEventData* ptr = &cherry_pick_start_end)
            {
                return LoreCherryPickStartEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCherryPickAbortBeginEventDataFFI CherryPickAbortBegin
    {
        get
        {
            fixed (_LoreCherryPickAbortBeginEventData* ptr = &cherry_pick_abort_begin)
            {
                return LoreCherryPickAbortBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCherryPickAbortEndEventDataFFI CherryPickAbortEnd
    {
        get
        {
            fixed (_LoreCherryPickAbortEndEventData* ptr = &cherry_pick_abort_end)
            {
                return LoreCherryPickAbortEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCherryPickConflictFileEventDataFFI CherryPickConflictFile
    {
        get
        {
            fixed (_LoreCherryPickConflictFileEventData* ptr = &cherry_pick_conflict_file)
            {
                return LoreCherryPickConflictFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCherryPickUnresolveFileEventDataFFI CherryPickUnresolveFile
    {
        get
        {
            fixed (_LoreCherryPickUnresolveFileEventData* ptr = &cherry_pick_unresolve_file)
            {
                return LoreCherryPickUnresolveFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCherryPickUnresolveRevisionEventDataFFI CherryPickUnresolveRevision
    {
        get
        {
            fixed (_LoreCherryPickUnresolveRevisionEventData* ptr = &cherry_pick_unresolve_revision)
            {
                return LoreCherryPickUnresolveRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCherryPickResolveFileEventDataFFI CherryPickResolveFile
    {
        get
        {
            fixed (_LoreCherryPickResolveFileEventData* ptr = &cherry_pick_resolve_file)
            {
                return LoreCherryPickResolveFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCherryPickResolveRevisionEventDataFFI CherryPickResolveRevision
    {
        get
        {
            fixed (_LoreCherryPickResolveRevisionEventData* ptr = &cherry_pick_resolve_revision)
            {
                return LoreCherryPickResolveRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevertStartBeginEventDataFFI RevertStartBegin
    {
        get
        {
            fixed (_LoreRevertStartBeginEventData* ptr = &revert_start_begin)
            {
                return LoreRevertStartBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevertStartEndEventDataFFI RevertStartEnd
    {
        get
        {
            fixed (_LoreRevertStartEndEventData* ptr = &revert_start_end)
            {
                return LoreRevertStartEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevertAbortBeginEventDataFFI RevertAbortBegin
    {
        get
        {
            fixed (_LoreRevertAbortBeginEventData* ptr = &revert_abort_begin)
            {
                return LoreRevertAbortBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevertAbortEndEventDataFFI RevertAbortEnd
    {
        get
        {
            fixed (_LoreRevertAbortEndEventData* ptr = &revert_abort_end)
            {
                return LoreRevertAbortEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevertResolveFileEventDataFFI RevertResolveFile
    {
        get
        {
            fixed (_LoreRevertResolveFileEventData* ptr = &revert_resolve_file)
            {
                return LoreRevertResolveFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevertResolveRevisionEventDataFFI RevertResolveRevision
    {
        get
        {
            fixed (_LoreRevertResolveRevisionEventData* ptr = &revert_resolve_revision)
            {
                return LoreRevertResolveRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevertConflictFileEventDataFFI RevertConflictFile
    {
        get
        {
            fixed (_LoreRevertConflictFileEventData* ptr = &revert_conflict_file)
            {
                return LoreRevertConflictFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevertUnresolveFileEventDataFFI RevertUnresolveFile
    {
        get
        {
            fixed (_LoreRevertUnresolveFileEventData* ptr = &revert_unresolve_file)
            {
                return LoreRevertUnresolveFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevertUnresolveRevisionEventDataFFI RevertUnresolveRevision
    {
        get
        {
            fixed (_LoreRevertUnresolveRevisionEventData* ptr = &revert_unresolve_revision)
            {
                return LoreRevertUnresolveRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchProtectEventDataFFI BranchProtect
    {
        get
        {
            fixed (_LoreBranchProtectEventData* ptr = &branch_protect)
            {
                return LoreBranchProtectEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushEventDataFFI BranchPush
    {
        get
        {
            fixed (_LoreBranchPushEventData* ptr = &branch_push)
            {
                return LoreBranchPushEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushRevisionUpdateBeginEventDataFFI BranchPushRevisionUpdateBegin
    {
        get
        {
            fixed (
                _LoreBranchPushRevisionUpdateBeginEventData* ptr =
                    &branch_push_revision_update_begin
            )
            {
                return LoreBranchPushRevisionUpdateBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushRevisionUpdateEndEventDataFFI BranchPushRevisionUpdateEnd
    {
        get
        {
            fixed (
                _LoreBranchPushRevisionUpdateEndEventData* ptr = &branch_push_revision_update_end
            )
            {
                return LoreBranchPushRevisionUpdateEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushFragmentBeginEventDataFFI BranchPushFragmentBegin
    {
        get
        {
            fixed (_LoreBranchPushFragmentBeginEventData* ptr = &branch_push_fragment_begin)
            {
                return LoreBranchPushFragmentBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushFragmentProgressEventDataFFI BranchPushFragmentProgress
    {
        get
        {
            fixed (_LoreBranchPushFragmentProgressEventData* ptr = &branch_push_fragment_progress)
            {
                return LoreBranchPushFragmentProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushFragmentEndEventDataFFI BranchPushFragmentEnd
    {
        get
        {
            fixed (_LoreBranchPushFragmentEndEventData* ptr = &branch_push_fragment_end)
            {
                return LoreBranchPushFragmentEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushBranchCreateBeginEventDataFFI BranchPushBranchCreateBegin
    {
        get
        {
            fixed (
                _LoreBranchPushBranchCreateBeginEventData* ptr = &branch_push_branch_create_begin
            )
            {
                return LoreBranchPushBranchCreateBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushBranchCreateEndEventDataFFI BranchPushBranchCreateEnd
    {
        get
        {
            fixed (_LoreBranchPushBranchCreateEndEventData* ptr = &branch_push_branch_create_end)
            {
                return LoreBranchPushBranchCreateEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushRevisionPushBeginEventDataFFI BranchPushRevisionPushBegin
    {
        get
        {
            fixed (
                _LoreBranchPushRevisionPushBeginEventData* ptr = &branch_push_revision_push_begin
            )
            {
                return LoreBranchPushRevisionPushBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushRevisionPushUpdateEventDataFFI BranchPushRevisionPushUpdate
    {
        get
        {
            fixed (
                _LoreBranchPushRevisionPushUpdateEventData* ptr = &branch_push_revision_push_update
            )
            {
                return LoreBranchPushRevisionPushUpdateEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchPushRevisionPushEndEventDataFFI BranchPushRevisionPushEnd
    {
        get
        {
            fixed (_LoreBranchPushRevisionPushEndEventData* ptr = &branch_push_revision_push_end)
            {
                return LoreBranchPushRevisionPushEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchResetEventDataFFI BranchReset
    {
        get
        {
            fixed (_LoreBranchResetEventData* ptr = &branch_reset)
            {
                return LoreBranchResetEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchSwitchBeginEventDataFFI BranchSwitchBegin
    {
        get
        {
            fixed (_LoreBranchSwitchBeginEventData* ptr = &branch_switch_begin)
            {
                return LoreBranchSwitchBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchSwitchEndEventDataFFI BranchSwitchEnd
    {
        get
        {
            fixed (_LoreBranchSwitchEndEventData* ptr = &branch_switch_end)
            {
                return LoreBranchSwitchEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreBranchUnprotectEventDataFFI BranchUnprotect
    {
        get
        {
            fixed (_LoreBranchUnprotectEventData* ptr = &branch_unprotect)
            {
                return LoreBranchUnprotectEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileInfoEventDataFFI FileInfo
    {
        get
        {
            fixed (_LoreFileInfoEventData* ptr = &file_info)
            {
                return LoreFileInfoEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDiffEventDataFFI FileDiff
    {
        get
        {
            fixed (_LoreFileDiffEventData* ptr = &file_diff)
            {
                return LoreFileDiffEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileHashEventDataFFI FileHash
    {
        get
        {
            fixed (_LoreFileHashEventData* ptr = &file_hash)
            {
                return LoreFileHashEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileHistoryEventDataFFI FileHistory
    {
        get
        {
            fixed (_LoreFileHistoryEventData* ptr = &file_history)
            {
                return LoreFileHistoryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileWriteEventDataFFI FileWrite
    {
        get
        {
            fixed (_LoreFileWriteEventData* ptr = &file_write)
            {
                return LoreFileWriteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileObliterateEventDataFFI FileObliterate
    {
        get
        {
            fixed (_LoreFileObliterateEventData* ptr = &file_obliterate)
            {
                return LoreFileObliterateEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDumpEventDataFFI FileDump
    {
        get
        {
            fixed (_LoreFileDumpEventData* ptr = &file_dump)
            {
                return LoreFileDumpEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyAddBeginEventDataFFI FileDependencyAddBegin
    {
        get
        {
            fixed (_LoreFileDependencyAddBeginEventData* ptr = &file_dependency_add_begin)
            {
                return LoreFileDependencyAddBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyAddEntryEventDataFFI FileDependencyAddEntry
    {
        get
        {
            fixed (_LoreFileDependencyAddEntryEventData* ptr = &file_dependency_add_entry)
            {
                return LoreFileDependencyAddEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyAddEndEventDataFFI FileDependencyAddEnd
    {
        get
        {
            fixed (_LoreFileDependencyAddEndEventData* ptr = &file_dependency_add_end)
            {
                return LoreFileDependencyAddEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyRemoveBeginEventDataFFI FileDependencyRemoveBegin
    {
        get
        {
            fixed (_LoreFileDependencyRemoveBeginEventData* ptr = &file_dependency_remove_begin)
            {
                return LoreFileDependencyRemoveBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyRemoveEntryEventDataFFI FileDependencyRemoveEntry
    {
        get
        {
            fixed (_LoreFileDependencyRemoveEntryEventData* ptr = &file_dependency_remove_entry)
            {
                return LoreFileDependencyRemoveEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyRemoveEndEventDataFFI FileDependencyRemoveEnd
    {
        get
        {
            fixed (_LoreFileDependencyRemoveEndEventData* ptr = &file_dependency_remove_end)
            {
                return LoreFileDependencyRemoveEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyListBeginEventDataFFI FileDependencyListBegin
    {
        get
        {
            fixed (_LoreFileDependencyListBeginEventData* ptr = &file_dependency_list_begin)
            {
                return LoreFileDependencyListBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyListFileEventDataFFI FileDependencyListFile
    {
        get
        {
            fixed (_LoreFileDependencyListFileEventData* ptr = &file_dependency_list_file)
            {
                return LoreFileDependencyListFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyListEntryEventDataFFI FileDependencyListEntry
    {
        get
        {
            fixed (_LoreFileDependencyListEntryEventData* ptr = &file_dependency_list_entry)
            {
                return LoreFileDependencyListEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyListFileEndEventDataFFI FileDependencyListFileEnd
    {
        get
        {
            fixed (_LoreFileDependencyListFileEndEventData* ptr = &file_dependency_list_file_end)
            {
                return LoreFileDependencyListFileEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileDependencyListEndEventDataFFI FileDependencyListEnd
    {
        get
        {
            fixed (_LoreFileDependencyListEndEventData* ptr = &file_dependency_list_end)
            {
                return LoreFileDependencyListEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileResetBeginEventDataFFI FileResetBegin
    {
        get
        {
            fixed (_LoreFileResetBeginEventData* ptr = &file_reset_begin)
            {
                return LoreFileResetBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileResetProgressEventDataFFI FileResetProgress
    {
        get
        {
            fixed (_LoreFileResetProgressEventData* ptr = &file_reset_progress)
            {
                return LoreFileResetProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileResetEndEventDataFFI FileResetEnd
    {
        get
        {
            fixed (_LoreFileResetEndEventData* ptr = &file_reset_end)
            {
                return LoreFileResetEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileResetFileEventDataFFI FileResetFile
    {
        get
        {
            fixed (_LoreFileResetFileEventData* ptr = &file_reset_file)
            {
                return LoreFileResetFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFilterExcludeEventDataFFI FilterExclude
    {
        get
        {
            fixed (_LoreFilterExcludeEventData* ptr = &filter_exclude)
            {
                return LoreFilterExcludeEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileStageBeginEventDataFFI FileStageBegin
    {
        get
        {
            fixed (_LoreFileStageBeginEventData* ptr = &file_stage_begin)
            {
                return LoreFileStageBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileStageProgressEventDataFFI FileStageProgress
    {
        get
        {
            fixed (_LoreFileStageProgressEventData* ptr = &file_stage_progress)
            {
                return LoreFileStageProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileStageEndEventDataFFI FileStageEnd
    {
        get
        {
            fixed (_LoreFileStageEndEventData* ptr = &file_stage_end)
            {
                return LoreFileStageEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileStageRevisionEventDataFFI FileStageRevision
    {
        get
        {
            fixed (_LoreFileStageRevisionEventData* ptr = &file_stage_revision)
            {
                return LoreFileStageRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileStageFileEventDataFFI FileStageFile
    {
        get
        {
            fixed (_LoreFileStageFileEventData* ptr = &file_stage_file)
            {
                return LoreFileStageFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileUnstageBeginEventDataFFI FileUnstageBegin
    {
        get
        {
            fixed (_LoreFileUnstageBeginEventData* ptr = &file_unstage_begin)
            {
                return LoreFileUnstageBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileUnstageProgressEventDataFFI FileUnstageProgress
    {
        get
        {
            fixed (_LoreFileUnstageProgressEventData* ptr = &file_unstage_progress)
            {
                return LoreFileUnstageProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileUnstageEndEventDataFFI FileUnstageEnd
    {
        get
        {
            fixed (_LoreFileUnstageEndEventData* ptr = &file_unstage_end)
            {
                return LoreFileUnstageEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileUnstageRevisionEventDataFFI FileUnstageRevision
    {
        get
        {
            fixed (_LoreFileUnstageRevisionEventData* ptr = &file_unstage_revision)
            {
                return LoreFileUnstageRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFileUnstageFileEventDataFFI FileUnstageFile
    {
        get
        {
            fixed (_LoreFileUnstageFileEventData* ptr = &file_unstage_file)
            {
                return LoreFileUnstageFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreFragmentWriteEventDataFFI FragmentWrite
    {
        get
        {
            fixed (_LoreFragmentWriteEventData* ptr = &fragment_write)
            {
                return LoreFragmentWriteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLayerAddEventDataFFI LayerAdd
    {
        get
        {
            fixed (_LoreLayerAddEventData* ptr = &layer_add)
            {
                return LoreLayerAddEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLayerEntryEventDataFFI LayerEntry
    {
        get
        {
            fixed (_LoreLayerEntryEventData* ptr = &layer_entry)
            {
                return LoreLayerEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLayerRemoveEventDataFFI LayerRemove
    {
        get
        {
            fixed (_LoreLayerRemoveEventData* ptr = &layer_remove)
            {
                return LoreLayerRemoveEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLayerStagedEntryEventDataFFI LayerStagedEntry
    {
        get
        {
            fixed (_LoreLayerStagedEntryEventData* ptr = &layer_staged_entry)
            {
                return LoreLayerStagedEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLinkChangeEventDataFFI LinkChange
    {
        get
        {
            fixed (_LoreLinkChangeEventData* ptr = &link_change)
            {
                return LoreLinkChangeEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLinkEntryEventDataFFI LinkEntry
    {
        get
        {
            fixed (_LoreLinkEntryEventData* ptr = &link_entry)
            {
                return LoreLinkEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLockFileAcquireBeginEventDataFFI LockFileAcquireBegin
    {
        get
        {
            fixed (_LoreLockFileAcquireBeginEventData* ptr = &lock_file_acquire_begin)
            {
                return LoreLockFileAcquireBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLockFileAcquireEventDataFFI LockFileAcquire
    {
        get
        {
            fixed (_LoreLockFileAcquireEventData* ptr = &lock_file_acquire)
            {
                return LoreLockFileAcquireEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLockFileStatusBeginEventDataFFI LockFileStatusBegin
    {
        get
        {
            fixed (_LoreLockFileStatusBeginEventData* ptr = &lock_file_status_begin)
            {
                return LoreLockFileStatusBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLockFileStatusEventDataFFI LockFileStatus
    {
        get
        {
            fixed (_LoreLockFileStatusEventData* ptr = &lock_file_status)
            {
                return LoreLockFileStatusEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLockFileQueryBeginEventDataFFI LockFileQueryBegin
    {
        get
        {
            fixed (_LoreLockFileQueryBeginEventData* ptr = &lock_file_query_begin)
            {
                return LoreLockFileQueryBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLockFileQueryEventDataFFI LockFileQuery
    {
        get
        {
            fixed (_LoreLockFileQueryEventData* ptr = &lock_file_query)
            {
                return LoreLockFileQueryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLockFileReleaseBeginEventDataFFI LockFileReleaseBegin
    {
        get
        {
            fixed (_LoreLockFileReleaseBeginEventData* ptr = &lock_file_release_begin)
            {
                return LoreLockFileReleaseBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLockFileReleaseEventDataFFI LockFileRelease
    {
        get
        {
            fixed (_LoreLockFileReleaseEventData* ptr = &lock_file_release)
            {
                return LoreLockFileReleaseEventDataFFI.From(ptr);
            }
        }
    }
    public LoreMetadataClearFileEventDataFFI MetadataClearFile
    {
        get
        {
            fixed (_LoreMetadataClearFileEventData* ptr = &metadata_clear_file)
            {
                return LoreMetadataClearFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreMetadataClearRevisionEventDataFFI MetadataClearRevision
    {
        get
        {
            fixed (_LoreMetadataClearRevisionEventData* ptr = &metadata_clear_revision)
            {
                return LoreMetadataClearRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LorePathIgnoreEventDataFFI PathIgnore
    {
        get
        {
            fixed (_LorePathIgnoreEventData* ptr = &path_ignore)
            {
                return LorePathIgnoreEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryCreateEventDataFFI RepositoryCreate
    {
        get
        {
            fixed (_LoreRepositoryCreateEventData* ptr = &repository_create)
            {
                return LoreRepositoryCreateEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryCloneBeginEventDataFFI RepositoryCloneBegin
    {
        get
        {
            fixed (_LoreRepositoryCloneBeginEventData* ptr = &repository_clone_begin)
            {
                return LoreRepositoryCloneBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryCloneProgressEventDataFFI RepositoryCloneProgress
    {
        get
        {
            fixed (_LoreRepositoryCloneProgressEventData* ptr = &repository_clone_progress)
            {
                return LoreRepositoryCloneProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryCloneEndEventDataFFI RepositoryCloneEnd
    {
        get
        {
            fixed (_LoreRepositoryCloneEndEventData* ptr = &repository_clone_end)
            {
                return LoreRepositoryCloneEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreDependencyResolveBeginEventDataFFI DependencyResolveBegin
    {
        get
        {
            fixed (_LoreDependencyResolveBeginEventData* ptr = &dependency_resolve_begin)
            {
                return LoreDependencyResolveBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreDependencyResolveItemEventDataFFI DependencyResolveItem
    {
        get
        {
            fixed (_LoreDependencyResolveItemEventData* ptr = &dependency_resolve_item)
            {
                return LoreDependencyResolveItemEventDataFFI.From(ptr);
            }
        }
    }
    public LoreDependencyResolveEndEventDataFFI DependencyResolveEnd
    {
        get
        {
            fixed (_LoreDependencyResolveEndEventData* ptr = &dependency_resolve_end)
            {
                return LoreDependencyResolveEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryDataEventDataFFI RepositoryData
    {
        get
        {
            fixed (_LoreRepositoryDataEventData* ptr = &repository_data)
            {
                return LoreRepositoryDataEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryConfigGetEventDataFFI RepositoryConfigGet
    {
        get
        {
            fixed (_LoreRepositoryConfigGetEventData* ptr = &repository_config_get)
            {
                return LoreRepositoryConfigGetEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryDumpBeginEventDataFFI RepositoryDumpBegin
    {
        get
        {
            fixed (_LoreRepositoryDumpBeginEventData* ptr = &repository_dump_begin)
            {
                return LoreRepositoryDumpBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryDumpEndEventDataFFI RepositoryDumpEnd
    {
        get
        {
            fixed (_LoreRepositoryDumpEndEventData* ptr = &repository_dump_end)
            {
                return LoreRepositoryDumpEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryListEntryEventDataFFI RepositoryListEntry
    {
        get
        {
            fixed (_LoreRepositoryListEntryEventData* ptr = &repository_list_entry)
            {
                return LoreRepositoryListEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryInstanceEventDataFFI RepositoryInstance
    {
        get
        {
            fixed (_LoreRepositoryInstanceEventData* ptr = &repository_instance)
            {
                return LoreRepositoryInstanceEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryVerifyStateBeginEventDataFFI RepositoryVerifyStateBegin
    {
        get
        {
            fixed (_LoreRepositoryVerifyStateBeginEventData* ptr = &repository_verify_state_begin)
            {
                return LoreRepositoryVerifyStateBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryVerifyStateEndEventDataFFI RepositoryVerifyStateEnd
    {
        get
        {
            fixed (_LoreRepositoryVerifyStateEndEventData* ptr = &repository_verify_state_end)
            {
                return LoreRepositoryVerifyStateEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryVerifyFragmentEventDataFFI RepositoryVerifyFragment
    {
        get
        {
            fixed (_LoreRepositoryVerifyFragmentEventData* ptr = &repository_verify_fragment)
            {
                return LoreRepositoryVerifyFragmentEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryVerifyFragmentMatchEventDataFFI RepositoryVerifyFragmentMatch
    {
        get
        {
            fixed (
                _LoreRepositoryVerifyFragmentMatchEventData* ptr = &repository_verify_fragment_match
            )
            {
                return LoreRepositoryVerifyFragmentMatchEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryVerifyFragmentRemoteEventDataFFI RepositoryVerifyFragmentRemote
    {
        get
        {
            fixed (
                _LoreRepositoryVerifyFragmentRemoteEventData* ptr =
                    &repository_verify_fragment_remote
            )
            {
                return LoreRepositoryVerifyFragmentRemoteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryStateDumpEventDataFFI RepositoryStateDump
    {
        get
        {
            fixed (_LoreRepositoryStateDumpEventData* ptr = &repository_state_dump)
            {
                return LoreRepositoryStateDumpEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryStateDumpNodeEventDataFFI RepositoryStateDumpNode
    {
        get
        {
            fixed (_LoreRepositoryStateDumpNodeEventData* ptr = &repository_state_dump_node)
            {
                return LoreRepositoryStateDumpNodeEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryStatusRevisionEventDataFFI RepositoryStatusRevision
    {
        get
        {
            fixed (_LoreRepositoryStatusRevisionEventData* ptr = &repository_status_revision)
            {
                return LoreRepositoryStatusRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryStatusFileEventDataFFI RepositoryStatusFile
    {
        get
        {
            fixed (_LoreRepositoryStatusFileEventData* ptr = &repository_status_file)
            {
                return LoreRepositoryStatusFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryStatusCountEventDataFFI RepositoryStatusCount
    {
        get
        {
            fixed (_LoreRepositoryStatusCountEventData* ptr = &repository_status_count)
            {
                return LoreRepositoryStatusCountEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryStatusSummaryEventDataFFI RepositoryStatusSummary
    {
        get
        {
            fixed (_LoreRepositoryStatusSummaryEventData* ptr = &repository_status_summary)
            {
                return LoreRepositoryStatusSummaryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRepositoryStoreImmutableQueryEventDataFFI RepositoryStoreImmutableQuery
    {
        get
        {
            fixed (
                _LoreRepositoryStoreImmutableQueryEventData* ptr = &repository_store_immutable_query
            )
            {
                return LoreRepositoryStoreImmutableQueryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionCommitBeginEventDataFFI RevisionCommitBegin
    {
        get
        {
            fixed (_LoreRevisionCommitBeginEventData* ptr = &revision_commit_begin)
            {
                return LoreRevisionCommitBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionCommitProgressEventDataFFI RevisionCommitProgress
    {
        get
        {
            fixed (_LoreRevisionCommitProgressEventData* ptr = &revision_commit_progress)
            {
                return LoreRevisionCommitProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionCommitEndEventDataFFI RevisionCommitEnd
    {
        get
        {
            fixed (_LoreRevisionCommitEndEventData* ptr = &revision_commit_end)
            {
                return LoreRevisionCommitEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionCommitRevisionEventDataFFI RevisionCommitRevision
    {
        get
        {
            fixed (_LoreRevisionCommitRevisionEventData* ptr = &revision_commit_revision)
            {
                return LoreRevisionCommitRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionInfoEventDataFFI RevisionInfo
    {
        get
        {
            fixed (_LoreRevisionInfoEventData* ptr = &revision_info)
            {
                return LoreRevisionInfoEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionInfoDeltaEventDataFFI RevisionInfoDelta
    {
        get
        {
            fixed (_LoreRevisionInfoDeltaEventData* ptr = &revision_info_delta)
            {
                return LoreRevisionInfoDeltaEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionDiffFileEventDataFFI RevisionDiffFile
    {
        get
        {
            fixed (_LoreRevisionDiffFileEventData* ptr = &revision_diff_file)
            {
                return LoreRevisionDiffFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionFindEventDataFFI RevisionFind
    {
        get
        {
            fixed (_LoreRevisionFindEventData* ptr = &revision_find)
            {
                return LoreRevisionFindEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionHistoryEventDataFFI RevisionHistory
    {
        get
        {
            fixed (_LoreRevisionHistoryEventData* ptr = &revision_history)
            {
                return LoreRevisionHistoryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionHistoryEntryEventDataFFI RevisionHistoryEntry
    {
        get
        {
            fixed (_LoreRevisionHistoryEntryEventData* ptr = &revision_history_entry)
            {
                return LoreRevisionHistoryEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionRestoreFileBeginEventDataFFI RevisionRestoreFileBegin
    {
        get
        {
            fixed (_LoreRevisionRestoreFileBeginEventData* ptr = &revision_restore_file_begin)
            {
                return LoreRevisionRestoreFileBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionRestoreFileEventDataFFI RevisionRestoreFile
    {
        get
        {
            fixed (_LoreRevisionRestoreFileEventData* ptr = &revision_restore_file)
            {
                return LoreRevisionRestoreFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionRestoreFileEndEventDataFFI RevisionRestoreFileEnd
    {
        get
        {
            fixed (_LoreRevisionRestoreFileEndEventData* ptr = &revision_restore_file_end)
            {
                return LoreRevisionRestoreFileEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionRestoreFragmentBeginEventDataFFI RevisionRestoreFragmentBegin
    {
        get
        {
            fixed (
                _LoreRevisionRestoreFragmentBeginEventData* ptr = &revision_restore_fragment_begin
            )
            {
                return LoreRevisionRestoreFragmentBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionRestoreFragmentProgressEventDataFFI RevisionRestoreFragmentProgress
    {
        get
        {
            fixed (
                _LoreRevisionRestoreFragmentProgressEventData* ptr =
                    &revision_restore_fragment_progress
            )
            {
                return LoreRevisionRestoreFragmentProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionRestoreFragmentEndEventDataFFI RevisionRestoreFragmentEnd
    {
        get
        {
            fixed (_LoreRevisionRestoreFragmentEndEventData* ptr = &revision_restore_fragment_end)
            {
                return LoreRevisionRestoreFragmentEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionRestoreRevisionEventDataFFI RevisionRestoreRevision
    {
        get
        {
            fixed (_LoreRevisionRestoreRevisionEventData* ptr = &revision_restore_revision)
            {
                return LoreRevisionRestoreRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionRestoreSyncBeginEventDataFFI RevisionRestoreSyncBegin
    {
        get
        {
            fixed (_LoreRevisionRestoreSyncBeginEventData* ptr = &revision_restore_sync_begin)
            {
                return LoreRevisionRestoreSyncBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionRestoreSyncEndEventDataFFI RevisionRestoreSyncEnd
    {
        get
        {
            fixed (_LoreRevisionRestoreSyncEndEventData* ptr = &revision_restore_sync_end)
            {
                return LoreRevisionRestoreSyncEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionResolveEventDataFFI RevisionResolve
    {
        get
        {
            fixed (_LoreRevisionResolveEventData* ptr = &revision_resolve)
            {
                return LoreRevisionResolveEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionSyncTargetEventDataFFI RevisionSyncTarget
    {
        get
        {
            fixed (_LoreRevisionSyncTargetEventData* ptr = &revision_sync_target)
            {
                return LoreRevisionSyncTargetEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionSyncFileEventDataFFI RevisionSyncFile
    {
        get
        {
            fixed (_LoreRevisionSyncFileEventData* ptr = &revision_sync_file)
            {
                return LoreRevisionSyncFileEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionSyncProgressEventDataFFI RevisionSyncProgress
    {
        get
        {
            fixed (_LoreRevisionSyncProgressEventData* ptr = &revision_sync_progress)
            {
                return LoreRevisionSyncProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionSyncRevisionEventDataFFI RevisionSyncRevision
    {
        get
        {
            fixed (_LoreRevisionSyncRevisionEventData* ptr = &revision_sync_revision)
            {
                return LoreRevisionSyncRevisionEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionBisectEventDataFFI RevisionBisect
    {
        get
        {
            fixed (_LoreRevisionBisectEventData* ptr = &revision_bisect)
            {
                return LoreRevisionBisectEventDataFFI.From(ptr);
            }
        }
    }
    public LoreNotificationBranchCreatedEventDataFFI NotificationBranchCreated
    {
        get
        {
            fixed (_LoreNotificationBranchCreatedEventData* ptr = &notification_branch_created)
            {
                return LoreNotificationBranchCreatedEventDataFFI.From(ptr);
            }
        }
    }
    public LoreNotificationBranchDeletedEventDataFFI NotificationBranchDeleted
    {
        get
        {
            fixed (_LoreNotificationBranchDeletedEventData* ptr = &notification_branch_deleted)
            {
                return LoreNotificationBranchDeletedEventDataFFI.From(ptr);
            }
        }
    }
    public LoreNotificationBranchPushedEventDataFFI NotificationBranchPushed
    {
        get
        {
            fixed (_LoreNotificationBranchPushedEventData* ptr = &notification_branch_pushed)
            {
                return LoreNotificationBranchPushedEventDataFFI.From(ptr);
            }
        }
    }
    public LoreNotificationResourceLockedEventDataFFI NotificationResourceLocked
    {
        get
        {
            fixed (_LoreNotificationResourceLockedEventData* ptr = &notification_resource_locked)
            {
                return LoreNotificationResourceLockedEventDataFFI.From(ptr);
            }
        }
    }
    public LoreNotificationResourceUnlockedEventDataFFI NotificationResourceUnlocked
    {
        get
        {
            fixed (
                _LoreNotificationResourceUnlockedEventData* ptr = &notification_resource_unlocked
            )
            {
                return LoreNotificationResourceUnlockedEventDataFFI.From(ptr);
            }
        }
    }
    public LoreNotificationSubscribedEventDataFFI NotificationSubscribed
    {
        get
        {
            fixed (_LoreNotificationSubscribedEventData* ptr = &notification_subscribed)
            {
                return LoreNotificationSubscribedEventDataFFI.From(ptr);
            }
        }
    }
    public LoreNotificationUnsubscribedEventDataFFI NotificationUnsubscribed
    {
        get
        {
            fixed (_LoreNotificationUnsubscribedEventData* ptr = &notification_unsubscribed)
            {
                return LoreNotificationUnsubscribedEventDataFFI.From(ptr);
            }
        }
    }
    public LoreSharedStoreCreateEventDataFFI SharedStoreCreate
    {
        get
        {
            fixed (_LoreSharedStoreCreateEventData* ptr = &shared_store_create)
            {
                return LoreSharedStoreCreateEventDataFFI.From(ptr);
            }
        }
    }
    public LoreSharedStoreInfoEventDataFFI SharedStoreInfo
    {
        get
        {
            fixed (_LoreSharedStoreInfoEventData* ptr = &shared_store_info)
            {
                return LoreSharedStoreInfoEventDataFFI.From(ptr);
            }
        }
    }
    public LoreLinkStagedEntryEventDataFFI LinkStagedEntry
    {
        get
        {
            fixed (_LoreLinkStagedEntryEventData* ptr = &link_staged_entry)
            {
                return LoreLinkStagedEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageOpenedEventDataFFI StorageOpened
    {
        get
        {
            fixed (_LoreStorageOpenedEventData* ptr = &storage_opened)
            {
                return LoreStorageOpenedEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStoragePutItemCompleteEventDataFFI StoragePutItemComplete
    {
        get
        {
            fixed (_LoreStoragePutItemCompleteEventData* ptr = &storage_put_item_complete)
            {
                return LoreStoragePutItemCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageGetHeaderEventDataFFI StorageGetHeader
    {
        get
        {
            fixed (_LoreStorageGetHeaderEventData* ptr = &storage_get_header)
            {
                return LoreStorageGetHeaderEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageGetDataEventDataFFI StorageGetData
    {
        get
        {
            fixed (_LoreStorageGetDataEventData* ptr = &storage_get_data)
            {
                return LoreStorageGetDataEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageGetItemCompleteEventDataFFI StorageGetItemComplete
    {
        get
        {
            fixed (_LoreStorageGetItemCompleteEventData* ptr = &storage_get_item_complete)
            {
                return LoreStorageGetItemCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageGetMetadataItemCompleteEventDataFFI StorageGetMetadataItemComplete
    {
        get
        {
            fixed (
                _LoreStorageGetMetadataItemCompleteEventData* ptr =
                    &storage_get_metadata_item_complete
            )
            {
                return LoreStorageGetMetadataItemCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageCopyItemCompleteEventDataFFI StorageCopyItemComplete
    {
        get
        {
            fixed (_LoreStorageCopyItemCompleteEventData* ptr = &storage_copy_item_complete)
            {
                return LoreStorageCopyItemCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageObliterateItemCompleteEventDataFFI StorageObliterateItemComplete
    {
        get
        {
            fixed (
                _LoreStorageObliterateItemCompleteEventData* ptr = &storage_obliterate_item_complete
            )
            {
                return LoreStorageObliterateItemCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageUploadItemCompleteEventDataFFI StorageUploadItemComplete
    {
        get
        {
            fixed (_LoreStorageUploadItemCompleteEventData* ptr = &storage_upload_item_complete)
            {
                return LoreStorageUploadItemCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeLoadedEventDataFFI RevisionTreeLoaded
    {
        get
        {
            fixed (_LoreRevisionTreeLoadedEventData* ptr = &revision_tree_loaded)
            {
                return LoreRevisionTreeLoadedEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeResolvePathCompleteEventDataFFI RevisionTreeResolvePathComplete
    {
        get
        {
            fixed (
                _LoreRevisionTreeResolvePathCompleteEventData* ptr =
                    &revision_tree_resolve_path_complete
            )
            {
                return LoreRevisionTreeResolvePathCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeChildEventDataFFI RevisionTreeChild
    {
        get
        {
            fixed (_LoreRevisionTreeChildEventData* ptr = &revision_tree_child)
            {
                return LoreRevisionTreeChildEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeNodeInfoEventDataFFI RevisionTreeNodeInfo
    {
        get
        {
            fixed (_LoreRevisionTreeNodeInfoEventData* ptr = &revision_tree_node_info)
            {
                return LoreRevisionTreeNodeInfoEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeNodePathEventDataFFI RevisionTreeNodePath
    {
        get
        {
            fixed (_LoreRevisionTreeNodePathEventData* ptr = &revision_tree_node_path)
            {
                return LoreRevisionTreeNodePathEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeAddCompleteEventDataFFI RevisionTreeAddComplete
    {
        get
        {
            fixed (_LoreRevisionTreeAddCompleteEventData* ptr = &revision_tree_add_complete)
            {
                return LoreRevisionTreeAddCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeDeleteCompleteEventDataFFI RevisionTreeDeleteComplete
    {
        get
        {
            fixed (_LoreRevisionTreeDeleteCompleteEventData* ptr = &revision_tree_delete_complete)
            {
                return LoreRevisionTreeDeleteCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeModifyCompleteEventDataFFI RevisionTreeModifyComplete
    {
        get
        {
            fixed (_LoreRevisionTreeModifyCompleteEventData* ptr = &revision_tree_modify_complete)
            {
                return LoreRevisionTreeModifyCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeMoveCompleteEventDataFFI RevisionTreeMoveComplete
    {
        get
        {
            fixed (_LoreRevisionTreeMoveCompleteEventData* ptr = &revision_tree_move_complete)
            {
                return LoreRevisionTreeMoveCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeMetadataSetCompleteEventDataFFI RevisionTreeMetadataSetComplete
    {
        get
        {
            fixed (
                _LoreRevisionTreeMetadataSetCompleteEventData* ptr =
                    &revision_tree_metadata_set_complete
            )
            {
                return LoreRevisionTreeMetadataSetCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeMetadataGetCompleteEventDataFFI RevisionTreeMetadataGetComplete
    {
        get
        {
            fixed (
                _LoreRevisionTreeMetadataGetCompleteEventData* ptr =
                    &revision_tree_metadata_get_complete
            )
            {
                return LoreRevisionTreeMetadataGetCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeCommitCompleteEventDataFFI RevisionTreeCommitComplete
    {
        get
        {
            fixed (_LoreRevisionTreeCommitCompleteEventData* ptr = &revision_tree_commit_complete)
            {
                return LoreRevisionTreeCommitCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeCloseCompleteEventDataFFI RevisionTreeCloseComplete
    {
        get
        {
            fixed (_LoreRevisionTreeCloseCompleteEventData* ptr = &revision_tree_close_complete)
            {
                return LoreRevisionTreeCloseCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeListChildrenBeginEventDataFFI RevisionTreeListChildrenBegin
    {
        get
        {
            fixed (
                _LoreRevisionTreeListChildrenBeginEventData* ptr =
                    &revision_tree_list_children_begin
            )
            {
                return LoreRevisionTreeListChildrenBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreRevisionTreeInfoEventDataFFI RevisionTreeInfo
    {
        get
        {
            fixed (_LoreRevisionTreeInfoEventData* ptr = &revision_tree_info)
            {
                return LoreRevisionTreeInfoEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageMutableLoadItemCompleteEventDataFFI StorageMutableLoadItemComplete
    {
        get
        {
            fixed (
                _LoreStorageMutableLoadItemCompleteEventData* ptr =
                    &storage_mutable_load_item_complete
            )
            {
                return LoreStorageMutableLoadItemCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageMutableStoreItemCompleteEventDataFFI StorageMutableStoreItemComplete
    {
        get
        {
            fixed (
                _LoreStorageMutableStoreItemCompleteEventData* ptr =
                    &storage_mutable_store_item_complete
            )
            {
                return LoreStorageMutableStoreItemCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageMutableCompareAndSwapItemCompleteEventDataFFI StorageMutableCompareAndSwapItemComplete
    {
        get
        {
            fixed (
                _LoreStorageMutableCompareAndSwapItemCompleteEventData* ptr =
                    &storage_mutable_compare_and_swap_item_complete
            )
            {
                return LoreStorageMutableCompareAndSwapItemCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageMutableListEntryEventDataFFI StorageMutableListEntry
    {
        get
        {
            fixed (_LoreStorageMutableListEntryEventData* ptr = &storage_mutable_list_entry)
            {
                return LoreStorageMutableListEntryEventDataFFI.From(ptr);
            }
        }
    }
    public LoreStorageMutableListItemCompleteEventDataFFI StorageMutableListItemComplete
    {
        get
        {
            fixed (
                _LoreStorageMutableListItemCompleteEventData* ptr =
                    &storage_mutable_list_item_complete
            )
            {
                return LoreStorageMutableListItemCompleteEventDataFFI.From(ptr);
            }
        }
    }
    public LoreEvictionBeginEventDataFFI EvictionBegin
    {
        get
        {
            fixed (_LoreEvictionBeginEventData* ptr = &eviction_begin)
            {
                return LoreEvictionBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreEvictionProgressEventDataFFI EvictionProgress
    {
        get
        {
            fixed (_LoreEvictionProgressEventData* ptr = &eviction_progress)
            {
                return LoreEvictionProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreEvictionEndEventDataFFI EvictionEnd
    {
        get
        {
            fixed (_LoreEvictionEndEventData* ptr = &eviction_end)
            {
                return LoreEvictionEndEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCompactionBeginEventDataFFI CompactionBegin
    {
        get
        {
            fixed (_LoreCompactionBeginEventData* ptr = &compaction_begin)
            {
                return LoreCompactionBeginEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCompactionProgressEventDataFFI CompactionProgress
    {
        get
        {
            fixed (_LoreCompactionProgressEventData* ptr = &compaction_progress)
            {
                return LoreCompactionProgressEventDataFFI.From(ptr);
            }
        }
    }
    public LoreCompactionEndEventDataFFI CompactionEnd
    {
        get
        {
            fixed (_LoreCompactionEndEventData* ptr = &compaction_end)
            {
                return LoreCompactionEndEventDataFFI.From(ptr);
            }
        }
    }
}

[StructLayout(LayoutKind.Sequential)]
internal unsafe struct _LoreRepositoryVerifyFragmentMatchEventDataArray
{
    public IntPtr ptr;
    public nuint count;
}

public sealed unsafe class LoreRepositoryVerifyFragmentMatchEventDataArrayFFI : IDisposable
{
    private _LoreRepositoryVerifyFragmentMatchEventDataArray* loreEvent;
    private bool disposed = false;

    private LoreRepositoryVerifyFragmentMatchEventDataArrayFFI(
        _LoreRepositoryVerifyFragmentMatchEventDataArray* input
    )
    {
        loreEvent = input;
    }

    internal static LoreRepositoryVerifyFragmentMatchEventDataArrayFFI From(
        _LoreRepositoryVerifyFragmentMatchEventDataArray* input
    ) => new LoreRepositoryVerifyFragmentMatchEventDataArrayFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed || loreEvent == null)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreRepositoryVerifyFragmentMatchEventData[] Clone()
    {
        VerifyPropertyAccess();
        if (loreEvent->ptr == IntPtr.Zero)
            return Array.Empty<LoreRepositoryVerifyFragmentMatchEventData>();
        if (loreEvent->count == 0)
            return Array.Empty<LoreRepositoryVerifyFragmentMatchEventData>();

        var buffer_view = new ReadOnlySpan<_LoreRepositoryVerifyFragmentMatchEventData>(
            (void*)loreEvent->ptr,
            (int)loreEvent->count
        );

        var events = new LoreRepositoryVerifyFragmentMatchEventData[buffer_view.Length];
        for (int i = 0; i < buffer_view.Length; ++i)
        {
            fixed (_LoreRepositoryVerifyFragmentMatchEventData* ptr = &buffer_view[i])
            {
                events[i] = LoreRepositoryVerifyFragmentMatchEventDataFFI.From(ptr).Clone();
            }
        }
        return events;
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public sealed unsafe class LoreEventFFI : IDisposable
{
    private _LoreEvent* loreEvent;
    private bool disposed = false;

    private LoreEventFFI(_LoreEvent* input)
    {
        loreEvent = input;
    }

    internal static LoreEventFFI From(_LoreEvent* input) => new LoreEventFFI(input);

    private void VerifyPropertyAccess()
    {
        if (disposed)
        {
            throw new ObjectDisposedException(
                "LoreEventFFI can be decoded only inside the event callback handler."
            );
        }
    }

    public LoreEventTag Tag
    {
        get
        {
            VerifyPropertyAccess();
            return loreEvent->Tag;
        }
    }

    public T GetData<T>()
    {
        VerifyPropertyAccess();

        if (typeof(T) == typeof(LoreProgressEventDataFFI) && Tag == LoreEventTag.PROGRESS)
        {
            return (T)(object)loreEvent->Progress;
        }
        if (typeof(T) == typeof(LoreErrorEventDataFFI) && Tag == LoreEventTag.ERROR)
        {
            return (T)(object)loreEvent->Error;
        }
        if (typeof(T) == typeof(LoreCompleteEventDataFFI) && Tag == LoreEventTag.COMPLETE)
        {
            return (T)(object)loreEvent->Complete;
        }
        if (typeof(T) == typeof(LoreMetadataEventDataFFI) && Tag == LoreEventTag.METADATA)
        {
            return (T)(object)loreEvent->Metadata;
        }
        if (typeof(T) == typeof(LoreLogEventDataFFI) && Tag == LoreEventTag.LOG)
        {
            return (T)(object)loreEvent->Log;
        }
        if (typeof(T) == typeof(LoreEndEventDataFFI) && Tag == LoreEventTag.END)
        {
            return (T)(object)loreEvent->End;
        }
        if (typeof(T) == typeof(LoreMaintenanceEventDataFFI) && Tag == LoreEventTag.MAINTENANCE)
        {
            return (T)(object)loreEvent->Maintenance;
        }
        if (typeof(T) == typeof(LoreAuthUrlEventDataFFI) && Tag == LoreEventTag.AUTH_URL)
        {
            return (T)(object)loreEvent->AuthUrl;
        }
        if (typeof(T) == typeof(LoreAuthUserInfoEventDataFFI) && Tag == LoreEventTag.AUTH_USER_INFO)
        {
            return (T)(object)loreEvent->AuthUserInfo;
        }
        if (
            typeof(T) == typeof(LoreAuthUserTokenEventDataFFI)
            && Tag == LoreEventTag.AUTH_USER_TOKEN
        )
        {
            return (T)(object)loreEvent->AuthUserToken;
        }
        if (typeof(T) == typeof(LoreAuthIdentityEventDataFFI) && Tag == LoreEventTag.AUTH_IDENTITY)
        {
            return (T)(object)loreEvent->AuthIdentity;
        }
        if (typeof(T) == typeof(LoreBranchCreateEventDataFFI) && Tag == LoreEventTag.BRANCH_CREATE)
        {
            return (T)(object)loreEvent->BranchCreate;
        }
        if (
            typeof(T) == typeof(LoreBranchMultipleInstanceEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MULTIPLE_INSTANCE
        )
        {
            return (T)(object)loreEvent->BranchMultipleInstance;
        }
        if (
            typeof(T) == typeof(LoreBranchArchiveEventDataFFI)
            && Tag == LoreEventTag.BRANCH_ARCHIVE
        )
        {
            return (T)(object)loreEvent->BranchArchive;
        }
        if (
            typeof(T) == typeof(LoreBranchListBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_LIST_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchListBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchListEntryEventDataFFI)
            && Tag == LoreEventTag.BRANCH_LIST_ENTRY
        )
        {
            return (T)(object)loreEvent->BranchListEntry;
        }
        if (
            typeof(T) == typeof(LoreBranchListEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_LIST_END
        )
        {
            return (T)(object)loreEvent->BranchListEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeAbortBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_ABORT_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchMergeAbortBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeAbortEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_ABORT_END
        )
        {
            return (T)(object)loreEvent->BranchMergeAbortEnd;
        }
        if (typeof(T) == typeof(LoreBranchInfoEventDataFFI) && Tag == LoreEventTag.BRANCH_INFO)
        {
            return (T)(object)loreEvent->BranchInfo;
        }
        if (
            typeof(T) == typeof(LoreBranchDiffBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_DIFF_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchDiffBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchDiffChangeBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_DIFF_CHANGE_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchDiffChangeBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchDiffChangeEventDataFFI)
            && Tag == LoreEventTag.BRANCH_DIFF_CHANGE
        )
        {
            return (T)(object)loreEvent->BranchDiffChange;
        }
        if (
            typeof(T) == typeof(LoreBranchDiffChangeEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_DIFF_CHANGE_END
        )
        {
            return (T)(object)loreEvent->BranchDiffChangeEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchDiffConflictBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_DIFF_CONFLICT_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchDiffConflictBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchDiffConflictEventDataFFI)
            && Tag == LoreEventTag.BRANCH_DIFF_CONFLICT
        )
        {
            return (T)(object)loreEvent->BranchDiffConflict;
        }
        if (
            typeof(T) == typeof(LoreBranchDiffConflictEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_DIFF_CONFLICT_END
        )
        {
            return (T)(object)loreEvent->BranchDiffConflictEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchDiffEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_DIFF_END
        )
        {
            return (T)(object)loreEvent->BranchDiffEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchLatestListEntryEventDataFFI)
            && Tag == LoreEventTag.BRANCH_LATEST_LIST_ENTRY
        )
        {
            return (T)(object)loreEvent->BranchLatestListEntry;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeConflictFileEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_CONFLICT_FILE
        )
        {
            return (T)(object)loreEvent->BranchMergeConflictFile;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeLinkSkippedEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_LINK_SKIPPED
        )
        {
            return (T)(object)loreEvent->BranchMergeLinkSkipped;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeUnresolveFileEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_UNRESOLVE_FILE
        )
        {
            return (T)(object)loreEvent->BranchMergeUnresolveFile;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeUnresolveRevisionEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_UNRESOLVE_REVISION
        )
        {
            return (T)(object)loreEvent->BranchMergeUnresolveRevision;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeIntoFileBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_INTO_FILE_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchMergeIntoFileBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeIntoFileEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_INTO_FILE
        )
        {
            return (T)(object)loreEvent->BranchMergeIntoFile;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeIntoFileEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_INTO_FILE_END
        )
        {
            return (T)(object)loreEvent->BranchMergeIntoFileEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeIntoFragmentBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_INTO_FRAGMENT_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchMergeIntoFragmentBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeIntoFragmentProgressEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_INTO_FRAGMENT_PROGRESS
        )
        {
            return (T)(object)loreEvent->BranchMergeIntoFragmentProgress;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeIntoFragmentEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_INTO_FRAGMENT_END
        )
        {
            return (T)(object)loreEvent->BranchMergeIntoFragmentEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeIntoRevisionEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_INTO_REVISION
        )
        {
            return (T)(object)loreEvent->BranchMergeIntoRevision;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeIntoSyncBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_INTO_SYNC_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchMergeIntoSyncBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeIntoSyncEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_INTO_SYNC_END
        )
        {
            return (T)(object)loreEvent->BranchMergeIntoSyncEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeResolveFileEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_RESOLVE_FILE
        )
        {
            return (T)(object)loreEvent->BranchMergeResolveFile;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeResolveRevisionEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_RESOLVE_REVISION
        )
        {
            return (T)(object)loreEvent->BranchMergeResolveRevision;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeStartBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_START_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchMergeStartBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchMergeStartEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_MERGE_START_END
        )
        {
            return (T)(object)loreEvent->BranchMergeStartEnd;
        }
        if (
            typeof(T) == typeof(LoreCherryPickStartBeginEventDataFFI)
            && Tag == LoreEventTag.CHERRY_PICK_START_BEGIN
        )
        {
            return (T)(object)loreEvent->CherryPickStartBegin;
        }
        if (
            typeof(T) == typeof(LoreCherryPickStartEndEventDataFFI)
            && Tag == LoreEventTag.CHERRY_PICK_START_END
        )
        {
            return (T)(object)loreEvent->CherryPickStartEnd;
        }
        if (
            typeof(T) == typeof(LoreCherryPickAbortBeginEventDataFFI)
            && Tag == LoreEventTag.CHERRY_PICK_ABORT_BEGIN
        )
        {
            return (T)(object)loreEvent->CherryPickAbortBegin;
        }
        if (
            typeof(T) == typeof(LoreCherryPickAbortEndEventDataFFI)
            && Tag == LoreEventTag.CHERRY_PICK_ABORT_END
        )
        {
            return (T)(object)loreEvent->CherryPickAbortEnd;
        }
        if (
            typeof(T) == typeof(LoreCherryPickConflictFileEventDataFFI)
            && Tag == LoreEventTag.CHERRY_PICK_CONFLICT_FILE
        )
        {
            return (T)(object)loreEvent->CherryPickConflictFile;
        }
        if (
            typeof(T) == typeof(LoreCherryPickUnresolveFileEventDataFFI)
            && Tag == LoreEventTag.CHERRY_PICK_UNRESOLVE_FILE
        )
        {
            return (T)(object)loreEvent->CherryPickUnresolveFile;
        }
        if (
            typeof(T) == typeof(LoreCherryPickUnresolveRevisionEventDataFFI)
            && Tag == LoreEventTag.CHERRY_PICK_UNRESOLVE_REVISION
        )
        {
            return (T)(object)loreEvent->CherryPickUnresolveRevision;
        }
        if (
            typeof(T) == typeof(LoreCherryPickResolveFileEventDataFFI)
            && Tag == LoreEventTag.CHERRY_PICK_RESOLVE_FILE
        )
        {
            return (T)(object)loreEvent->CherryPickResolveFile;
        }
        if (
            typeof(T) == typeof(LoreCherryPickResolveRevisionEventDataFFI)
            && Tag == LoreEventTag.CHERRY_PICK_RESOLVE_REVISION
        )
        {
            return (T)(object)loreEvent->CherryPickResolveRevision;
        }
        if (
            typeof(T) == typeof(LoreRevertStartBeginEventDataFFI)
            && Tag == LoreEventTag.REVERT_START_BEGIN
        )
        {
            return (T)(object)loreEvent->RevertStartBegin;
        }
        if (
            typeof(T) == typeof(LoreRevertStartEndEventDataFFI)
            && Tag == LoreEventTag.REVERT_START_END
        )
        {
            return (T)(object)loreEvent->RevertStartEnd;
        }
        if (
            typeof(T) == typeof(LoreRevertAbortBeginEventDataFFI)
            && Tag == LoreEventTag.REVERT_ABORT_BEGIN
        )
        {
            return (T)(object)loreEvent->RevertAbortBegin;
        }
        if (
            typeof(T) == typeof(LoreRevertAbortEndEventDataFFI)
            && Tag == LoreEventTag.REVERT_ABORT_END
        )
        {
            return (T)(object)loreEvent->RevertAbortEnd;
        }
        if (
            typeof(T) == typeof(LoreRevertResolveFileEventDataFFI)
            && Tag == LoreEventTag.REVERT_RESOLVE_FILE
        )
        {
            return (T)(object)loreEvent->RevertResolveFile;
        }
        if (
            typeof(T) == typeof(LoreRevertResolveRevisionEventDataFFI)
            && Tag == LoreEventTag.REVERT_RESOLVE_REVISION
        )
        {
            return (T)(object)loreEvent->RevertResolveRevision;
        }
        if (
            typeof(T) == typeof(LoreRevertConflictFileEventDataFFI)
            && Tag == LoreEventTag.REVERT_CONFLICT_FILE
        )
        {
            return (T)(object)loreEvent->RevertConflictFile;
        }
        if (
            typeof(T) == typeof(LoreRevertUnresolveFileEventDataFFI)
            && Tag == LoreEventTag.REVERT_UNRESOLVE_FILE
        )
        {
            return (T)(object)loreEvent->RevertUnresolveFile;
        }
        if (
            typeof(T) == typeof(LoreRevertUnresolveRevisionEventDataFFI)
            && Tag == LoreEventTag.REVERT_UNRESOLVE_REVISION
        )
        {
            return (T)(object)loreEvent->RevertUnresolveRevision;
        }
        if (
            typeof(T) == typeof(LoreBranchProtectEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PROTECT
        )
        {
            return (T)(object)loreEvent->BranchProtect;
        }
        if (typeof(T) == typeof(LoreBranchPushEventDataFFI) && Tag == LoreEventTag.BRANCH_PUSH)
        {
            return (T)(object)loreEvent->BranchPush;
        }
        if (
            typeof(T) == typeof(LoreBranchPushRevisionUpdateBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PUSH_REVISION_UPDATE_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchPushRevisionUpdateBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchPushRevisionUpdateEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PUSH_REVISION_UPDATE_END
        )
        {
            return (T)(object)loreEvent->BranchPushRevisionUpdateEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchPushFragmentBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PUSH_FRAGMENT_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchPushFragmentBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchPushFragmentProgressEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PUSH_FRAGMENT_PROGRESS
        )
        {
            return (T)(object)loreEvent->BranchPushFragmentProgress;
        }
        if (
            typeof(T) == typeof(LoreBranchPushFragmentEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PUSH_FRAGMENT_END
        )
        {
            return (T)(object)loreEvent->BranchPushFragmentEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchPushBranchCreateBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PUSH_BRANCH_CREATE_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchPushBranchCreateBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchPushBranchCreateEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PUSH_BRANCH_CREATE_END
        )
        {
            return (T)(object)loreEvent->BranchPushBranchCreateEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchPushRevisionPushBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PUSH_REVISION_PUSH_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchPushRevisionPushBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchPushRevisionPushUpdateEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PUSH_REVISION_PUSH_UPDATE
        )
        {
            return (T)(object)loreEvent->BranchPushRevisionPushUpdate;
        }
        if (
            typeof(T) == typeof(LoreBranchPushRevisionPushEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_PUSH_REVISION_PUSH_END
        )
        {
            return (T)(object)loreEvent->BranchPushRevisionPushEnd;
        }
        if (typeof(T) == typeof(LoreBranchResetEventDataFFI) && Tag == LoreEventTag.BRANCH_RESET)
        {
            return (T)(object)loreEvent->BranchReset;
        }
        if (
            typeof(T) == typeof(LoreBranchSwitchBeginEventDataFFI)
            && Tag == LoreEventTag.BRANCH_SWITCH_BEGIN
        )
        {
            return (T)(object)loreEvent->BranchSwitchBegin;
        }
        if (
            typeof(T) == typeof(LoreBranchSwitchEndEventDataFFI)
            && Tag == LoreEventTag.BRANCH_SWITCH_END
        )
        {
            return (T)(object)loreEvent->BranchSwitchEnd;
        }
        if (
            typeof(T) == typeof(LoreBranchUnprotectEventDataFFI)
            && Tag == LoreEventTag.BRANCH_UNPROTECT
        )
        {
            return (T)(object)loreEvent->BranchUnprotect;
        }
        if (typeof(T) == typeof(LoreFileInfoEventDataFFI) && Tag == LoreEventTag.FILE_INFO)
        {
            return (T)(object)loreEvent->FileInfo;
        }
        if (typeof(T) == typeof(LoreFileDiffEventDataFFI) && Tag == LoreEventTag.FILE_DIFF)
        {
            return (T)(object)loreEvent->FileDiff;
        }
        if (typeof(T) == typeof(LoreFileHashEventDataFFI) && Tag == LoreEventTag.FILE_HASH)
        {
            return (T)(object)loreEvent->FileHash;
        }
        if (typeof(T) == typeof(LoreFileHistoryEventDataFFI) && Tag == LoreEventTag.FILE_HISTORY)
        {
            return (T)(object)loreEvent->FileHistory;
        }
        if (typeof(T) == typeof(LoreFileWriteEventDataFFI) && Tag == LoreEventTag.FILE_WRITE)
        {
            return (T)(object)loreEvent->FileWrite;
        }
        if (
            typeof(T) == typeof(LoreFileObliterateEventDataFFI)
            && Tag == LoreEventTag.FILE_OBLITERATE
        )
        {
            return (T)(object)loreEvent->FileObliterate;
        }
        if (typeof(T) == typeof(LoreFileDumpEventDataFFI) && Tag == LoreEventTag.FILE_DUMP)
        {
            return (T)(object)loreEvent->FileDump;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyAddBeginEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_ADD_BEGIN
        )
        {
            return (T)(object)loreEvent->FileDependencyAddBegin;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyAddEntryEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_ADD_ENTRY
        )
        {
            return (T)(object)loreEvent->FileDependencyAddEntry;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyAddEndEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_ADD_END
        )
        {
            return (T)(object)loreEvent->FileDependencyAddEnd;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyRemoveBeginEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_REMOVE_BEGIN
        )
        {
            return (T)(object)loreEvent->FileDependencyRemoveBegin;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyRemoveEntryEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_REMOVE_ENTRY
        )
        {
            return (T)(object)loreEvent->FileDependencyRemoveEntry;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyRemoveEndEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_REMOVE_END
        )
        {
            return (T)(object)loreEvent->FileDependencyRemoveEnd;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyListBeginEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_LIST_BEGIN
        )
        {
            return (T)(object)loreEvent->FileDependencyListBegin;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyListFileEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_LIST_FILE
        )
        {
            return (T)(object)loreEvent->FileDependencyListFile;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyListEntryEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_LIST_ENTRY
        )
        {
            return (T)(object)loreEvent->FileDependencyListEntry;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyListFileEndEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_LIST_FILE_END
        )
        {
            return (T)(object)loreEvent->FileDependencyListFileEnd;
        }
        if (
            typeof(T) == typeof(LoreFileDependencyListEndEventDataFFI)
            && Tag == LoreEventTag.FILE_DEPENDENCY_LIST_END
        )
        {
            return (T)(object)loreEvent->FileDependencyListEnd;
        }
        if (
            typeof(T) == typeof(LoreFileResetBeginEventDataFFI)
            && Tag == LoreEventTag.FILE_RESET_BEGIN
        )
        {
            return (T)(object)loreEvent->FileResetBegin;
        }
        if (
            typeof(T) == typeof(LoreFileResetProgressEventDataFFI)
            && Tag == LoreEventTag.FILE_RESET_PROGRESS
        )
        {
            return (T)(object)loreEvent->FileResetProgress;
        }
        if (typeof(T) == typeof(LoreFileResetEndEventDataFFI) && Tag == LoreEventTag.FILE_RESET_END)
        {
            return (T)(object)loreEvent->FileResetEnd;
        }
        if (
            typeof(T) == typeof(LoreFileResetFileEventDataFFI)
            && Tag == LoreEventTag.FILE_RESET_FILE
        )
        {
            return (T)(object)loreEvent->FileResetFile;
        }
        if (
            typeof(T) == typeof(LoreFilterExcludeEventDataFFI)
            && Tag == LoreEventTag.FILTER_EXCLUDE
        )
        {
            return (T)(object)loreEvent->FilterExclude;
        }
        if (
            typeof(T) == typeof(LoreFileStageBeginEventDataFFI)
            && Tag == LoreEventTag.FILE_STAGE_BEGIN
        )
        {
            return (T)(object)loreEvent->FileStageBegin;
        }
        if (
            typeof(T) == typeof(LoreFileStageProgressEventDataFFI)
            && Tag == LoreEventTag.FILE_STAGE_PROGRESS
        )
        {
            return (T)(object)loreEvent->FileStageProgress;
        }
        if (typeof(T) == typeof(LoreFileStageEndEventDataFFI) && Tag == LoreEventTag.FILE_STAGE_END)
        {
            return (T)(object)loreEvent->FileStageEnd;
        }
        if (
            typeof(T) == typeof(LoreFileStageRevisionEventDataFFI)
            && Tag == LoreEventTag.FILE_STAGE_REVISION
        )
        {
            return (T)(object)loreEvent->FileStageRevision;
        }
        if (
            typeof(T) == typeof(LoreFileStageFileEventDataFFI)
            && Tag == LoreEventTag.FILE_STAGE_FILE
        )
        {
            return (T)(object)loreEvent->FileStageFile;
        }
        if (
            typeof(T) == typeof(LoreFileUnstageBeginEventDataFFI)
            && Tag == LoreEventTag.FILE_UNSTAGE_BEGIN
        )
        {
            return (T)(object)loreEvent->FileUnstageBegin;
        }
        if (
            typeof(T) == typeof(LoreFileUnstageProgressEventDataFFI)
            && Tag == LoreEventTag.FILE_UNSTAGE_PROGRESS
        )
        {
            return (T)(object)loreEvent->FileUnstageProgress;
        }
        if (
            typeof(T) == typeof(LoreFileUnstageEndEventDataFFI)
            && Tag == LoreEventTag.FILE_UNSTAGE_END
        )
        {
            return (T)(object)loreEvent->FileUnstageEnd;
        }
        if (
            typeof(T) == typeof(LoreFileUnstageRevisionEventDataFFI)
            && Tag == LoreEventTag.FILE_UNSTAGE_REVISION
        )
        {
            return (T)(object)loreEvent->FileUnstageRevision;
        }
        if (
            typeof(T) == typeof(LoreFileUnstageFileEventDataFFI)
            && Tag == LoreEventTag.FILE_UNSTAGE_FILE
        )
        {
            return (T)(object)loreEvent->FileUnstageFile;
        }
        if (
            typeof(T) == typeof(LoreFragmentWriteEventDataFFI)
            && Tag == LoreEventTag.FRAGMENT_WRITE
        )
        {
            return (T)(object)loreEvent->FragmentWrite;
        }
        if (typeof(T) == typeof(LoreLayerAddEventDataFFI) && Tag == LoreEventTag.LAYER_ADD)
        {
            return (T)(object)loreEvent->LayerAdd;
        }
        if (typeof(T) == typeof(LoreLayerEntryEventDataFFI) && Tag == LoreEventTag.LAYER_ENTRY)
        {
            return (T)(object)loreEvent->LayerEntry;
        }
        if (typeof(T) == typeof(LoreLayerRemoveEventDataFFI) && Tag == LoreEventTag.LAYER_REMOVE)
        {
            return (T)(object)loreEvent->LayerRemove;
        }
        if (
            typeof(T) == typeof(LoreLayerStagedEntryEventDataFFI)
            && Tag == LoreEventTag.LAYER_STAGED_ENTRY
        )
        {
            return (T)(object)loreEvent->LayerStagedEntry;
        }
        if (typeof(T) == typeof(LoreLinkChangeEventDataFFI) && Tag == LoreEventTag.LINK_CHANGE)
        {
            return (T)(object)loreEvent->LinkChange;
        }
        if (typeof(T) == typeof(LoreLinkEntryEventDataFFI) && Tag == LoreEventTag.LINK_ENTRY)
        {
            return (T)(object)loreEvent->LinkEntry;
        }
        if (
            typeof(T) == typeof(LoreLockFileAcquireBeginEventDataFFI)
            && Tag == LoreEventTag.LOCK_FILE_ACQUIRE_BEGIN
        )
        {
            return (T)(object)loreEvent->LockFileAcquireBegin;
        }
        if (
            typeof(T) == typeof(LoreLockFileAcquireEventDataFFI)
            && Tag == LoreEventTag.LOCK_FILE_ACQUIRE
        )
        {
            return (T)(object)loreEvent->LockFileAcquire;
        }
        if (
            typeof(T) == typeof(LoreLockFileStatusBeginEventDataFFI)
            && Tag == LoreEventTag.LOCK_FILE_STATUS_BEGIN
        )
        {
            return (T)(object)loreEvent->LockFileStatusBegin;
        }
        if (
            typeof(T) == typeof(LoreLockFileStatusEventDataFFI)
            && Tag == LoreEventTag.LOCK_FILE_STATUS
        )
        {
            return (T)(object)loreEvent->LockFileStatus;
        }
        if (
            typeof(T) == typeof(LoreLockFileQueryBeginEventDataFFI)
            && Tag == LoreEventTag.LOCK_FILE_QUERY_BEGIN
        )
        {
            return (T)(object)loreEvent->LockFileQueryBegin;
        }
        if (
            typeof(T) == typeof(LoreLockFileQueryEventDataFFI)
            && Tag == LoreEventTag.LOCK_FILE_QUERY
        )
        {
            return (T)(object)loreEvent->LockFileQuery;
        }
        if (
            typeof(T) == typeof(LoreLockFileReleaseBeginEventDataFFI)
            && Tag == LoreEventTag.LOCK_FILE_RELEASE_BEGIN
        )
        {
            return (T)(object)loreEvent->LockFileReleaseBegin;
        }
        if (
            typeof(T) == typeof(LoreLockFileReleaseEventDataFFI)
            && Tag == LoreEventTag.LOCK_FILE_RELEASE
        )
        {
            return (T)(object)loreEvent->LockFileRelease;
        }
        if (
            typeof(T) == typeof(LoreMetadataClearFileEventDataFFI)
            && Tag == LoreEventTag.METADATA_CLEAR_FILE
        )
        {
            return (T)(object)loreEvent->MetadataClearFile;
        }
        if (
            typeof(T) == typeof(LoreMetadataClearRevisionEventDataFFI)
            && Tag == LoreEventTag.METADATA_CLEAR_REVISION
        )
        {
            return (T)(object)loreEvent->MetadataClearRevision;
        }
        if (typeof(T) == typeof(LorePathIgnoreEventDataFFI) && Tag == LoreEventTag.PATH_IGNORE)
        {
            return (T)(object)loreEvent->PathIgnore;
        }
        if (
            typeof(T) == typeof(LoreRepositoryCreateEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_CREATE
        )
        {
            return (T)(object)loreEvent->RepositoryCreate;
        }
        if (
            typeof(T) == typeof(LoreRepositoryCloneBeginEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_CLONE_BEGIN
        )
        {
            return (T)(object)loreEvent->RepositoryCloneBegin;
        }
        if (
            typeof(T) == typeof(LoreRepositoryCloneProgressEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_CLONE_PROGRESS
        )
        {
            return (T)(object)loreEvent->RepositoryCloneProgress;
        }
        if (
            typeof(T) == typeof(LoreRepositoryCloneEndEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_CLONE_END
        )
        {
            return (T)(object)loreEvent->RepositoryCloneEnd;
        }
        if (
            typeof(T) == typeof(LoreDependencyResolveBeginEventDataFFI)
            && Tag == LoreEventTag.DEPENDENCY_RESOLVE_BEGIN
        )
        {
            return (T)(object)loreEvent->DependencyResolveBegin;
        }
        if (
            typeof(T) == typeof(LoreDependencyResolveItemEventDataFFI)
            && Tag == LoreEventTag.DEPENDENCY_RESOLVE_ITEM
        )
        {
            return (T)(object)loreEvent->DependencyResolveItem;
        }
        if (
            typeof(T) == typeof(LoreDependencyResolveEndEventDataFFI)
            && Tag == LoreEventTag.DEPENDENCY_RESOLVE_END
        )
        {
            return (T)(object)loreEvent->DependencyResolveEnd;
        }
        if (
            typeof(T) == typeof(LoreRepositoryDataEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_DATA
        )
        {
            return (T)(object)loreEvent->RepositoryData;
        }
        if (
            typeof(T) == typeof(LoreRepositoryConfigGetEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_CONFIG_GET
        )
        {
            return (T)(object)loreEvent->RepositoryConfigGet;
        }
        if (
            typeof(T) == typeof(LoreRepositoryDumpBeginEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_DUMP_BEGIN
        )
        {
            return (T)(object)loreEvent->RepositoryDumpBegin;
        }
        if (
            typeof(T) == typeof(LoreRepositoryDumpEndEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_DUMP_END
        )
        {
            return (T)(object)loreEvent->RepositoryDumpEnd;
        }
        if (
            typeof(T) == typeof(LoreRepositoryListEntryEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_LIST_ENTRY
        )
        {
            return (T)(object)loreEvent->RepositoryListEntry;
        }
        if (
            typeof(T) == typeof(LoreRepositoryInstanceEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_INSTANCE
        )
        {
            return (T)(object)loreEvent->RepositoryInstance;
        }
        if (
            typeof(T) == typeof(LoreRepositoryVerifyStateBeginEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_VERIFY_STATE_BEGIN
        )
        {
            return (T)(object)loreEvent->RepositoryVerifyStateBegin;
        }
        if (
            typeof(T) == typeof(LoreRepositoryVerifyStateEndEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_VERIFY_STATE_END
        )
        {
            return (T)(object)loreEvent->RepositoryVerifyStateEnd;
        }
        if (
            typeof(T) == typeof(LoreRepositoryVerifyFragmentEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_VERIFY_FRAGMENT
        )
        {
            return (T)(object)loreEvent->RepositoryVerifyFragment;
        }
        if (
            typeof(T) == typeof(LoreRepositoryVerifyFragmentMatchEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_VERIFY_FRAGMENT_MATCH
        )
        {
            return (T)(object)loreEvent->RepositoryVerifyFragmentMatch;
        }
        if (
            typeof(T) == typeof(LoreRepositoryVerifyFragmentRemoteEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_VERIFY_FRAGMENT_REMOTE
        )
        {
            return (T)(object)loreEvent->RepositoryVerifyFragmentRemote;
        }
        if (
            typeof(T) == typeof(LoreRepositoryStateDumpEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_STATE_DUMP
        )
        {
            return (T)(object)loreEvent->RepositoryStateDump;
        }
        if (
            typeof(T) == typeof(LoreRepositoryStateDumpNodeEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_STATE_DUMP_NODE
        )
        {
            return (T)(object)loreEvent->RepositoryStateDumpNode;
        }
        if (
            typeof(T) == typeof(LoreRepositoryStatusRevisionEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_STATUS_REVISION
        )
        {
            return (T)(object)loreEvent->RepositoryStatusRevision;
        }
        if (
            typeof(T) == typeof(LoreRepositoryStatusFileEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_STATUS_FILE
        )
        {
            return (T)(object)loreEvent->RepositoryStatusFile;
        }
        if (
            typeof(T) == typeof(LoreRepositoryStatusCountEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_STATUS_COUNT
        )
        {
            return (T)(object)loreEvent->RepositoryStatusCount;
        }
        if (
            typeof(T) == typeof(LoreRepositoryStatusSummaryEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_STATUS_SUMMARY
        )
        {
            return (T)(object)loreEvent->RepositoryStatusSummary;
        }
        if (
            typeof(T) == typeof(LoreRepositoryStoreImmutableQueryEventDataFFI)
            && Tag == LoreEventTag.REPOSITORY_STORE_IMMUTABLE_QUERY
        )
        {
            return (T)(object)loreEvent->RepositoryStoreImmutableQuery;
        }
        if (
            typeof(T) == typeof(LoreRevisionCommitBeginEventDataFFI)
            && Tag == LoreEventTag.REVISION_COMMIT_BEGIN
        )
        {
            return (T)(object)loreEvent->RevisionCommitBegin;
        }
        if (
            typeof(T) == typeof(LoreRevisionCommitProgressEventDataFFI)
            && Tag == LoreEventTag.REVISION_COMMIT_PROGRESS
        )
        {
            return (T)(object)loreEvent->RevisionCommitProgress;
        }
        if (
            typeof(T) == typeof(LoreRevisionCommitEndEventDataFFI)
            && Tag == LoreEventTag.REVISION_COMMIT_END
        )
        {
            return (T)(object)loreEvent->RevisionCommitEnd;
        }
        if (
            typeof(T) == typeof(LoreRevisionCommitRevisionEventDataFFI)
            && Tag == LoreEventTag.REVISION_COMMIT_REVISION
        )
        {
            return (T)(object)loreEvent->RevisionCommitRevision;
        }
        if (typeof(T) == typeof(LoreRevisionInfoEventDataFFI) && Tag == LoreEventTag.REVISION_INFO)
        {
            return (T)(object)loreEvent->RevisionInfo;
        }
        if (
            typeof(T) == typeof(LoreRevisionInfoDeltaEventDataFFI)
            && Tag == LoreEventTag.REVISION_INFO_DELTA
        )
        {
            return (T)(object)loreEvent->RevisionInfoDelta;
        }
        if (
            typeof(T) == typeof(LoreRevisionDiffFileEventDataFFI)
            && Tag == LoreEventTag.REVISION_DIFF_FILE
        )
        {
            return (T)(object)loreEvent->RevisionDiffFile;
        }
        if (typeof(T) == typeof(LoreRevisionFindEventDataFFI) && Tag == LoreEventTag.REVISION_FIND)
        {
            return (T)(object)loreEvent->RevisionFind;
        }
        if (
            typeof(T) == typeof(LoreRevisionHistoryEventDataFFI)
            && Tag == LoreEventTag.REVISION_HISTORY
        )
        {
            return (T)(object)loreEvent->RevisionHistory;
        }
        if (
            typeof(T) == typeof(LoreRevisionHistoryEntryEventDataFFI)
            && Tag == LoreEventTag.REVISION_HISTORY_ENTRY
        )
        {
            return (T)(object)loreEvent->RevisionHistoryEntry;
        }
        if (
            typeof(T) == typeof(LoreRevisionRestoreFileBeginEventDataFFI)
            && Tag == LoreEventTag.REVISION_RESTORE_FILE_BEGIN
        )
        {
            return (T)(object)loreEvent->RevisionRestoreFileBegin;
        }
        if (
            typeof(T) == typeof(LoreRevisionRestoreFileEventDataFFI)
            && Tag == LoreEventTag.REVISION_RESTORE_FILE
        )
        {
            return (T)(object)loreEvent->RevisionRestoreFile;
        }
        if (
            typeof(T) == typeof(LoreRevisionRestoreFileEndEventDataFFI)
            && Tag == LoreEventTag.REVISION_RESTORE_FILE_END
        )
        {
            return (T)(object)loreEvent->RevisionRestoreFileEnd;
        }
        if (
            typeof(T) == typeof(LoreRevisionRestoreFragmentBeginEventDataFFI)
            && Tag == LoreEventTag.REVISION_RESTORE_FRAGMENT_BEGIN
        )
        {
            return (T)(object)loreEvent->RevisionRestoreFragmentBegin;
        }
        if (
            typeof(T) == typeof(LoreRevisionRestoreFragmentProgressEventDataFFI)
            && Tag == LoreEventTag.REVISION_RESTORE_FRAGMENT_PROGRESS
        )
        {
            return (T)(object)loreEvent->RevisionRestoreFragmentProgress;
        }
        if (
            typeof(T) == typeof(LoreRevisionRestoreFragmentEndEventDataFFI)
            && Tag == LoreEventTag.REVISION_RESTORE_FRAGMENT_END
        )
        {
            return (T)(object)loreEvent->RevisionRestoreFragmentEnd;
        }
        if (
            typeof(T) == typeof(LoreRevisionRestoreRevisionEventDataFFI)
            && Tag == LoreEventTag.REVISION_RESTORE_REVISION
        )
        {
            return (T)(object)loreEvent->RevisionRestoreRevision;
        }
        if (
            typeof(T) == typeof(LoreRevisionRestoreSyncBeginEventDataFFI)
            && Tag == LoreEventTag.REVISION_RESTORE_SYNC_BEGIN
        )
        {
            return (T)(object)loreEvent->RevisionRestoreSyncBegin;
        }
        if (
            typeof(T) == typeof(LoreRevisionRestoreSyncEndEventDataFFI)
            && Tag == LoreEventTag.REVISION_RESTORE_SYNC_END
        )
        {
            return (T)(object)loreEvent->RevisionRestoreSyncEnd;
        }
        if (
            typeof(T) == typeof(LoreRevisionResolveEventDataFFI)
            && Tag == LoreEventTag.REVISION_RESOLVE
        )
        {
            return (T)(object)loreEvent->RevisionResolve;
        }
        if (
            typeof(T) == typeof(LoreRevisionSyncTargetEventDataFFI)
            && Tag == LoreEventTag.REVISION_SYNC_TARGET
        )
        {
            return (T)(object)loreEvent->RevisionSyncTarget;
        }
        if (
            typeof(T) == typeof(LoreRevisionSyncFileEventDataFFI)
            && Tag == LoreEventTag.REVISION_SYNC_FILE
        )
        {
            return (T)(object)loreEvent->RevisionSyncFile;
        }
        if (
            typeof(T) == typeof(LoreRevisionSyncProgressEventDataFFI)
            && Tag == LoreEventTag.REVISION_SYNC_PROGRESS
        )
        {
            return (T)(object)loreEvent->RevisionSyncProgress;
        }
        if (
            typeof(T) == typeof(LoreRevisionSyncRevisionEventDataFFI)
            && Tag == LoreEventTag.REVISION_SYNC_REVISION
        )
        {
            return (T)(object)loreEvent->RevisionSyncRevision;
        }
        if (
            typeof(T) == typeof(LoreRevisionBisectEventDataFFI)
            && Tag == LoreEventTag.REVISION_BISECT
        )
        {
            return (T)(object)loreEvent->RevisionBisect;
        }
        if (
            typeof(T) == typeof(LoreNotificationBranchCreatedEventDataFFI)
            && Tag == LoreEventTag.NOTIFICATION_BRANCH_CREATED
        )
        {
            return (T)(object)loreEvent->NotificationBranchCreated;
        }
        if (
            typeof(T) == typeof(LoreNotificationBranchDeletedEventDataFFI)
            && Tag == LoreEventTag.NOTIFICATION_BRANCH_DELETED
        )
        {
            return (T)(object)loreEvent->NotificationBranchDeleted;
        }
        if (
            typeof(T) == typeof(LoreNotificationBranchPushedEventDataFFI)
            && Tag == LoreEventTag.NOTIFICATION_BRANCH_PUSHED
        )
        {
            return (T)(object)loreEvent->NotificationBranchPushed;
        }
        if (
            typeof(T) == typeof(LoreNotificationResourceLockedEventDataFFI)
            && Tag == LoreEventTag.NOTIFICATION_RESOURCE_LOCKED
        )
        {
            return (T)(object)loreEvent->NotificationResourceLocked;
        }
        if (
            typeof(T) == typeof(LoreNotificationResourceUnlockedEventDataFFI)
            && Tag == LoreEventTag.NOTIFICATION_RESOURCE_UNLOCKED
        )
        {
            return (T)(object)loreEvent->NotificationResourceUnlocked;
        }
        if (
            typeof(T) == typeof(LoreNotificationSubscribedEventDataFFI)
            && Tag == LoreEventTag.NOTIFICATION_SUBSCRIBED
        )
        {
            return (T)(object)loreEvent->NotificationSubscribed;
        }
        if (
            typeof(T) == typeof(LoreNotificationUnsubscribedEventDataFFI)
            && Tag == LoreEventTag.NOTIFICATION_UNSUBSCRIBED
        )
        {
            return (T)(object)loreEvent->NotificationUnsubscribed;
        }
        if (
            typeof(T) == typeof(LoreSharedStoreCreateEventDataFFI)
            && Tag == LoreEventTag.SHARED_STORE_CREATE
        )
        {
            return (T)(object)loreEvent->SharedStoreCreate;
        }
        if (
            typeof(T) == typeof(LoreSharedStoreInfoEventDataFFI)
            && Tag == LoreEventTag.SHARED_STORE_INFO
        )
        {
            return (T)(object)loreEvent->SharedStoreInfo;
        }
        if (
            typeof(T) == typeof(LoreLinkStagedEntryEventDataFFI)
            && Tag == LoreEventTag.LINK_STAGED_ENTRY
        )
        {
            return (T)(object)loreEvent->LinkStagedEntry;
        }
        if (
            typeof(T) == typeof(LoreStorageOpenedEventDataFFI)
            && Tag == LoreEventTag.STORAGE_OPENED
        )
        {
            return (T)(object)loreEvent->StorageOpened;
        }
        if (
            typeof(T) == typeof(LoreStoragePutItemCompleteEventDataFFI)
            && Tag == LoreEventTag.STORAGE_PUT_ITEM_COMPLETE
        )
        {
            return (T)(object)loreEvent->StoragePutItemComplete;
        }
        if (
            typeof(T) == typeof(LoreStorageGetHeaderEventDataFFI)
            && Tag == LoreEventTag.STORAGE_GET_HEADER
        )
        {
            return (T)(object)loreEvent->StorageGetHeader;
        }
        if (
            typeof(T) == typeof(LoreStorageGetDataEventDataFFI)
            && Tag == LoreEventTag.STORAGE_GET_DATA
        )
        {
            return (T)(object)loreEvent->StorageGetData;
        }
        if (
            typeof(T) == typeof(LoreStorageGetItemCompleteEventDataFFI)
            && Tag == LoreEventTag.STORAGE_GET_ITEM_COMPLETE
        )
        {
            return (T)(object)loreEvent->StorageGetItemComplete;
        }
        if (
            typeof(T) == typeof(LoreStorageGetMetadataItemCompleteEventDataFFI)
            && Tag == LoreEventTag.STORAGE_GET_METADATA_ITEM_COMPLETE
        )
        {
            return (T)(object)loreEvent->StorageGetMetadataItemComplete;
        }
        if (
            typeof(T) == typeof(LoreStorageCopyItemCompleteEventDataFFI)
            && Tag == LoreEventTag.STORAGE_COPY_ITEM_COMPLETE
        )
        {
            return (T)(object)loreEvent->StorageCopyItemComplete;
        }
        if (
            typeof(T) == typeof(LoreStorageObliterateItemCompleteEventDataFFI)
            && Tag == LoreEventTag.STORAGE_OBLITERATE_ITEM_COMPLETE
        )
        {
            return (T)(object)loreEvent->StorageObliterateItemComplete;
        }
        if (
            typeof(T) == typeof(LoreStorageUploadItemCompleteEventDataFFI)
            && Tag == LoreEventTag.STORAGE_UPLOAD_ITEM_COMPLETE
        )
        {
            return (T)(object)loreEvent->StorageUploadItemComplete;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeLoadedEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_LOADED
        )
        {
            return (T)(object)loreEvent->RevisionTreeLoaded;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeResolvePathCompleteEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_RESOLVE_PATH_COMPLETE
        )
        {
            return (T)(object)loreEvent->RevisionTreeResolvePathComplete;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeChildEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_CHILD
        )
        {
            return (T)(object)loreEvent->RevisionTreeChild;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeNodeInfoEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_NODE_INFO
        )
        {
            return (T)(object)loreEvent->RevisionTreeNodeInfo;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeNodePathEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_NODE_PATH
        )
        {
            return (T)(object)loreEvent->RevisionTreeNodePath;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeAddCompleteEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_ADD_COMPLETE
        )
        {
            return (T)(object)loreEvent->RevisionTreeAddComplete;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeDeleteCompleteEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_DELETE_COMPLETE
        )
        {
            return (T)(object)loreEvent->RevisionTreeDeleteComplete;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeModifyCompleteEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_MODIFY_COMPLETE
        )
        {
            return (T)(object)loreEvent->RevisionTreeModifyComplete;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeMoveCompleteEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_MOVE_COMPLETE
        )
        {
            return (T)(object)loreEvent->RevisionTreeMoveComplete;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeMetadataSetCompleteEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_METADATA_SET_COMPLETE
        )
        {
            return (T)(object)loreEvent->RevisionTreeMetadataSetComplete;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeMetadataGetCompleteEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_METADATA_GET_COMPLETE
        )
        {
            return (T)(object)loreEvent->RevisionTreeMetadataGetComplete;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeCommitCompleteEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_COMMIT_COMPLETE
        )
        {
            return (T)(object)loreEvent->RevisionTreeCommitComplete;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeCloseCompleteEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_CLOSE_COMPLETE
        )
        {
            return (T)(object)loreEvent->RevisionTreeCloseComplete;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeListChildrenBeginEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_LIST_CHILDREN_BEGIN
        )
        {
            return (T)(object)loreEvent->RevisionTreeListChildrenBegin;
        }
        if (
            typeof(T) == typeof(LoreRevisionTreeInfoEventDataFFI)
            && Tag == LoreEventTag.REVISION_TREE_INFO
        )
        {
            return (T)(object)loreEvent->RevisionTreeInfo;
        }
        if (
            typeof(T) == typeof(LoreStorageMutableLoadItemCompleteEventDataFFI)
            && Tag == LoreEventTag.STORAGE_MUTABLE_LOAD_ITEM_COMPLETE
        )
        {
            return (T)(object)loreEvent->StorageMutableLoadItemComplete;
        }
        if (
            typeof(T) == typeof(LoreStorageMutableStoreItemCompleteEventDataFFI)
            && Tag == LoreEventTag.STORAGE_MUTABLE_STORE_ITEM_COMPLETE
        )
        {
            return (T)(object)loreEvent->StorageMutableStoreItemComplete;
        }
        if (
            typeof(T) == typeof(LoreStorageMutableCompareAndSwapItemCompleteEventDataFFI)
            && Tag == LoreEventTag.STORAGE_MUTABLE_COMPARE_AND_SWAP_ITEM_COMPLETE
        )
        {
            return (T)(object)loreEvent->StorageMutableCompareAndSwapItemComplete;
        }
        if (
            typeof(T) == typeof(LoreStorageMutableListEntryEventDataFFI)
            && Tag == LoreEventTag.STORAGE_MUTABLE_LIST_ENTRY
        )
        {
            return (T)(object)loreEvent->StorageMutableListEntry;
        }
        if (
            typeof(T) == typeof(LoreStorageMutableListItemCompleteEventDataFFI)
            && Tag == LoreEventTag.STORAGE_MUTABLE_LIST_ITEM_COMPLETE
        )
        {
            return (T)(object)loreEvent->StorageMutableListItemComplete;
        }
        if (
            typeof(T) == typeof(LoreEvictionBeginEventDataFFI)
            && Tag == LoreEventTag.EVICTION_BEGIN
        )
        {
            return (T)(object)loreEvent->EvictionBegin;
        }
        if (
            typeof(T) == typeof(LoreEvictionProgressEventDataFFI)
            && Tag == LoreEventTag.EVICTION_PROGRESS
        )
        {
            return (T)(object)loreEvent->EvictionProgress;
        }
        if (typeof(T) == typeof(LoreEvictionEndEventDataFFI) && Tag == LoreEventTag.EVICTION_END)
        {
            return (T)(object)loreEvent->EvictionEnd;
        }
        if (
            typeof(T) == typeof(LoreCompactionBeginEventDataFFI)
            && Tag == LoreEventTag.COMPACTION_BEGIN
        )
        {
            return (T)(object)loreEvent->CompactionBegin;
        }
        if (
            typeof(T) == typeof(LoreCompactionProgressEventDataFFI)
            && Tag == LoreEventTag.COMPACTION_PROGRESS
        )
        {
            return (T)(object)loreEvent->CompactionProgress;
        }
        if (
            typeof(T) == typeof(LoreCompactionEndEventDataFFI)
            && Tag == LoreEventTag.COMPACTION_END
        )
        {
            return (T)(object)loreEvent->CompactionEnd;
        }

        throw new InvalidOperationException(
            $"Type {typeof(T).Name} does not match this event's tag."
        );
    }

    public LoreEvent Clone()
    {
        VerifyPropertyAccess();

        if (Tag == LoreEventTag.PROGRESS)
        {
            return GetData<LoreProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.ERROR)
        {
            return GetData<LoreErrorEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.COMPLETE)
        {
            return GetData<LoreCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.METADATA)
        {
            return GetData<LoreMetadataEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LOG)
        {
            return GetData<LoreLogEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.END)
        {
            return GetData<LoreEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.MAINTENANCE)
        {
            return GetData<LoreMaintenanceEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.AUTH_URL)
        {
            return GetData<LoreAuthUrlEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.AUTH_USER_INFO)
        {
            return GetData<LoreAuthUserInfoEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.AUTH_USER_TOKEN)
        {
            return GetData<LoreAuthUserTokenEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.AUTH_IDENTITY)
        {
            return GetData<LoreAuthIdentityEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_CREATE)
        {
            return GetData<LoreBranchCreateEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MULTIPLE_INSTANCE)
        {
            return GetData<LoreBranchMultipleInstanceEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_ARCHIVE)
        {
            return GetData<LoreBranchArchiveEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_LIST_BEGIN)
        {
            return GetData<LoreBranchListBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_LIST_ENTRY)
        {
            return GetData<LoreBranchListEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_LIST_END)
        {
            return GetData<LoreBranchListEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_ABORT_BEGIN)
        {
            return GetData<LoreBranchMergeAbortBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_ABORT_END)
        {
            return GetData<LoreBranchMergeAbortEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_INFO)
        {
            return GetData<LoreBranchInfoEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_DIFF_BEGIN)
        {
            return GetData<LoreBranchDiffBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_DIFF_CHANGE_BEGIN)
        {
            return GetData<LoreBranchDiffChangeBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_DIFF_CHANGE)
        {
            return GetData<LoreBranchDiffChangeEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_DIFF_CHANGE_END)
        {
            return GetData<LoreBranchDiffChangeEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_DIFF_CONFLICT_BEGIN)
        {
            return GetData<LoreBranchDiffConflictBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_DIFF_CONFLICT)
        {
            return GetData<LoreBranchDiffConflictEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_DIFF_CONFLICT_END)
        {
            return GetData<LoreBranchDiffConflictEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_DIFF_END)
        {
            return GetData<LoreBranchDiffEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_LATEST_LIST_ENTRY)
        {
            return GetData<LoreBranchLatestListEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_CONFLICT_FILE)
        {
            return GetData<LoreBranchMergeConflictFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_LINK_SKIPPED)
        {
            return GetData<LoreBranchMergeLinkSkippedEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_UNRESOLVE_FILE)
        {
            return GetData<LoreBranchMergeUnresolveFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_UNRESOLVE_REVISION)
        {
            return GetData<LoreBranchMergeUnresolveRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_INTO_FILE_BEGIN)
        {
            return GetData<LoreBranchMergeIntoFileBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_INTO_FILE)
        {
            return GetData<LoreBranchMergeIntoFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_INTO_FILE_END)
        {
            return GetData<LoreBranchMergeIntoFileEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_INTO_FRAGMENT_BEGIN)
        {
            return GetData<LoreBranchMergeIntoFragmentBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_INTO_FRAGMENT_PROGRESS)
        {
            return GetData<LoreBranchMergeIntoFragmentProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_INTO_FRAGMENT_END)
        {
            return GetData<LoreBranchMergeIntoFragmentEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_INTO_REVISION)
        {
            return GetData<LoreBranchMergeIntoRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_INTO_SYNC_BEGIN)
        {
            return GetData<LoreBranchMergeIntoSyncBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_INTO_SYNC_END)
        {
            return GetData<LoreBranchMergeIntoSyncEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_RESOLVE_FILE)
        {
            return GetData<LoreBranchMergeResolveFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_RESOLVE_REVISION)
        {
            return GetData<LoreBranchMergeResolveRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_START_BEGIN)
        {
            return GetData<LoreBranchMergeStartBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_MERGE_START_END)
        {
            return GetData<LoreBranchMergeStartEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.CHERRY_PICK_START_BEGIN)
        {
            return GetData<LoreCherryPickStartBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.CHERRY_PICK_START_END)
        {
            return GetData<LoreCherryPickStartEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.CHERRY_PICK_ABORT_BEGIN)
        {
            return GetData<LoreCherryPickAbortBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.CHERRY_PICK_ABORT_END)
        {
            return GetData<LoreCherryPickAbortEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.CHERRY_PICK_CONFLICT_FILE)
        {
            return GetData<LoreCherryPickConflictFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.CHERRY_PICK_UNRESOLVE_FILE)
        {
            return GetData<LoreCherryPickUnresolveFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.CHERRY_PICK_UNRESOLVE_REVISION)
        {
            return GetData<LoreCherryPickUnresolveRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.CHERRY_PICK_RESOLVE_FILE)
        {
            return GetData<LoreCherryPickResolveFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.CHERRY_PICK_RESOLVE_REVISION)
        {
            return GetData<LoreCherryPickResolveRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVERT_START_BEGIN)
        {
            return GetData<LoreRevertStartBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVERT_START_END)
        {
            return GetData<LoreRevertStartEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVERT_ABORT_BEGIN)
        {
            return GetData<LoreRevertAbortBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVERT_ABORT_END)
        {
            return GetData<LoreRevertAbortEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVERT_RESOLVE_FILE)
        {
            return GetData<LoreRevertResolveFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVERT_RESOLVE_REVISION)
        {
            return GetData<LoreRevertResolveRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVERT_CONFLICT_FILE)
        {
            return GetData<LoreRevertConflictFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVERT_UNRESOLVE_FILE)
        {
            return GetData<LoreRevertUnresolveFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVERT_UNRESOLVE_REVISION)
        {
            return GetData<LoreRevertUnresolveRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PROTECT)
        {
            return GetData<LoreBranchProtectEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH)
        {
            return GetData<LoreBranchPushEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH_REVISION_UPDATE_BEGIN)
        {
            return GetData<LoreBranchPushRevisionUpdateBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH_REVISION_UPDATE_END)
        {
            return GetData<LoreBranchPushRevisionUpdateEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH_FRAGMENT_BEGIN)
        {
            return GetData<LoreBranchPushFragmentBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH_FRAGMENT_PROGRESS)
        {
            return GetData<LoreBranchPushFragmentProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH_FRAGMENT_END)
        {
            return GetData<LoreBranchPushFragmentEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH_BRANCH_CREATE_BEGIN)
        {
            return GetData<LoreBranchPushBranchCreateBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH_BRANCH_CREATE_END)
        {
            return GetData<LoreBranchPushBranchCreateEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH_REVISION_PUSH_BEGIN)
        {
            return GetData<LoreBranchPushRevisionPushBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH_REVISION_PUSH_UPDATE)
        {
            return GetData<LoreBranchPushRevisionPushUpdateEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_PUSH_REVISION_PUSH_END)
        {
            return GetData<LoreBranchPushRevisionPushEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_RESET)
        {
            return GetData<LoreBranchResetEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_SWITCH_BEGIN)
        {
            return GetData<LoreBranchSwitchBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_SWITCH_END)
        {
            return GetData<LoreBranchSwitchEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.BRANCH_UNPROTECT)
        {
            return GetData<LoreBranchUnprotectEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_INFO)
        {
            return GetData<LoreFileInfoEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DIFF)
        {
            return GetData<LoreFileDiffEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_HASH)
        {
            return GetData<LoreFileHashEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_HISTORY)
        {
            return GetData<LoreFileHistoryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_WRITE)
        {
            return GetData<LoreFileWriteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_OBLITERATE)
        {
            return GetData<LoreFileObliterateEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DUMP)
        {
            return GetData<LoreFileDumpEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_ADD_BEGIN)
        {
            return GetData<LoreFileDependencyAddBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_ADD_ENTRY)
        {
            return GetData<LoreFileDependencyAddEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_ADD_END)
        {
            return GetData<LoreFileDependencyAddEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_REMOVE_BEGIN)
        {
            return GetData<LoreFileDependencyRemoveBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_REMOVE_ENTRY)
        {
            return GetData<LoreFileDependencyRemoveEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_REMOVE_END)
        {
            return GetData<LoreFileDependencyRemoveEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_LIST_BEGIN)
        {
            return GetData<LoreFileDependencyListBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_LIST_FILE)
        {
            return GetData<LoreFileDependencyListFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_LIST_ENTRY)
        {
            return GetData<LoreFileDependencyListEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_LIST_FILE_END)
        {
            return GetData<LoreFileDependencyListFileEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_DEPENDENCY_LIST_END)
        {
            return GetData<LoreFileDependencyListEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_RESET_BEGIN)
        {
            return GetData<LoreFileResetBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_RESET_PROGRESS)
        {
            return GetData<LoreFileResetProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_RESET_END)
        {
            return GetData<LoreFileResetEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_RESET_FILE)
        {
            return GetData<LoreFileResetFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILTER_EXCLUDE)
        {
            return GetData<LoreFilterExcludeEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_STAGE_BEGIN)
        {
            return GetData<LoreFileStageBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_STAGE_PROGRESS)
        {
            return GetData<LoreFileStageProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_STAGE_END)
        {
            return GetData<LoreFileStageEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_STAGE_REVISION)
        {
            return GetData<LoreFileStageRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_STAGE_FILE)
        {
            return GetData<LoreFileStageFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_UNSTAGE_BEGIN)
        {
            return GetData<LoreFileUnstageBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_UNSTAGE_PROGRESS)
        {
            return GetData<LoreFileUnstageProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_UNSTAGE_END)
        {
            return GetData<LoreFileUnstageEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_UNSTAGE_REVISION)
        {
            return GetData<LoreFileUnstageRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FILE_UNSTAGE_FILE)
        {
            return GetData<LoreFileUnstageFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.FRAGMENT_WRITE)
        {
            return GetData<LoreFragmentWriteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LAYER_ADD)
        {
            return GetData<LoreLayerAddEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LAYER_ENTRY)
        {
            return GetData<LoreLayerEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LAYER_REMOVE)
        {
            return GetData<LoreLayerRemoveEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LAYER_STAGED_ENTRY)
        {
            return GetData<LoreLayerStagedEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LINK_CHANGE)
        {
            return GetData<LoreLinkChangeEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LINK_ENTRY)
        {
            return GetData<LoreLinkEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LOCK_FILE_ACQUIRE_BEGIN)
        {
            return GetData<LoreLockFileAcquireBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LOCK_FILE_ACQUIRE)
        {
            return GetData<LoreLockFileAcquireEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LOCK_FILE_STATUS_BEGIN)
        {
            return GetData<LoreLockFileStatusBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LOCK_FILE_STATUS)
        {
            return GetData<LoreLockFileStatusEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LOCK_FILE_QUERY_BEGIN)
        {
            return GetData<LoreLockFileQueryBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LOCK_FILE_QUERY)
        {
            return GetData<LoreLockFileQueryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LOCK_FILE_RELEASE_BEGIN)
        {
            return GetData<LoreLockFileReleaseBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LOCK_FILE_RELEASE)
        {
            return GetData<LoreLockFileReleaseEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.METADATA_CLEAR_FILE)
        {
            return GetData<LoreMetadataClearFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.METADATA_CLEAR_REVISION)
        {
            return GetData<LoreMetadataClearRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.PATH_IGNORE)
        {
            return GetData<LorePathIgnoreEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_CREATE)
        {
            return GetData<LoreRepositoryCreateEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_CLONE_BEGIN)
        {
            return GetData<LoreRepositoryCloneBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_CLONE_PROGRESS)
        {
            return GetData<LoreRepositoryCloneProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_CLONE_END)
        {
            return GetData<LoreRepositoryCloneEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.DEPENDENCY_RESOLVE_BEGIN)
        {
            return GetData<LoreDependencyResolveBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.DEPENDENCY_RESOLVE_ITEM)
        {
            return GetData<LoreDependencyResolveItemEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.DEPENDENCY_RESOLVE_END)
        {
            return GetData<LoreDependencyResolveEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_DATA)
        {
            return GetData<LoreRepositoryDataEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_CONFIG_GET)
        {
            return GetData<LoreRepositoryConfigGetEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_DUMP_BEGIN)
        {
            return GetData<LoreRepositoryDumpBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_DUMP_END)
        {
            return GetData<LoreRepositoryDumpEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_LIST_ENTRY)
        {
            return GetData<LoreRepositoryListEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_INSTANCE)
        {
            return GetData<LoreRepositoryInstanceEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_VERIFY_STATE_BEGIN)
        {
            return GetData<LoreRepositoryVerifyStateBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_VERIFY_STATE_END)
        {
            return GetData<LoreRepositoryVerifyStateEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_VERIFY_FRAGMENT)
        {
            return GetData<LoreRepositoryVerifyFragmentEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_VERIFY_FRAGMENT_MATCH)
        {
            return GetData<LoreRepositoryVerifyFragmentMatchEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_VERIFY_FRAGMENT_REMOTE)
        {
            return GetData<LoreRepositoryVerifyFragmentRemoteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_STATE_DUMP)
        {
            return GetData<LoreRepositoryStateDumpEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_STATE_DUMP_NODE)
        {
            return GetData<LoreRepositoryStateDumpNodeEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_STATUS_REVISION)
        {
            return GetData<LoreRepositoryStatusRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_STATUS_FILE)
        {
            return GetData<LoreRepositoryStatusFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_STATUS_COUNT)
        {
            return GetData<LoreRepositoryStatusCountEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_STATUS_SUMMARY)
        {
            return GetData<LoreRepositoryStatusSummaryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REPOSITORY_STORE_IMMUTABLE_QUERY)
        {
            return GetData<LoreRepositoryStoreImmutableQueryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_COMMIT_BEGIN)
        {
            return GetData<LoreRevisionCommitBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_COMMIT_PROGRESS)
        {
            return GetData<LoreRevisionCommitProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_COMMIT_END)
        {
            return GetData<LoreRevisionCommitEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_COMMIT_REVISION)
        {
            return GetData<LoreRevisionCommitRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_INFO)
        {
            return GetData<LoreRevisionInfoEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_INFO_DELTA)
        {
            return GetData<LoreRevisionInfoDeltaEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_DIFF_FILE)
        {
            return GetData<LoreRevisionDiffFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_FIND)
        {
            return GetData<LoreRevisionFindEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_HISTORY)
        {
            return GetData<LoreRevisionHistoryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_HISTORY_ENTRY)
        {
            return GetData<LoreRevisionHistoryEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_RESTORE_FILE_BEGIN)
        {
            return GetData<LoreRevisionRestoreFileBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_RESTORE_FILE)
        {
            return GetData<LoreRevisionRestoreFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_RESTORE_FILE_END)
        {
            return GetData<LoreRevisionRestoreFileEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_RESTORE_FRAGMENT_BEGIN)
        {
            return GetData<LoreRevisionRestoreFragmentBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_RESTORE_FRAGMENT_PROGRESS)
        {
            return GetData<LoreRevisionRestoreFragmentProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_RESTORE_FRAGMENT_END)
        {
            return GetData<LoreRevisionRestoreFragmentEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_RESTORE_REVISION)
        {
            return GetData<LoreRevisionRestoreRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_RESTORE_SYNC_BEGIN)
        {
            return GetData<LoreRevisionRestoreSyncBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_RESTORE_SYNC_END)
        {
            return GetData<LoreRevisionRestoreSyncEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_RESOLVE)
        {
            return GetData<LoreRevisionResolveEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_SYNC_TARGET)
        {
            return GetData<LoreRevisionSyncTargetEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_SYNC_FILE)
        {
            return GetData<LoreRevisionSyncFileEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_SYNC_PROGRESS)
        {
            return GetData<LoreRevisionSyncProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_SYNC_REVISION)
        {
            return GetData<LoreRevisionSyncRevisionEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_BISECT)
        {
            return GetData<LoreRevisionBisectEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.NOTIFICATION_BRANCH_CREATED)
        {
            return GetData<LoreNotificationBranchCreatedEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.NOTIFICATION_BRANCH_DELETED)
        {
            return GetData<LoreNotificationBranchDeletedEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.NOTIFICATION_BRANCH_PUSHED)
        {
            return GetData<LoreNotificationBranchPushedEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.NOTIFICATION_RESOURCE_LOCKED)
        {
            return GetData<LoreNotificationResourceLockedEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.NOTIFICATION_RESOURCE_UNLOCKED)
        {
            return GetData<LoreNotificationResourceUnlockedEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.NOTIFICATION_SUBSCRIBED)
        {
            return GetData<LoreNotificationSubscribedEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.NOTIFICATION_UNSUBSCRIBED)
        {
            return GetData<LoreNotificationUnsubscribedEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.SHARED_STORE_CREATE)
        {
            return GetData<LoreSharedStoreCreateEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.SHARED_STORE_INFO)
        {
            return GetData<LoreSharedStoreInfoEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.LINK_STAGED_ENTRY)
        {
            return GetData<LoreLinkStagedEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_OPENED)
        {
            return GetData<LoreStorageOpenedEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_PUT_ITEM_COMPLETE)
        {
            return GetData<LoreStoragePutItemCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_GET_HEADER)
        {
            return GetData<LoreStorageGetHeaderEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_GET_DATA)
        {
            return GetData<LoreStorageGetDataEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_GET_ITEM_COMPLETE)
        {
            return GetData<LoreStorageGetItemCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_GET_METADATA_ITEM_COMPLETE)
        {
            return GetData<LoreStorageGetMetadataItemCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_COPY_ITEM_COMPLETE)
        {
            return GetData<LoreStorageCopyItemCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_OBLITERATE_ITEM_COMPLETE)
        {
            return GetData<LoreStorageObliterateItemCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_UPLOAD_ITEM_COMPLETE)
        {
            return GetData<LoreStorageUploadItemCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_LOADED)
        {
            return GetData<LoreRevisionTreeLoadedEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_RESOLVE_PATH_COMPLETE)
        {
            return GetData<LoreRevisionTreeResolvePathCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_CHILD)
        {
            return GetData<LoreRevisionTreeChildEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_NODE_INFO)
        {
            return GetData<LoreRevisionTreeNodeInfoEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_NODE_PATH)
        {
            return GetData<LoreRevisionTreeNodePathEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_ADD_COMPLETE)
        {
            return GetData<LoreRevisionTreeAddCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_DELETE_COMPLETE)
        {
            return GetData<LoreRevisionTreeDeleteCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_MODIFY_COMPLETE)
        {
            return GetData<LoreRevisionTreeModifyCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_MOVE_COMPLETE)
        {
            return GetData<LoreRevisionTreeMoveCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_METADATA_SET_COMPLETE)
        {
            return GetData<LoreRevisionTreeMetadataSetCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_METADATA_GET_COMPLETE)
        {
            return GetData<LoreRevisionTreeMetadataGetCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_COMMIT_COMPLETE)
        {
            return GetData<LoreRevisionTreeCommitCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_CLOSE_COMPLETE)
        {
            return GetData<LoreRevisionTreeCloseCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_LIST_CHILDREN_BEGIN)
        {
            return GetData<LoreRevisionTreeListChildrenBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.REVISION_TREE_INFO)
        {
            return GetData<LoreRevisionTreeInfoEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_MUTABLE_LOAD_ITEM_COMPLETE)
        {
            return GetData<LoreStorageMutableLoadItemCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_MUTABLE_STORE_ITEM_COMPLETE)
        {
            return GetData<LoreStorageMutableStoreItemCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_MUTABLE_COMPARE_AND_SWAP_ITEM_COMPLETE)
        {
            return GetData<LoreStorageMutableCompareAndSwapItemCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_MUTABLE_LIST_ENTRY)
        {
            return GetData<LoreStorageMutableListEntryEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.STORAGE_MUTABLE_LIST_ITEM_COMPLETE)
        {
            return GetData<LoreStorageMutableListItemCompleteEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.EVICTION_BEGIN)
        {
            return GetData<LoreEvictionBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.EVICTION_PROGRESS)
        {
            return GetData<LoreEvictionProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.EVICTION_END)
        {
            return GetData<LoreEvictionEndEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.COMPACTION_BEGIN)
        {
            return GetData<LoreCompactionBeginEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.COMPACTION_PROGRESS)
        {
            return GetData<LoreCompactionProgressEventDataFFI>().Clone();
        }
        if (Tag == LoreEventTag.COMPACTION_END)
        {
            return GetData<LoreCompactionEndEventDataFFI>().Clone();
        }

        throw new InvalidOperationException($"Unable to clone event, unknown tag {Tag}.");
    }

    public void Dispose()
    {
        disposed = true;
    }
}

public abstract class LoreEvent
{
    public LoreEventTag Tag { get; }

    protected LoreEvent(LoreEventTag tag)
    {
        Tag = tag;
    }
}

#pragma warning restore CS9084
}
