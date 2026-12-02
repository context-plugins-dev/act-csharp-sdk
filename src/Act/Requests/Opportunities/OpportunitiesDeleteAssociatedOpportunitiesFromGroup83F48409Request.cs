using System.Collections.Generic;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409 operation.
/// </summary>
public sealed record OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Request
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// List of opportunity identifiers.
    /// </summary>
    public IReadOnlyList<string>? Opportunities { get; init; }
}
