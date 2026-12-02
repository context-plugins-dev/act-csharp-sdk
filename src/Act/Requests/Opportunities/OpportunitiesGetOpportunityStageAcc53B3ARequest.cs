namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetOpportunityStageAcc53B3A operation.
/// </summary>
public sealed record OpportunitiesGetOpportunityStageAcc53B3ARequest
{
    /// <summary>
    /// The unique identifier (id) for a given stage.
    /// </summary>
    public required string StageId { get; init; }
}
