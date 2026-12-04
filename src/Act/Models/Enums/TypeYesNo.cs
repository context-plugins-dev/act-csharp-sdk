using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// The Act! field data type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeYesNo>))]
public sealed class TypeYesNo : OpenStringEnum<TypeYesNo>
{
    private TypeYesNo(string value) : base(value)
    {
    }

    public static readonly TypeYesNo YesNo = new("YesNo");

    public static readonly TypeYesNo Character = new("Character");

    public static readonly TypeYesNo InitialCaps = new("InitialCaps");

    public static readonly TypeYesNo Lowercase = new("Lowercase");

    public static readonly TypeYesNo Uppercase = new("Uppercase");

    public static readonly TypeYesNo Memo = new("Memo");

    public static readonly TypeYesNo Url = new("Url");

    public static readonly TypeYesNo Number = new("Number");

    public static readonly TypeYesNo Currency = new("Currency");

    public static readonly TypeYesNo Decimal = new("Decimal");

    public static readonly TypeYesNo Date = new("Date");

    public static readonly TypeYesNo Time = new("Time");

    public static readonly TypeYesNo DateTime = new("DateTime");

    public static readonly TypeYesNo AnnualEvent = new("AnnualEvent");

    public static readonly TypeYesNo Picture = new("Picture");

    public static readonly TypeYesNo Calculated = new("Calculated");

    public static readonly TypeYesNo Email = new("Email");

    public static readonly TypeYesNo Phone = new("Phone");

    public static readonly TypeYesNo Address = new("Address");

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
