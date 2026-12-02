using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Restriction>))]
public sealed record Restriction : OpenStringEnum<Restriction>
{
    private Restriction(string value) : base(value)
    {
    }

    public static readonly Restriction All = new("All");

    public static readonly Restriction FirstOccurrence = new("FirstOccurrence");

    public static readonly Restriction FirstUnclearedOccurrence = new("FirstUnclearedOccurrence");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onFirstOccurrence,
        Func<TResult> onFirstUnclearedOccurrence,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == FirstOccurrence => onFirstOccurrence(),
            _ when this == FirstUnclearedOccurrence => onFirstUnclearedOccurrence(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll,
        Action onFirstOccurrence,
        Action onFirstUnclearedOccurrence,
        Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == FirstOccurrence) onFirstOccurrence();
        else if (this == FirstUnclearedOccurrence) onFirstUnclearedOccurrence();
        else otherwise(Value);
    }
}
