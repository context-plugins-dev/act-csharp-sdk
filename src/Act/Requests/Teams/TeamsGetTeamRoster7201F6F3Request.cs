namespace Act.Requests.Teams;

/// <summary>
/// The inputs of the TeamsGetTeamRoster7201F6F3 operation.
/// </summary>
public sealed record TeamsGetTeamRoster7201F6F3Request
{
    /// <summary>
    /// The team name or id.
    /// </summary>
    public required string TeamNameOrId { get; init; }
}
