using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ShowForNotesGetByGroup032215Ff>))]
public sealed class ShowForNotesGetByGroup032215Ff : OpenStringEnum<ShowForNotesGetByGroup032215Ff>
{
    private ShowForNotesGetByGroup032215Ff(string value) : base(value)
    {
    }

    public static readonly ShowForNotesGetByGroup032215Ff All = new("All");

    public static readonly ShowForNotesGetByGroup032215Ff Group = new("Group");

    public static readonly ShowForNotesGetByGroup032215Ff GroupContact = new("GroupContact");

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
