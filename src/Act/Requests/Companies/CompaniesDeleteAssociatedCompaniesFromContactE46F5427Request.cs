using System.Collections.Generic;

namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesDeleteAssociatedCompaniesFromContactE46F5427 operation.
/// </summary>
public sealed record CompaniesDeleteAssociatedCompaniesFromContactE46F5427Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// List of contact identifiers.
    /// </summary>
    public IReadOnlyList<string>? Companies { get; init; }
}
