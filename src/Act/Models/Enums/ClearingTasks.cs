using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// When clearing tasks.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClearingTasks>))]
public sealed record ClearingTasks : OpenStringEnum<ClearingTasks>
{
    private ClearingTasks(string value) : base(value)
    {
    }

    public static readonly ClearingTasks Grey = new("Grey");

    public static readonly ClearingTasks Strikeout = new("Strikeout");

    public TResult Match<TResult>(Func<TResult> onGrey, Func<TResult> onStrikeout, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Grey => onGrey(),
            _ when this == Strikeout => onStrikeout(),
            _ => otherwise(Value)
        };

    public void Match(Action onGrey, Action onStrikeout, Action<string> otherwise)
    {
        if (this == Grey) onGrey();
        else if (this == Strikeout) onStrikeout();
        else otherwise(Value);
    }
}
