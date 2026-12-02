using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsPutGroupAccessors2D0Dd7Fe operation.
/// </summary>
public sealed record GroupsPutGroupAccessors2D0Dd7FeRequest
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// Defines the entity's access level.
    /// </summary>
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// The accessors that have been selected for limited access.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsUsersAccessor>? Accessors { get; init; }
}
