using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetContacts70C5959A operation.
/// </summary>
public sealed record ContactsGetContacts70C5959ARequest
{
    public PhoneFormat? PhoneFormat { get; init; }
}
