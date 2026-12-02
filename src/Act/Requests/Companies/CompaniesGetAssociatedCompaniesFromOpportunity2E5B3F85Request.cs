namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85 operation.
/// </summary>
public sealed record CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }
}
