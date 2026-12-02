using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ShowFor>))]
public sealed record ShowFor : OpenStringEnum<ShowFor>
{
    private ShowFor(string value) : base(value)
    {
    }

    public static readonly ShowFor All = new("All");

    public static readonly ShowFor Company = new("Company");

    public static readonly ShowFor CompanyContact = new("CompanyContact");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onCompany,
        Func<TResult> onCompanyContact,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Company => onCompany(),
            _ when this == CompanyContact => onCompanyContact(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onCompany, Action onCompanyContact, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Company) onCompany();
        else if (this == CompanyContact) onCompanyContact();
        else otherwise(Value);
    }
}
