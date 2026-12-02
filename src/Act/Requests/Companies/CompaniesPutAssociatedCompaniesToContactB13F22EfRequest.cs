using System.Collections.Generic;

namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesPutAssociatedCompaniesToContactB13F22Ef operation.
/// </summary>
public sealed record CompaniesPutAssociatedCompaniesToContactB13F22EfRequest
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
