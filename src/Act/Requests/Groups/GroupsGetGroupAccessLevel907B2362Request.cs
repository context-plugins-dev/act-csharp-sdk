namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsGetGroupAccessLevel907B2362 operation.
/// </summary>
public sealed record GroupsGetGroupAccessLevel907B2362Request
{
    /// <summary>
    /// The unique identifier for the group.
    /// </summary>
    public required string GroupId { get; init; }
}
