namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037 operation.
/// </summary>
public sealed record CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }
}
