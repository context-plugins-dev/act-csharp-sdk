namespace Act.Requests.Teams;

/// <summary>
/// The inputs of the TeamsGet0D2F7Cc7 operation.
/// </summary>
public sealed record TeamsGet0D2F7Cc7Request
{
    /// <summary>
    /// The unique identifier (id) for a given team.
    /// </summary>
    public required string Id { get; init; }
}
