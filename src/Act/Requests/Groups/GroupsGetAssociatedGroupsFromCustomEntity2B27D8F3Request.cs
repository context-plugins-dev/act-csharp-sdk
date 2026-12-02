namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3 operation.
/// </summary>
public sealed record GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Request
{
    /// <summary>
    /// The name of the custom entity.
    /// </summary>
    public required string EntityName { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given entity row
    /// </summary>
    public required string Id { get; init; }
}
