using System.Collections.Generic;
using Act.Models;

namespace Act.Requests.Teams;

/// <summary>
/// The inputs of the TeamsPost80B0D373 operation.
/// </summary>
public sealed record TeamsPost80B0D373Request
{
    public string? Id { get; init; }

    public string? Name { get; init; }

    public string? Description { get; init; }

    public IReadOnlyList<ActWebApiModelsUsersUserInfo>? Roster { get; init; }
}
