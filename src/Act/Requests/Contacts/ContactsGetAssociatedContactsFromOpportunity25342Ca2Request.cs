using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetAssociatedContactsFromOpportunity25342Ca2 operation.
/// </summary>
public sealed record ContactsGetAssociatedContactsFromOpportunity25342Ca2Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }
}
