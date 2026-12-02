using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RecordTypeActWebApiPreferencesApi>))]
public sealed record RecordTypeActWebApiPreferencesApi : OpenStringEnum<RecordTypeActWebApiPreferencesApi>
{
    private RecordTypeActWebApiPreferencesApi(string value) : base(value)
    {
    }

    public static readonly RecordTypeActWebApiPreferencesApi Contact = new("Contact");

    public static readonly RecordTypeActWebApiPreferencesApi Company = new("Company");

    public static readonly RecordTypeActWebApiPreferencesApi Group = new("Group");

    public TResult Match<TResult>(Func<TResult> onContact,
        Func<TResult> onCompany,
        Func<TResult> onGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Contact => onContact(),
            _ when this == Company => onCompany(),
            _ when this == Group => onGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onContact, Action onCompany, Action onGroup, Action<string> otherwise)
    {
        if (this == Contact) onContact();
        else if (this == Company) onCompany();
        else if (this == Group) onGroup();
        else otherwise(Value);
    }
}
