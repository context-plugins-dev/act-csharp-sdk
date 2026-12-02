namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetOpportunityProductB07Eb976 operation.
/// </summary>
public sealed record OpportunitiesGetOpportunityProductB07Eb976Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given opportunity product.
    /// </summary>
    public required string ProductId { get; init; }
}
