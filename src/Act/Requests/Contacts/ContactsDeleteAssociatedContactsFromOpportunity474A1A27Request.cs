namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsDeleteAssociatedContactsFromOpportunity474A1A27 operation.
/// </summary>
public sealed record ContactsDeleteAssociatedContactsFromOpportunity474A1A27Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }
}
