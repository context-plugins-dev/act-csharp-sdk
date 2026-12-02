using System.Collections.Generic;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsPutDuplicateContacts5Bfa5E9A operation.
/// </summary>
public sealed record ContactsPutDuplicateContacts5Bfa5E9ARequest
{
    /// <summary>
    /// Duplicate contact will only primary fields: {Primary Fields: True | All Fields: false
    /// </summary>
    public bool? PrimaryFields { get; init; }

    /// <summary>
    /// List of contact identifiers.
    /// </summary>
    public IReadOnlyList<string>? Contacts { get; init; }
}
