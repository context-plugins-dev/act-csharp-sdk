using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// The datatype of the fields being used in the calculated field (Currency, Decimal, Number).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FieldType>))]
public sealed record FieldType : OpenStringEnum<FieldType>
{
    private FieldType(string value) : base(value)
    {
    }

    public static readonly FieldType Number = new("Number");

    public static readonly FieldType Currency = new("Currency");

    public static readonly FieldType Decimal = new("Decimal");

    public TResult Match<TResult>(Func<TResult> onNumber,
        Func<TResult> onCurrency,
        Func<TResult> onDecimal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Number => onNumber(),
            _ when this == Currency => onCurrency(),
            _ when this == Decimal => onDecimal(),
            _ => otherwise(Value)
        };

    public void Match(Action onNumber, Action onCurrency, Action onDecimal, Action<string> otherwise)
    {
        if (this == Number) onNumber();
        else if (this == Currency) onCurrency();
        else if (this == Decimal) onDecimal();
        else otherwise(Value);
    }
}
