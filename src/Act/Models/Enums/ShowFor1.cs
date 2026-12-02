using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ShowFor1>))]
public sealed record ShowFor1 : OpenStringEnum<ShowFor1>
{
    private ShowFor1(string value) : base(value)
    {
    }

    public static readonly ShowFor1 All = new("All");

    public static readonly ShowFor1 Group = new("Group");

    public static readonly ShowFor1 GroupContact = new("GroupContact");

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
