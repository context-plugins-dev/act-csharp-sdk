namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsDeleteAssociatedGroupsFromContactD64A54E1 operation.
/// </summary>
public sealed record GroupsDeleteAssociatedGroupsFromContactD64A54E1Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string GroupId { get; init; }
}
