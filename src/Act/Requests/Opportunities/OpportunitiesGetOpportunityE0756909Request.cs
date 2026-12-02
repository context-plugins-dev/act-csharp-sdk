namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetOpportunityE0756909 operation.
/// </summary>
public sealed record OpportunitiesGetOpportunityE0756909Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }
}
