using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed record Format : OpenStringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format Auto = new("auto");

    public static readonly Format Rtf = new("rtf");

    public static readonly Format Text = new("text");

    public static readonly Format Html = new("html");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onRtf,
        Func<TResult> onText,
        Func<TResult> onHtml,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Rtf => onRtf(),
            _ when this == Text => onText(),
            _ when this == Html => onHtml(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onRtf, Action onText, Action onHtml, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Rtf) onRtf();
        else if (this == Text) onText();
        else if (this == Html) onHtml();
        else otherwise(Value);
    }
}
