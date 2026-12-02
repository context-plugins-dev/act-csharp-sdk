using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// The record type is the entity (Company, Contact, Group, Opportunity) that the layout definition represents.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Entity>))]
public sealed record Entity : OpenStringEnum<Entity>
{
    private Entity(string value) : base(value)
    {
    }

    public static readonly Entity Contact = new("Contact");

    public static readonly Entity Company = new("Company");

    public static readonly Entity Group = new("Group");

    public static readonly Entity Opportunity = new("Opportunity");

    public static readonly Entity Product = new("Product");

    public TResult Match<TResult>(Func<TResult> onContact,
        Func<TResult> onCompany,
        Func<TResult> onGroup,
        Func<TResult> onOpportunity,
        Func<TResult> onProduct,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Contact => onContact(),
            _ when this == Company => onCompany(),
            _ when this == Group => onGroup(),
            _ when this == Opportunity => onOpportunity(),
            _ when this == Product => onProduct(),
            _ => otherwise(Value)
        };

    public void Match(Action onContact,
        Action onCompany,
        Action onGroup,
        Action onOpportunity,
        Action onProduct,
        Action<string> otherwise)
    {
        if (this == Contact) onContact();
        else if (this == Company) onCompany();
        else if (this == Group) onGroup();
        else if (this == Opportunity) onOpportunity();
        else if (this == Product) onProduct();
        else otherwise(Value);
    }
}
