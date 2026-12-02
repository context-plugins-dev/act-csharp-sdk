using System.Collections.Generic;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsDeleteAssociatedContactsFromGroupAcb6D180 operation.
/// </summary>
public sealed record ContactsDeleteAssociatedContactsFromGroupAcb6D180Request
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// List of contact identifiers.
    /// </summary>
    public IReadOnlyList<string>? Contacts { get; init; }
}
