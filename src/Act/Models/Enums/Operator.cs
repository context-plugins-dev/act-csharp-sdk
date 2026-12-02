using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Operator>))]
public sealed record Operator : OpenStringEnum<Operator>
{
    private Operator(string value) : base(value)
    {
    }

    public static readonly Operator Contains = new("Contains");

    public static readonly Operator StartsWith = new("StartsWith");

    public static readonly Operator EndsWith = new("EndsWith");

    public static readonly Operator EqualTo = new("EqualTo");

    public static readonly Operator NotEqualTo = new("NotEqualTo");

    public static readonly Operator GreaterThan = new("GreaterThan");

    public static readonly Operator GreaterThanEqualTo = new("GreaterThanEqualTo");

    public static readonly Operator LessThan = new("LessThan");

    public static readonly Operator LessThanEqualTo = new("LessThanEqualTo");

    public static readonly Operator Between = new("Between");

    public static readonly Operator OnOrAfter = new("OnOrAfter");

    public static readonly Operator OnOrBefore = new("OnOrBefore");

    public static readonly Operator WithinLast = new("WithinLast");

    public static readonly Operator WithinNext = new("WithinNext");

    public static readonly Operator DoesNotContain = new("DoesNotContain");

    public static readonly Operator OlderThan = new("OlderThan");

    public static readonly Operator AfterNext = new("AfterNext");

    public static readonly Operator MonthEquals = new("MonthEquals");

    public static readonly Operator DayEquals = new("DayEquals");

    public static readonly Operator YearEquals = new("YearEquals");

    public static readonly Operator MonthNotEquals = new("MonthNotEquals");

    public static readonly Operator DayNotEquals = new("DayNotEquals");

    public static readonly Operator YearNotEquals = new("YearNotEquals");

    public static readonly Operator MonthGreaterThan = new("MonthGreaterThan");

    public static readonly Operator DayGreaterThan = new("DayGreaterThan");

    public static readonly Operator YearGreaterThan = new("YearGreaterThan");

    public static readonly Operator MonthGreaterThanEqualTo = new("MonthGreaterThanEqualTo");

    public static readonly Operator DayGreaterThanEqualTo = new("DayGreaterThanEqualTo");

    public static readonly Operator YearGreaterThanEqualTo = new("YearGreaterThanEqualTo");

    public static readonly Operator MonthLessThan = new("MonthLessThan");

    public static readonly Operator DayLessThan = new("DayLessThan");

    public static readonly Operator YearLessThan = new("YearLessThan");

    public static readonly Operator MonthLessThanEqualTo = new("MonthLessThanEqualTo");

    public static readonly Operator DayLessThanEqualTo = new("DayLessThanEqualTo");

    public static readonly Operator YearLessThanEqualTo = new("YearLessThanEqualTo");

    public static readonly Operator ContainsData = new("ContainsData");

    public static readonly Operator DoesNotContainData = new("DoesNotContainData");

    public TResult Match<TResult>(Func<TResult> onContains,
        Func<TResult> onStartsWith,
        Func<TResult> onEndsWith,
        Func<TResult> onEqualTo,
        Func<TResult> onNotEqualTo,
        Func<TResult> onGreaterThan,
        Func<TResult> onGreaterThanEqualTo,
        Func<TResult> onLessThan,
        Func<TResult> onLessThanEqualTo,
        Func<TResult> onBetween,
        Func<TResult> onOnOrAfter,
        Func<TResult> onOnOrBefore,
        Func<TResult> onWithinLast,
        Func<TResult> onWithinNext,
        Func<TResult> onDoesNotContain,
        Func<TResult> onOlderThan,
        Func<TResult> onAfterNext,
        Func<TResult> onMonthEquals,
        Func<TResult> onDayEquals,
        Func<TResult> onYearEquals,
        Func<TResult> onMonthNotEquals,
        Func<TResult> onDayNotEquals,
        Func<TResult> onYearNotEquals,
        Func<TResult> onMonthGreaterThan,
        Func<TResult> onDayGreaterThan,
        Func<TResult> onYearGreaterThan,
        Func<TResult> onMonthGreaterThanEqualTo,
        Func<TResult> onDayGreaterThanEqualTo,
        Func<TResult> onYearGreaterThanEqualTo,
        Func<TResult> onMonthLessThan,
        Func<TResult> onDayLessThan,
        Func<TResult> onYearLessThan,
        Func<TResult> onMonthLessThanEqualTo,
        Func<TResult> onDayLessThanEqualTo,
        Func<TResult> onYearLessThanEqualTo,
        Func<TResult> onContainsData,
        Func<TResult> onDoesNotContainData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Contains => onContains(),
            _ when this == StartsWith => onStartsWith(),
            _ when this == EndsWith => onEndsWith(),
            _ when this == EqualTo => onEqualTo(),
            _ when this == NotEqualTo => onNotEqualTo(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == GreaterThanEqualTo => onGreaterThanEqualTo(),
            _ when this == LessThan => onLessThan(),
            _ when this == LessThanEqualTo => onLessThanEqualTo(),
            _ when this == Between => onBetween(),
            _ when this == OnOrAfter => onOnOrAfter(),
            _ when this == OnOrBefore => onOnOrBefore(),
            _ when this == WithinLast => onWithinLast(),
            _ when this == WithinNext => onWithinNext(),
            _ when this == DoesNotContain => onDoesNotContain(),
            _ when this == OlderThan => onOlderThan(),
            _ when this == AfterNext => onAfterNext(),
            _ when this == MonthEquals => onMonthEquals(),
            _ when this == DayEquals => onDayEquals(),
            _ when this == YearEquals => onYearEquals(),
            _ when this == MonthNotEquals => onMonthNotEquals(),
            _ when this == DayNotEquals => onDayNotEquals(),
            _ when this == YearNotEquals => onYearNotEquals(),
            _ when this == MonthGreaterThan => onMonthGreaterThan(),
            _ when this == DayGreaterThan => onDayGreaterThan(),
            _ when this == YearGreaterThan => onYearGreaterThan(),
            _ when this == MonthGreaterThanEqualTo => onMonthGreaterThanEqualTo(),
            _ when this == DayGreaterThanEqualTo => onDayGreaterThanEqualTo(),
            _ when this == YearGreaterThanEqualTo => onYearGreaterThanEqualTo(),
            _ when this == MonthLessThan => onMonthLessThan(),
            _ when this == DayLessThan => onDayLessThan(),
            _ when this == YearLessThan => onYearLessThan(),
            _ when this == MonthLessThanEqualTo => onMonthLessThanEqualTo(),
            _ when this == DayLessThanEqualTo => onDayLessThanEqualTo(),
            _ when this == YearLessThanEqualTo => onYearLessThanEqualTo(),
            _ when this == ContainsData => onContainsData(),
            _ when this == DoesNotContainData => onDoesNotContainData(),
            _ => otherwise(Value)
        };

    public void Match(Action onContains,
        Action onStartsWith,
        Action onEndsWith,
        Action onEqualTo,
        Action onNotEqualTo,
        Action onGreaterThan,
        Action onGreaterThanEqualTo,
        Action onLessThan,
        Action onLessThanEqualTo,
        Action onBetween,
        Action onOnOrAfter,
        Action onOnOrBefore,
        Action onWithinLast,
        Action onWithinNext,
        Action onDoesNotContain,
        Action onOlderThan,
        Action onAfterNext,
        Action onMonthEquals,
        Action onDayEquals,
        Action onYearEquals,
        Action onMonthNotEquals,
        Action onDayNotEquals,
        Action onYearNotEquals,
        Action onMonthGreaterThan,
        Action onDayGreaterThan,
        Action onYearGreaterThan,
        Action onMonthGreaterThanEqualTo,
        Action onDayGreaterThanEqualTo,
        Action onYearGreaterThanEqualTo,
        Action onMonthLessThan,
        Action onDayLessThan,
        Action onYearLessThan,
        Action onMonthLessThanEqualTo,
        Action onDayLessThanEqualTo,
        Action onYearLessThanEqualTo,
        Action onContainsData,
        Action onDoesNotContainData,
        Action<string> otherwise)
    {
        if (this == Contains) onContains();
        else if (this == StartsWith) onStartsWith();
        else if (this == EndsWith) onEndsWith();
        else if (this == EqualTo) onEqualTo();
        else if (this == NotEqualTo) onNotEqualTo();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == GreaterThanEqualTo) onGreaterThanEqualTo();
        else if (this == LessThan) onLessThan();
        else if (this == LessThanEqualTo) onLessThanEqualTo();
        else if (this == Between) onBetween();
        else if (this == OnOrAfter) onOnOrAfter();
        else if (this == OnOrBefore) onOnOrBefore();
        else if (this == WithinLast) onWithinLast();
        else if (this == WithinNext) onWithinNext();
        else if (this == DoesNotContain) onDoesNotContain();
        else if (this == OlderThan) onOlderThan();
        else if (this == AfterNext) onAfterNext();
        else if (this == MonthEquals) onMonthEquals();
        else if (this == DayEquals) onDayEquals();
        else if (this == YearEquals) onYearEquals();
        else if (this == MonthNotEquals) onMonthNotEquals();
        else if (this == DayNotEquals) onDayNotEquals();
        else if (this == YearNotEquals) onYearNotEquals();
        else if (this == MonthGreaterThan) onMonthGreaterThan();
        else if (this == DayGreaterThan) onDayGreaterThan();
        else if (this == YearGreaterThan) onYearGreaterThan();
        else if (this == MonthGreaterThanEqualTo) onMonthGreaterThanEqualTo();
        else if (this == DayGreaterThanEqualTo) onDayGreaterThanEqualTo();
        else if (this == YearGreaterThanEqualTo) onYearGreaterThanEqualTo();
        else if (this == MonthLessThan) onMonthLessThan();
        else if (this == DayLessThan) onDayLessThan();
        else if (this == YearLessThan) onYearLessThan();
        else if (this == MonthLessThanEqualTo) onMonthLessThanEqualTo();
        else if (this == DayLessThanEqualTo) onDayLessThanEqualTo();
        else if (this == YearLessThanEqualTo) onYearLessThanEqualTo();
        else if (this == ContainsData) onContainsData();
        else if (this == DoesNotContainData) onDoesNotContainData();
        else otherwise(Value);
    }
}
