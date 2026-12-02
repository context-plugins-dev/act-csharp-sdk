namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesPutAssociatedCompaniesToOpportunityD9F284C2 operation.
/// </summary>
public sealed record CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Request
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
