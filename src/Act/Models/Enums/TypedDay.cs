using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// Describing the TypedDay (Day, WeekDay or Weekend Day) for the recurrence pattern when DayType is "Typed".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypedDay>))]
public sealed record TypedDay : OpenStringEnum<TypedDay>
{
    private TypedDay(string value) : base(value)
    {
    }

    public static readonly TypedDay None = new("None");

    public static readonly TypedDay Day = new("Day");

    public static readonly TypedDay Weekday = new("Weekday");

    public static readonly TypedDay WeekendDay = new("WeekendDay");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onDay,
        Func<TResult> onWeekday,
        Func<TResult> onWeekendDay,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Day => onDay(),
            _ when this == Weekday => onWeekday(),
            _ when this == WeekendDay => onWeekendDay(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onDay, Action onWeekday, Action onWeekendDay, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Day) onDay();
        else if (this == Weekday) onWeekday();
        else if (this == WeekendDay) onWeekendDay();
        else otherwise(Value);
    }
}
