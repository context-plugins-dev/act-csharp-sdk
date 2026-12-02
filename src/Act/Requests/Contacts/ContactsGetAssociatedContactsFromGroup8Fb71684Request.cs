using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetAssociatedContactsFromGroup8Fb71684 operation.
/// </summary>
public sealed record ContactsGetAssociatedContactsFromGroup8Fb71684Request
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }
}
