using System.Collections.Generic;

namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2 operation.
/// </summary>
public sealed record CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Request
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
