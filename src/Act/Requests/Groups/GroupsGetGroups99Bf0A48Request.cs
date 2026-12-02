namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsGetGroups99Bf0A48 operation.
/// </summary>
public sealed record GroupsGetGroups99Bf0A48Request
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }
}
