namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesDeleteOpportunityStageFbc359Ae operation.
/// </summary>
public sealed record OpportunitiesDeleteOpportunityStageFbc359AeRequest
{
    /// <summary>
    /// The unique identifier (id) for a given stage.
    /// </summary>
    public required string StageId { get; init; }
}
