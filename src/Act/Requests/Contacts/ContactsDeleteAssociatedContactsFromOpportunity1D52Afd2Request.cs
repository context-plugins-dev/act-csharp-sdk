using System.Collections.Generic;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2 operation.
/// </summary>
public sealed record ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// List of contact identifiers.
    /// </summary>
    public IReadOnlyList<string>? Contacts { get; init; }
}
