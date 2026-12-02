namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesDeleteOpportunityProduct82B0765D operation.
/// </summary>
public sealed record OpportunitiesDeleteOpportunityProduct82B0765DRequest
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given product that is associated with a opportunity.
    /// </summary>
    public required string ProductId { get; init; }
}
