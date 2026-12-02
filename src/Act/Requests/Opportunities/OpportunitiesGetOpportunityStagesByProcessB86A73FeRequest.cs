namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetOpportunityStagesByProcessB86A73Fe operation.
/// </summary>
public sealed record OpportunitiesGetOpportunityStagesByProcessB86A73FeRequest
{
    /// <summary>
    /// The unique identifier (id) for a given process.
    /// </summary>
    public required string ProcessId { get; init; }
}
