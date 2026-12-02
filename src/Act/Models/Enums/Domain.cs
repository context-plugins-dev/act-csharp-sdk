using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Domain>))]
public sealed record Domain : OpenStringEnum<Domain>
{
    private Domain(string value) : base(value)
    {
    }

    public static readonly Domain IdKey = new("IDKey");

    public static readonly Domain Boolean = new("Boolean");

    public static readonly Domain DateTime = new("DateTime");

    public static readonly Domain String = new("String");

    public static readonly Domain Numeric = new("Numeric");

    public static readonly Domain Image = new("Image");

    public static readonly Domain Calculated = new("Calculated");

    public static readonly Domain Memo = new("Memo");

    public static readonly Domain AnnualEvent = new("AnnualEvent");

    public TResult Match<TResult>(Func<TResult> onIdKey,
        Func<TResult> onBoolean,
        Func<TResult> onDateTime,
        Func<TResult> onString,
        Func<TResult> onNumeric,
        Func<TResult> onImage,
        Func<TResult> onCalculated,
        Func<TResult> onMemo,
        Func<TResult> onAnnualEvent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IdKey => onIdKey(),
            _ when this == Boolean => onBoolean(),
            _ when this == DateTime => onDateTime(),
            _ when this == String => onString(),
            _ when this == Numeric => onNumeric(),
            _ when this == Image => onImage(),
            _ when this == Calculated => onCalculated(),
            _ when this == Memo => onMemo(),
            _ when this == AnnualEvent => onAnnualEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdKey,
        Action onBoolean,
        Action onDateTime,
        Action onString,
        Action onNumeric,
        Action onImage,
        Action onCalculated,
        Action onMemo,
        Action onAnnualEvent,
        Action<string> otherwise)
    {
        if (this == IdKey) onIdKey();
        else if (this == Boolean) onBoolean();
        else if (this == DateTime) onDateTime();
        else if (this == String) onString();
        else if (this == Numeric) onNumeric();
        else if (this == Image) onImage();
        else if (this == Calculated) onCalculated();
        else if (this == Memo) onMemo();
        else if (this == AnnualEvent) onAnnualEvent();
        else otherwise(Value);
    }
}
