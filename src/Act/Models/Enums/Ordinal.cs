using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// Describes recurrence in relative terms for certain recurrence patterns (i.e. First, Third, Last) .
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Ordinal>))]
public sealed record Ordinal : OpenStringEnum<Ordinal>
{
    private Ordinal(string value) : base(value)
    {
    }

    public static readonly Ordinal None = new("None");

    public static readonly Ordinal First = new("First");

    public static readonly Ordinal Second = new("Second");

    public static readonly Ordinal Third = new("Third");

    public static readonly Ordinal Fourth = new("Fourth");

    public static readonly Ordinal Last = new("Last");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onFirst,
        Func<TResult> onSecond,
        Func<TResult> onThird,
        Func<TResult> onFourth,
        Func<TResult> onLast,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == First => onFirst(),
            _ when this == Second => onSecond(),
            _ when this == Third => onThird(),
            _ when this == Fourth => onFourth(),
            _ when this == Last => onLast(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone,
        Action onFirst,
        Action onSecond,
        Action onThird,
        Action onFourth,
        Action onLast,
        Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == First) onFirst();
        else if (this == Second) onSecond();
        else if (this == Third) onThird();
        else if (this == Fourth) onFourth();
        else if (this == Last) onLast();
        else otherwise(Value);
    }
}
