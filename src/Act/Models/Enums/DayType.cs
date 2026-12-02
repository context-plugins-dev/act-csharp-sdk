using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// Describing the day-portion of the recurrence pattern.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DayType>))]
public sealed record DayType : OpenStringEnum<DayType>
{
    private DayType(string value) : base(value)
    {
    }

    public static readonly DayType None = new("None");

    public static readonly DayType Numbered = new("Numbered");

    public static readonly DayType Named = new("Named");

    public static readonly DayType Typed = new("Typed");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onNumbered,
        Func<TResult> onNamed,
        Func<TResult> onTyped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Numbered => onNumbered(),
            _ when this == Named => onNamed(),
            _ when this == Typed => onTyped(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onNumbered, Action onNamed, Action onTyped, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Numbered) onNumbered();
        else if (this == Named) onNamed();
        else if (this == Typed) onTyped();
        else otherwise(Value);
    }
}
