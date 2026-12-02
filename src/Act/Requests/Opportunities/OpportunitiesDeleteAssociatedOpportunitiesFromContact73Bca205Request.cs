using System.Collections.Generic;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205 operation.
/// </summary>
public sealed record OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// List of opportunity identifiers.
    /// </summary>
    public IReadOnlyList<string>? Opportunities { get; init; }
}
