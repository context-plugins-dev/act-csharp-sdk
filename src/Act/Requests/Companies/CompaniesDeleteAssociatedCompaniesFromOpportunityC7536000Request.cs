using System.Collections.Generic;

namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000 operation.
/// </summary>
public sealed record CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// List of contact identifiers.
    /// </summary>
    public IReadOnlyList<string>? Companies { get; init; }
}
