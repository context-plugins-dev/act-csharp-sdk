namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesDeleteCompanyB5D7C6B0 operation.
/// </summary>
public sealed record CompaniesDeleteCompanyB5D7C6B0Request
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }
}
