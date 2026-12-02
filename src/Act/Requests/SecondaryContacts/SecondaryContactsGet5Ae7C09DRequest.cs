using Act.Models.Enums;

namespace Act.Requests.SecondaryContacts;

/// <summary>
/// The inputs of the SecondaryContactsGet5Ae7C09D operation.
/// </summary>
public sealed record SecondaryContactsGet5Ae7C09DRequest
{
    /// <summary>
    /// The unique identifier for the primary contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string Id { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }
}
