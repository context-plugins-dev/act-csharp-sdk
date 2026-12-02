using Act.Models.Enums;

namespace Act.Requests.SecondaryContacts;

/// <summary>
/// The inputs of the SecondaryContactsGetCd9Bb980 operation.
/// </summary>
public sealed record SecondaryContactsGetCd9Bb980Request
{
    /// <summary>
    /// The unique identifier for the primary contact.
    /// </summary>
    public required string ContactId { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }
}
