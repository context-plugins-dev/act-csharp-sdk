namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsGetAssociatedGroupsFromContact584D5498 operation.
/// </summary>
public sealed record GroupsGetAssociatedGroupsFromContact584D5498Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }
}
