namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPostOpportunityStageB14F6438 operation.
/// </summary>
public sealed record OpportunitiesPostOpportunityStageB14F6438Request
{
    /// <summary>
    /// The unique identifier (id) for a given process.
    /// </summary>
    public required string ProcessId { get; init; }

    /// <summary>
    /// The name of the stage.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The description of the stage.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The probability of the stage.
    /// </summary>
    public int? Probability { get; init; }

    /// <summary>
    /// The order of the stage progresses throw the process lifecycle.
    /// </summary>
    public int? Number { get; init; }
}
