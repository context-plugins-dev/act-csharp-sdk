namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesGetCompanyAc884Df5 operation.
/// </summary>
public sealed record CompaniesGetCompanyAc884Df5Request
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }
}
