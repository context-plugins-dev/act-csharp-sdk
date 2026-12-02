namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsGetAssociatedGroupsFromGroup163D567E operation.
/// </summary>
public sealed record GroupsGetAssociatedGroupsFromGroup163D567ERequest
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }
}
