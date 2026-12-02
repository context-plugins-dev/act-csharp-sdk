using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsPutContactAccessors626023E8 operation.
/// </summary>
public sealed record ContactsPutContactAccessors626023E8Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// Defines the entity's access level.
    /// </summary>
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// The accessors that have been selected for limited access.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsUsersAccessor>? Accessors { get; init; }
}
