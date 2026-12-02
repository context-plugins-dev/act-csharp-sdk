using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// An identifier for the type of lock being applied.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LockTypeId>))]
public sealed record LockTypeId : OpenStringEnum<LockTypeId>
{
    private LockTypeId(string value) : base(value)
    {
    }

    public static readonly LockTypeId Unlock = new("UNLOCK");

    public static readonly LockTypeId PendingLock = new("PENDING_LOCK");

    public static readonly LockTypeId Lock = new("LOCK");

    public TResult Match<TResult>(Func<TResult> onUnlock,
        Func<TResult> onPendingLock,
        Func<TResult> onLock,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unlock => onUnlock(),
            _ when this == PendingLock => onPendingLock(),
            _ when this == Lock => onLock(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnlock, Action onPendingLock, Action onLock, Action<string> otherwise)
    {
        if (this == Unlock) onUnlock();
        else if (this == PendingLock) onPendingLock();
        else if (this == Lock) onLock();
        else otherwise(Value);
    }
}
