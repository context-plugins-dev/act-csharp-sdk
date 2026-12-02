using System.Collections.Generic;
using Act.Models;

namespace Act.Requests.Teams;

/// <summary>
/// The inputs of the TeamsPatch90233207 operation.
/// </summary>
public sealed record TeamsPatch90233207Request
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
