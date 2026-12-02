using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ClearType>))]
public sealed record ClearType : OpenStringEnum<ClearType>
{
    private ClearType(string value) : base(value)
    {
    }

    public static readonly ClearType Other = new("OTHER");

    public static readonly ClearType Completed = new("COMPLETED");

    public static readonly ClearType Notcompleted = new("NOTCOMPLETED");

    public static readonly ClearType Erased = new("ERASED");

    public TResult Match<TResult>(Func<TResult> onOther,
        Func<TResult> onCompleted,
        Func<TResult> onNotcompleted,
        Func<TResult> onErased,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Other => onOther(),
            _ when this == Completed => onCompleted(),
            _ when this == Notcompleted => onNotcompleted(),
            _ when this == Erased => onErased(),
            _ => otherwise(Value)
        };

    public void Match(Action onOther,
        Action onCompleted,
        Action onNotcompleted,
        Action onErased,
        Action<string> otherwise)
    {
        if (this == Other) onOther();
        else if (this == Completed) onCompleted();
        else if (this == Notcompleted) onNotcompleted();
        else if (this == Erased) onErased();
        else otherwise(Value);
    }
}
