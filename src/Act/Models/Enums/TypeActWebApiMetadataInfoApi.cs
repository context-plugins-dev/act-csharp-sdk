using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// The picklist data type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeActWebApiMetadataInfoApi>))]
public sealed record TypeActWebApiMetadataInfoApi : OpenStringEnum<TypeActWebApiMetadataInfoApi>
{
    private TypeActWebApiMetadataInfoApi(string value) : base(value)
    {
    }

    public static readonly TypeActWebApiMetadataInfoApi Character = new("Character");

    public static readonly TypeActWebApiMetadataInfoApi Currency = new("Currency");

    public static readonly TypeActWebApiMetadataInfoApi Number = new("Number");

    public static readonly TypeActWebApiMetadataInfoApi Decimal = new("Decimal");

    public TResult Match<TResult>(Func<TResult> onCharacter,
        Func<TResult> onCurrency,
        Func<TResult> onNumber,
        Func<TResult> onDecimal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Character => onCharacter(),
            _ when this == Currency => onCurrency(),
            _ when this == Number => onNumber(),
            _ when this == Decimal => onDecimal(),
            _ => otherwise(Value)
        };

    public void Match(Action onCharacter,
        Action onCurrency,
        Action onNumber,
        Action onDecimal,
        Action<string> otherwise)
    {
        if (this == Character) onCharacter();
        else if (this == Currency) onCurrency();
        else if (this == Number) onNumber();
        else if (this == Decimal) onDecimal();
        else otherwise(Value);
    }
}
