namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetOpportunityProducts8E133Cee operation.
/// </summary>
public sealed record OpportunitiesGetOpportunityProducts8E133CeeRequest
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }
}
