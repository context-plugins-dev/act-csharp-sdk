using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetMyRecordA9Bca3Eb operation.
/// </summary>
public sealed record ContactsGetMyRecordA9Bca3EbRequest
{
    public PhoneFormat? PhoneFormat { get; init; }
}
