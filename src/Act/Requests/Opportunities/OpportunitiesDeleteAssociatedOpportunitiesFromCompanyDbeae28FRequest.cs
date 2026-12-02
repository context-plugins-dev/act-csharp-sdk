namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28F operation.
/// </summary>
public sealed record OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FRequest
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }
}
