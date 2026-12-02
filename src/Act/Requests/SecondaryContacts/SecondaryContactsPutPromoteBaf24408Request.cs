namespace Act.Requests.SecondaryContacts;

/// <summary>
/// The inputs of the SecondaryContactsPutPromoteBaf24408 operation.
/// </summary>
public sealed record SecondaryContactsPutPromoteBaf24408Request
{
    /// <summary>
    /// The unique identifier for the primary contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given secondary contact.
    /// </summary>
    public required string Id { get; init; }
}
