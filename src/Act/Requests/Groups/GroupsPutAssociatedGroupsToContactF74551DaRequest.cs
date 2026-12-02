namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsPutAssociatedGroupsToContactF74551Da operation.
/// </summary>
public sealed record GroupsPutAssociatedGroupsToContactF74551DaRequest
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }
}
