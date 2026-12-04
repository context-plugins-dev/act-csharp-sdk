using Act.Models;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPatchOpportunityStage33Fd1F55 operation.
/// </summary>
public sealed record OpportunitiesPatchOpportunityStage33Fd1F55Request
{
    /// <summary>
    /// The unique identifier (id) for a given stage.
    /// </summary>
    public required string StageId { get; init; }

    /// <summary>
    /// Gets the unique identifier of the stage.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// Gets/Sets the name of the stage.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Gets/Sets the description of the stage.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets/Sets the probability of the stage.
    /// </summary>
    public int? Probability { get; init; }

    /// <summary>
    /// The order of the stage progresses throw the process lifecycle.
    /// </summary>
    public int? Number { get; init; }

    /// <summary>
    /// Represents the current process for a given opportunity
    /// </summary>
    public ActWebApiModelsOpportunitiesProcessVariantAziqqt? Process { get; init; }
}
