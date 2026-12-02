namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesDeleteOpportunityProcess97684F2C operation.
/// </summary>
public sealed record OpportunitiesDeleteOpportunityProcess97684F2CRequest
{
    /// <summary>
    /// The unique identifier (id) for a given process.
    /// </summary>
    public required string ProcessId { get; init; }
}
