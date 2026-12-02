using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetContactE09Eb702 operation.
/// </summary>
public sealed record ContactsGetContactE09Eb702Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }
}
