using System.Collections.Generic;
using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetContactsByIds55F074Bd operation.
/// </summary>
public sealed record ContactsGetContactsByIds55F074BdRequest
{
    /// <summary>
    /// A list of unique identifier (id) for a given contact.
    /// </summary>
    public required IReadOnlyList<string> Ids { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }
}
