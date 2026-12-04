using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// This gets/sets the opportunity status (0 = Open, 1 = Won, 2 = Lost, or 3 = inactive).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusOpen>))]
public sealed class StatusOpen : OpenStringEnum<StatusOpen>
{
    private StatusOpen(string value) : base(value)
    {
    }

    public static readonly StatusOpen Open = new("Open");

    public static readonly StatusOpen Won = new("Won");

    public static readonly StatusOpen Lost = new("Lost");

    public static readonly StatusOpen Inactive = new("Inactive");

    public TResult Match<TResult>(Func<TResult> onOpen,
        Func<TResult> onWon,
        Func<TResult> onLost,
        Func<TResult> onInactive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Won => onWon(),
            _ when this == Lost => onLost(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onWon, Action onLost, Action onInactive, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Won) onWon();
        else if (this == Lost) onLost();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
