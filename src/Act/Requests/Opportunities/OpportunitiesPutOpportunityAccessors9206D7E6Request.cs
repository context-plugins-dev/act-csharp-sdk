using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPutOpportunityAccessors9206D7E6 operation.
/// </summary>
public sealed record OpportunitiesPutOpportunityAccessors9206D7E6Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// Defines the entity's access level.
    /// </summary>
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// The accessors that have been selected for limited access.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsUsersAccessor>? Accessors { get; init; }
}
