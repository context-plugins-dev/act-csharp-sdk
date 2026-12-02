using System.Collections.Generic;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetOpportunityListCda0Cd53 operation.
/// </summary>
public sealed record OpportunitiesGetOpportunityListCda0Cd53Request
{
    /// <summary>
    /// An array of unique identifier (id) for a given tasks.
    /// </summary>
    public required IReadOnlyList<string> Ids { get; init; }
}
