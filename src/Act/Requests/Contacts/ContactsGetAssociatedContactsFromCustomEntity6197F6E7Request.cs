using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetAssociatedContactsFromCustomEntity6197F6E7 operation.
/// </summary>
public sealed record ContactsGetAssociatedContactsFromCustomEntity6197F6E7Request
{
    /// <summary>
    /// The name of the custom entity.
    /// </summary>
    public required string EntityName { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given entity row
    /// </summary>
    public required string Id { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }
}
