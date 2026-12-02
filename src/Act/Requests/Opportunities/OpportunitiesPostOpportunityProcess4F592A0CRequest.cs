using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPostOpportunityProcess4F592A0C operation.
/// </summary>
public sealed record OpportunitiesPostOpportunityProcess4F592A0CRequest
{
    /// <summary>
    /// The name of the process.
    /// </summary>
    public string? Name { get; init; }

    public Status1ActWebApiOpportunitiesApi? Status { get; init; }

    /// <summary>
    /// The description of the process.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Customized stages for the new process.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsOpportunitiesStageInfo>? Stages { get; init; }
}
