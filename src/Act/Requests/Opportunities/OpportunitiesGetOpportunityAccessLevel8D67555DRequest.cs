namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetOpportunityAccessLevel8D67555D operation.
/// </summary>
public sealed record OpportunitiesGetOpportunityAccessLevel8D67555DRequest
{
    /// <summary>
    /// The unique identifier for the opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }
}
