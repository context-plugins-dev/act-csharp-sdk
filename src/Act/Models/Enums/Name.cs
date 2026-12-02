using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed record Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name Green = new("Green");

    public static readonly Name Orange = new("Orange");

    public static readonly Name Purple = new("Purple");

    public static readonly Name Plum = new("Plum");

    public static readonly Name Blue = new("Blue");

    public static readonly Name Yellow = new("Yellow");

    public static readonly Name Raspberry = new("Raspberry");

    public static readonly Name Emerald = new("Emerald");

    public static readonly Name DarkBlue = new("DarkBlue");

    public static readonly Name Grape = new("Grape");

    public TResult Match<TResult>(Func<TResult> onGreen,
        Func<TResult> onOrange,
        Func<TResult> onPurple,
        Func<TResult> onPlum,
        Func<TResult> onBlue,
        Func<TResult> onYellow,
        Func<TResult> onRaspberry,
        Func<TResult> onEmerald,
        Func<TResult> onDarkBlue,
        Func<TResult> onGrape,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Green => onGreen(),
            _ when this == Orange => onOrange(),
            _ when this == Purple => onPurple(),
            _ when this == Plum => onPlum(),
            _ when this == Blue => onBlue(),
            _ when this == Yellow => onYellow(),
            _ when this == Raspberry => onRaspberry(),
            _ when this == Emerald => onEmerald(),
            _ when this == DarkBlue => onDarkBlue(),
            _ when this == Grape => onGrape(),
            _ => otherwise(Value)
        };

    public void Match(Action onGreen,
        Action onOrange,
        Action onPurple,
        Action onPlum,
        Action onBlue,
        Action onYellow,
        Action onRaspberry,
        Action onEmerald,
        Action onDarkBlue,
        Action onGrape,
        Action<string> otherwise)
    {
        if (this == Green) onGreen();
        else if (this == Orange) onOrange();
        else if (this == Purple) onPurple();
        else if (this == Plum) onPlum();
        else if (this == Blue) onBlue();
        else if (this == Yellow) onYellow();
        else if (this == Raspberry) onRaspberry();
        else if (this == Emerald) onEmerald();
        else if (this == DarkBlue) onDarkBlue();
        else if (this == Grape) onGrape();
        else otherwise(Value);
    }
}
