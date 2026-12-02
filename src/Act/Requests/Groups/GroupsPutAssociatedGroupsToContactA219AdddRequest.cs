using System.Collections.Generic;

namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsPutAssociatedGroupsToContactA219Addd operation.
/// </summary>
public sealed record GroupsPutAssociatedGroupsToContactA219AdddRequest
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
