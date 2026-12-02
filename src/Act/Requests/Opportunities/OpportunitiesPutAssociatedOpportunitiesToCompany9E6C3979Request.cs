using System.Collections.Generic;
using Act.Models.Enums;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979 operation.
/// </summary>
public sealed record OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Request
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }

    /// <summary>
    /// Phone formats: None: APC Local Format, E164: Internation Format
    /// </summary>
    public PhoneFormat? PhoneFormat { get; init; }

    /// <summary>
    /// List of opportunity identifiers.
    /// </summary>
    public IReadOnlyList<string>? Opportunities { get; init; }
}
