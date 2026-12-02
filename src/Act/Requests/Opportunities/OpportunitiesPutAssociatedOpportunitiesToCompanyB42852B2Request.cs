namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2 operation.
/// </summary>
public sealed record OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Request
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
