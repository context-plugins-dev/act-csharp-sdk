namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsDeleteContact59870332 operation.
/// </summary>
public sealed record ContactsDeleteContact59870332Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }
}
