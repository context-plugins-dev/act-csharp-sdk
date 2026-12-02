using System.Collections.Generic;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsPutAssociatedContactsToOpportunityC1B26508 operation.
/// </summary>
public sealed record ContactsPutAssociatedContactsToOpportunityC1B26508Request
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
