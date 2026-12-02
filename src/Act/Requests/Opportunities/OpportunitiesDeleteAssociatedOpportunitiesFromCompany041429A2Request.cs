using System.Collections.Generic;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2 operation.
/// </summary>
public sealed record OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Request
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }

    /// <summary>
    /// List of opportunity identifiers.
    /// </summary>
    public IReadOnlyList<string>? Opportunities { get; init; }
}
