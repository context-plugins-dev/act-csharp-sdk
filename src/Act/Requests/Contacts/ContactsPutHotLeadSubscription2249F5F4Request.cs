namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsPutHotLeadSubscription2249F5F4 operation.
/// </summary>
public sealed record ContactsPutHotLeadSubscription2249F5F4Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// If the contact will be subscribed to hot leads.
    /// </summary>
    public bool? Active { get; init; }
}
