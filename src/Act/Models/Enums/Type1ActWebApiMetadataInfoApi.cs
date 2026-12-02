using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// The Act! field data type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type1ActWebApiMetadataInfoApi>))]
public sealed record Type1ActWebApiMetadataInfoApi : OpenStringEnum<Type1ActWebApiMetadataInfoApi>
{
    private Type1ActWebApiMetadataInfoApi(string value) : base(value)
    {
    }

    public static readonly Type1ActWebApiMetadataInfoApi YesNo = new("YesNo");

    public static readonly Type1ActWebApiMetadataInfoApi Character = new("Character");

    public static readonly Type1ActWebApiMetadataInfoApi InitialCaps = new("InitialCaps");

    public static readonly Type1ActWebApiMetadataInfoApi Lowercase = new("Lowercase");

    public static readonly Type1ActWebApiMetadataInfoApi Uppercase = new("Uppercase");

    public static readonly Type1ActWebApiMetadataInfoApi Memo = new("Memo");

    public static readonly Type1ActWebApiMetadataInfoApi Url = new("Url");

    public static readonly Type1ActWebApiMetadataInfoApi Number = new("Number");

    public static readonly Type1ActWebApiMetadataInfoApi Currency = new("Currency");

    public static readonly Type1ActWebApiMetadataInfoApi Decimal = new("Decimal");

    public static readonly Type1ActWebApiMetadataInfoApi Date = new("Date");

    public static readonly Type1ActWebApiMetadataInfoApi Time = new("Time");

    public static readonly Type1ActWebApiMetadataInfoApi DateTime = new("DateTime");

    public static readonly Type1ActWebApiMetadataInfoApi AnnualEvent = new("AnnualEvent");

    public static readonly Type1ActWebApiMetadataInfoApi Picture = new("Picture");

    public static readonly Type1ActWebApiMetadataInfoApi Calculated = new("Calculated");

    public static readonly Type1ActWebApiMetadataInfoApi Email = new("Email");

    public static readonly Type1ActWebApiMetadataInfoApi Phone = new("Phone");

    public static readonly Type1ActWebApiMetadataInfoApi Address = new("Address");

    public TResult Match<TResult>(Func<TResult> onYesNo,
        Func<TResult> onCharacter,
        Func<TResult> onInitialCaps,
        Func<TResult> onLowercase,
        Func<TResult> onUppercase,
        Func<TResult> onMemo,
        Func<TResult> onUrl,
        Func<TResult> onNumber,
        Func<TResult> onCurrency,
        Func<TResult> onDecimal,
        Func<TResult> onDate,
        Func<TResult> onTime,
        Func<TResult> onDateTime,
        Func<TResult> onAnnualEvent,
        Func<TResult> onPicture,
        Func<TResult> onCalculated,
        Func<TResult> onEmail,
        Func<TResult> onPhone,
        Func<TResult> onAddress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == YesNo => onYesNo(),
            _ when this == Character => onCharacter(),
            _ when this == InitialCaps => onInitialCaps(),
            _ when this == Lowercase => onLowercase(),
            _ when this == Uppercase => onUppercase(),
            _ when this == Memo => onMemo(),
            _ when this == Url => onUrl(),
            _ when this == Number => onNumber(),
            _ when this == Currency => onCurrency(),
            _ when this == Decimal => onDecimal(),
            _ when this == Date => onDate(),
            _ when this == Time => onTime(),
            _ when this == DateTime => onDateTime(),
            _ when this == AnnualEvent => onAnnualEvent(),
            _ when this == Picture => onPicture(),
            _ when this == Calculated => onCalculated(),
            _ when this == Email => onEmail(),
            _ when this == Phone => onPhone(),
            _ when this == Address => onAddress(),
            _ => otherwise(Value)
        };

    public void Match(Action onYesNo,
        Action onCharacter,
        Action onInitialCaps,
        Action onLowercase,
        Action onUppercase,
        Action onMemo,
        Action onUrl,
        Action onNumber,
        Action onCurrency,
        Action onDecimal,
        Action onDate,
        Action onTime,
        Action onDateTime,
        Action onAnnualEvent,
        Action onPicture,
        Action onCalculated,
        Action onEmail,
        Action onPhone,
        Action onAddress,
        Action<string> otherwise)
    {
        if (this == YesNo) onYesNo();
        else if (this == Character) onCharacter();
        else if (this == InitialCaps) onInitialCaps();
        else if (this == Lowercase) onLowercase();
        else if (this == Uppercase) onUppercase();
        else if (this == Memo) onMemo();
        else if (this == Url) onUrl();
        else if (this == Number) onNumber();
        else if (this == Currency) onCurrency();
        else if (this == Decimal) onDecimal();
        else if (this == Date) onDate();
        else if (this == Time) onTime();
        else if (this == DateTime) onDateTime();
        else if (this == AnnualEvent) onAnnualEvent();
        else if (this == Picture) onPicture();
        else if (this == Calculated) onCalculated();
        else if (this == Email) onEmail();
        else if (this == Phone) onPhone();
        else if (this == Address) onAddress();
        else otherwise(Value);
    }
}
