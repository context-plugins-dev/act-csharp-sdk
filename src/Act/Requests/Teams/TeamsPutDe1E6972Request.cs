using System.Collections.Generic;
using Act.Models;

namespace Act.Requests.Teams;

/// <summary>
/// The inputs of the TeamsPutDe1E6972 operation.
/// </summary>
public sealed record TeamsPutDe1E6972Request
{
    /// <summary>
    /// The unique identifier (id) for a given team.
    /// </summary>
    public required string IdTemplate { get; init; }

    public string? Id { get; init; }

    public string? Name { get; init; }

    public string? Description { get; init; }

    public IReadOnlyList<ActWebApiModelsUsersUserInfo>? Roster { get; init; }
}
