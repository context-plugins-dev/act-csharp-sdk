namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4Cf operation.
/// </summary>
public sealed record OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfRequest
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }
}
