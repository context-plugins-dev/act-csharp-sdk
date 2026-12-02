namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsPutDuplicateContactsA9B3D92A operation.
/// </summary>
public sealed record ContactsPutDuplicateContactsA9B3D92ARequest
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// Duplicate contact will only primary fields: {Primary Fields: True | All Fields: false
    /// </summary>
    public bool? PrimaryFields { get; init; }
}
