using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<FilterBy>))]
public sealed record FilterBy : OpenStringEnum<FilterBy>
{
    private FilterBy(string value) : base(value)
    {
    }

    public static readonly FilterBy InRange = new("InRange");

    public static readonly FilterBy InSeries = new("InSeries");

    public TResult Match<TResult>(Func<TResult> onInRange, Func<TResult> onInSeries, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InRange => onInRange(),
            _ when this == InSeries => onInSeries(),
            _ => otherwise(Value)
        };

    public void Match(Action onInRange, Action onInSeries, Action<string> otherwise)
    {
        if (this == InRange) onInRange();
        else if (this == InSeries) onInSeries();
        else otherwise(Value);
    }
}
