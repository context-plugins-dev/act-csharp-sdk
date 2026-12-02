namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetContactAccessLevel1Fd81Cbe operation.
/// </summary>
public sealed record ContactsGetContactAccessLevel1Fd81CbeRequest
{
    /// <summary>
    /// The unique identifier for the contact.
    /// </summary>
    public required string ContactId { get; init; }
}
