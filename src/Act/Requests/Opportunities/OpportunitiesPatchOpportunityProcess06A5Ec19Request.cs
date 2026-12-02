using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPatchOpportunityProcess06A5Ec19 operation.
/// </summary>
public sealed record OpportunitiesPatchOpportunityProcess06A5Ec19Request
{
    /// <summary>
    /// The unique identifier (id) for a given process.
    /// </summary>
    public required string ProcessId { get; init; }

    /// <summary>
    /// Gets the unique identifier of the process.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// The name of the process.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The description of the process.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The description of the process.
    /// </summary>
    public StatusActWebApiGroupsApi? Status { get; init; }

    /// <summary>
    /// Count of stages of current process
    /// </summary>
    public int? StagesCount { get; init; }

    /// <summary>
    /// Customized stages for the new process
    /// </summary>
    public IReadOnlyList<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>? Stages { get; init; }
}
