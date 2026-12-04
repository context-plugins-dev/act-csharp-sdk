using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ShowForDocumentsGetByGroupEe07Fd6E>))]
public sealed class ShowForDocumentsGetByGroupEe07Fd6E : OpenStringEnum<ShowForDocumentsGetByGroupEe07Fd6E>
{
    private ShowForDocumentsGetByGroupEe07Fd6E(string value) : base(value)
    {
    }

    public static readonly ShowForDocumentsGetByGroupEe07Fd6E All = new("All");

    public static readonly ShowForDocumentsGetByGroupEe07Fd6E Group = new("Group");

    public static readonly ShowForDocumentsGetByGroupEe07Fd6E GroupContact = new("GroupContact");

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
