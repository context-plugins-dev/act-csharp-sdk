using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusActWebApiUsersApi>))]
public sealed record StatusActWebApiUsersApi : OpenStringEnum<StatusActWebApiUsersApi>
{
    private StatusActWebApiUsersApi(string value) : base(value)
    {
    }

    public static readonly StatusActWebApiUsersApi Active = new("Active");

    public static readonly StatusActWebApiUsersApi Inactive = new("Inactive");

    public static readonly StatusActWebApiUsersApi Deleted = new("Deleted");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action onDeleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
