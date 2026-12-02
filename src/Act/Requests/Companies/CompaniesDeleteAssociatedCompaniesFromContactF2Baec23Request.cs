namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesDeleteAssociatedCompaniesFromContactF2Baec23 operation.
/// </summary>
public sealed record CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }
}
