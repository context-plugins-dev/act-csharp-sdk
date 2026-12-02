using System.Collections.Generic;
using Act.Models.Enums;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015 operation.
/// </summary>
public sealed record OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Request
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }

    /// <summary>
    /// List of opportunity identifiers.
    /// </summary>
    public IReadOnlyList<string>? Opportunities { get; init; }
}
