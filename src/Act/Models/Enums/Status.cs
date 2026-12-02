using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed record Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Open = new("Open");

    public static readonly Status Won = new("Won");

    public static readonly Status Lost = new("Lost");

    public static readonly Status Inactive = new("Inactive");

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
