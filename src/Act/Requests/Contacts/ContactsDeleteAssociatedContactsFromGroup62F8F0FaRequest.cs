namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsDeleteAssociatedContactsFromGroup62F8F0Fa operation.
/// </summary>
public sealed record ContactsDeleteAssociatedContactsFromGroup62F8F0FaRequest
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
