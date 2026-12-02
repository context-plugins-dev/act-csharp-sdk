using System.Collections.Generic;

namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsDeleteAssociatedGroupsFromContactCfef8Edf operation.
/// </summary>
public sealed record GroupsDeleteAssociatedGroupsFromContactCfef8EdfRequest
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// List of group identifiers.
    /// </summary>
    public IReadOnlyList<string>? Groups { get; init; }
}
