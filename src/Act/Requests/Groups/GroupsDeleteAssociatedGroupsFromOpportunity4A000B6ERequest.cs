using System.Collections.Generic;

namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsDeleteAssociatedGroupsFromOpportunity4A000B6E operation.
/// </summary>
public sealed record GroupsDeleteAssociatedGroupsFromOpportunity4A000B6ERequest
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
