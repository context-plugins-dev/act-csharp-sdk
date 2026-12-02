namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsPutAssociatedContactsToGroupF1Ca97F7 operation.
/// </summary>
public sealed record ContactsPutAssociatedContactsToGroupF1Ca97F7Request
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }
}
