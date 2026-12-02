using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// The criteria value will be represented by this datatype.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataTypeEnum>))]
public sealed record DataTypeEnum : OpenStringEnum<DataTypeEnum>
{
    private DataTypeEnum(string value) : base(value)
    {
    }

    public static readonly DataTypeEnum IdKey = new("IDKey");

    public static readonly DataTypeEnum Boolean = new("Boolean");

    public static readonly DataTypeEnum DateTime = new("DateTime");

    public static readonly DataTypeEnum String = new("String");

    public static readonly DataTypeEnum Numeric = new("Numeric");

    public static readonly DataTypeEnum Image = new("Image");

    public static readonly DataTypeEnum Calculated = new("Calculated");

    public static readonly DataTypeEnum Memo = new("Memo");

    public static readonly DataTypeEnum AnnualEvent = new("AnnualEvent");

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
