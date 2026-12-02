namespace Act.Requests.Teams;

/// <summary>
/// The inputs of the TeamsDelete271736Ca operation.
/// </summary>
public sealed record TeamsDelete271736CaRequest
{
    /// <summary>
    /// The unique identifier (id) for a given team.
    /// </summary>
    public required string Id { get; init; }
}
