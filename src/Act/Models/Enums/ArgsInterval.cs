using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ArgsInterval>))]
public sealed record ArgsInterval : OpenStringEnum<ArgsInterval>
{
    private ArgsInterval(string value) : base(value)
    {
    }

    public static readonly ArgsInterval Daily = new("Daily");

    public static readonly ArgsInterval Weekly = new("Weekly");

    public static readonly ArgsInterval Monthly = new("Monthly");

    public static readonly ArgsInterval Quarterly = new("Quarterly");

    public static readonly ArgsInterval Yearly = new("Yearly");

    public TResult Match<TResult>(Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<TResult> onQuarterly,
        Func<TResult> onYearly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ when this == Quarterly => onQuarterly(),
            _ when this == Yearly => onYearly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaily,
        Action onWeekly,
        Action onMonthly,
        Action onQuarterly,
        Action onYearly,
        Action<string> otherwise)
    {
        if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else if (this == Quarterly) onQuarterly();
        else if (this == Yearly) onYearly();
        else otherwise(Value);
    }
}
