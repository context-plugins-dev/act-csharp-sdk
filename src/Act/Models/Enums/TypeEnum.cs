using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// Defines the entity's access level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Public = new("Public");

    public static readonly TypeEnum Private = new("Private");

    public static readonly TypeEnum LimitedAccess = new("LimitedAccess");

    public TResult Match<TResult>(Func<TResult> onPublic,
        Func<TResult> onPrivate,
        Func<TResult> onLimitedAccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Private => onPrivate(),
            _ when this == LimitedAccess => onLimitedAccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onPrivate, Action onLimitedAccess, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Private) onPrivate();
        else if (this == LimitedAccess) onLimitedAccess();
        else otherwise(Value);
    }
}
