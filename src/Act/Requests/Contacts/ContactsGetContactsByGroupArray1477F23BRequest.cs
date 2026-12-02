using System.Collections.Generic;
using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetContactsByGroupArray1477F23B operation.
/// </summary>
public sealed record ContactsGetContactsByGroupArray1477F23BRequest
{
    /// <summary>
    /// An comma-delimited string array of unique identifier (id) for a given group.
    /// </summary>
    public IReadOnlyList<string>? Ids { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }
}
