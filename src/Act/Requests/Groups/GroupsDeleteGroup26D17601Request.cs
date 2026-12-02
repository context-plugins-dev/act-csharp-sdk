namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsDeleteGroup26D17601 operation.
/// </summary>
public sealed record GroupsDeleteGroup26D17601Request
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }
}
