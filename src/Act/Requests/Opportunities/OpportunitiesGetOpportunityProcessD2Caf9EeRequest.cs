namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetOpportunityProcessD2Caf9Ee operation.
/// </summary>
public sealed record OpportunitiesGetOpportunityProcessD2Caf9EeRequest
{
    /// <summary>
    /// The unique identifier (id) for a given process.
    /// </summary>
    public required string ProcessId { get; init; }
}
