namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesDeleteOpportunityC205C3A0 operation.
/// </summary>
public sealed record OpportunitiesDeleteOpportunityC205C3A0Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }
}
