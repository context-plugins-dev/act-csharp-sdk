using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PhoneFormat>))]
public sealed record PhoneFormat : OpenStringEnum<PhoneFormat>
{
    private PhoneFormat(string value) : base(value)
    {
    }

    public static readonly PhoneFormat None = new("None");

    public static readonly PhoneFormat E164 = new("E164");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onE164, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == E164 => onE164(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onE164, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == E164) onE164();
        else otherwise(Value);
    }
}
