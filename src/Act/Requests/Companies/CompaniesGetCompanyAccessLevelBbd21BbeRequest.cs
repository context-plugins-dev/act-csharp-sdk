namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesGetCompanyAccessLevelBbd21Bbe operation.
/// </summary>
public sealed record CompaniesGetCompanyAccessLevelBbd21BbeRequest
{
    /// <summary>
    /// The unique identifier for the company.
    /// </summary>
    public required string CompanyId { get; init; }
}
