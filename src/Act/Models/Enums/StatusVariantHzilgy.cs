using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusVariantHzilgy>))]
public sealed class StatusVariantHzilgy : OpenStringEnum<StatusVariantHzilgy>
{
    private StatusVariantHzilgy(string value) : base(value)
    {
    }

    public static readonly StatusVariantHzilgy None = new("None");

    public static readonly StatusVariantHzilgy Active = new("Active");

    public static readonly StatusVariantHzilgy Inactive = new("Inactive");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
