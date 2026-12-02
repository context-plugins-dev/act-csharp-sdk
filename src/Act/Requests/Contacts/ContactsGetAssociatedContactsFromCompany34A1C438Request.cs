using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetAssociatedContactsFromCompany34A1C438 operation.
/// </summary>
public sealed record ContactsGetAssociatedContactsFromCompany34A1C438Request
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }
}
