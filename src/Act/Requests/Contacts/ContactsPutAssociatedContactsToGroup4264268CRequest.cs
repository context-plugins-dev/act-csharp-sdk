using System.Collections.Generic;
using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsPutAssociatedContactsToGroup4264268C operation.
/// </summary>
public sealed record ContactsPutAssociatedContactsToGroup4264268CRequest
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }

    /// <summary>
    /// List of contact identifiers.
    /// </summary>
    public IReadOnlyList<string>? Contacts { get; init; }
}
