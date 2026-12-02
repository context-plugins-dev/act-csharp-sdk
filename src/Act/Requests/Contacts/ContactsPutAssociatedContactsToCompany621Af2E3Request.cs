namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsPutAssociatedContactsToCompany621Af2E3 operation.
/// </summary>
public sealed record ContactsPutAssociatedContactsToCompany621Af2E3Request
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
