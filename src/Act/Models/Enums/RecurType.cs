using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// Represents a unit of time used to separate recurences (i.e. Daily, Weekly, Monthly, Yearly).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecurType>))]
public sealed record RecurType : OpenStringEnum<RecurType>
{
    private RecurType(string value) : base(value)
    {
    }

    public static readonly RecurType None = new("None");

    public static readonly RecurType Daily = new("Daily");

    public static readonly RecurType Weekly = new("Weekly");

    public static readonly RecurType Monthly = new("Monthly");

    public static readonly RecurType Yearly = new("Yearly");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<TResult> onYearly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ when this == Yearly => onYearly(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onDaily,
        Action onWeekly,
        Action onMonthly,
        Action onYearly,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else if (this == Yearly) onYearly();
        else otherwise(Value);
    }
}
