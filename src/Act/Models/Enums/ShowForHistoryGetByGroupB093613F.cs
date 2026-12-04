using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ShowForHistoryGetByGroupB093613F>))]
public sealed class ShowForHistoryGetByGroupB093613F : OpenStringEnum<ShowForHistoryGetByGroupB093613F>
{
    private ShowForHistoryGetByGroupB093613F(string value) : base(value)
    {
    }

    public static readonly ShowForHistoryGetByGroupB093613F All = new("All");

    public static readonly ShowForHistoryGetByGroupB093613F Group = new("Group");

    public static readonly ShowForHistoryGetByGroupB093613F GroupContact = new("GroupContact");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onGroup,
        Func<TResult> onGroupContact,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Group => onGroup(),
            _ when this == GroupContact => onGroupContact(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onGroup, Action onGroupContact, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Group) onGroup();
        else if (this == GroupContact) onGroupContact();
        else otherwise(Value);
    }
}
