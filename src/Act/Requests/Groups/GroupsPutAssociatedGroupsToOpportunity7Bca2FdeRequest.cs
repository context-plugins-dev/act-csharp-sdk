using System.Collections.Generic;

namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsPutAssociatedGroupsToOpportunity7Bca2Fde operation.
/// </summary>
public sealed record GroupsPutAssociatedGroupsToOpportunity7Bca2FdeRequest
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// List of group identifiers.
    /// </summary>
    public IReadOnlyList<string>? Groups { get; init; }
}
