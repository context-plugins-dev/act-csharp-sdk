namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsDeleteAssociatedContactsFromCompanyBf82Bc0F operation.
/// </summary>
public sealed record ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FRequest
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }
}
