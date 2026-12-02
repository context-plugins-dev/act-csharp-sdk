using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RecordType>))]
public sealed record RecordType : OpenStringEnum<RecordType>
{
    private RecordType(string value) : base(value)
    {
    }

    public static readonly RecordType Activity = new("Activity");

    public static readonly RecordType History = new("History");

    public TResult Match<TResult>(Func<TResult> onActivity, Func<TResult> onHistory, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Activity => onActivity(),
            _ when this == History => onHistory(),
            _ => otherwise(Value)
        };

    public void Match(Action onActivity, Action onHistory, Action<string> otherwise)
    {
        if (this == Activity) onActivity();
        else if (this == History) onHistory();
        else otherwise(Value);
    }
}
