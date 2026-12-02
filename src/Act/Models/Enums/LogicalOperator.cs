using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<LogicalOperator>))]
public sealed record LogicalOperator : OpenStringEnum<LogicalOperator>
{
    private LogicalOperator(string value) : base(value)
    {
    }

    public static readonly LogicalOperator End = new("End");

    public static readonly LogicalOperator And = new("And");

    public static readonly LogicalOperator Or = new("Or");

    public TResult Match<TResult>(Func<TResult> onEnd,
        Func<TResult> onAnd,
        Func<TResult> onOr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == End => onEnd(),
            _ when this == And => onAnd(),
            _ when this == Or => onOr(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnd, Action onAnd, Action onOr, Action<string> otherwise)
    {
        if (this == End) onEnd();
        else if (this == And) onAnd();
        else if (this == Or) onOr();
        else otherwise(Value);
    }
}
