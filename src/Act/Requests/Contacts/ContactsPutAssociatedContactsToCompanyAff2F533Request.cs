using System.Collections.Generic;
using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsPutAssociatedContactsToCompanyAff2F533 operation.
/// </summary>
public sealed record ContactsPutAssociatedContactsToCompanyAff2F533Request
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }

    /// <summary>
    /// List of contact identifiers.
    /// </summary>
    public IReadOnlyList<string>? Contacts { get; init; }
}
