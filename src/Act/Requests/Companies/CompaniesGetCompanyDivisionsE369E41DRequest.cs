namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesGetCompanyDivisionsE369E41D operation.
/// </summary>
public sealed record CompaniesGetCompanyDivisionsE369E41DRequest
{
    /// <summary>
    /// The unique identifier (id) for the company.
    /// </summary>
    public required string CompanyId { get; init; }
}
