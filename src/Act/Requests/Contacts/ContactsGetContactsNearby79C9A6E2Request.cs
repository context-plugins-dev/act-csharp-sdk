using Act.Models.Enums;

namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsGetContactsNearby79C9A6E2 operation.
/// </summary>
public sealed record ContactsGetContactsNearby79C9A6E2Request
{
    /// <summary>
    /// The angular distance of a place north or south of the earth's equator, or of a celestial object north or south of the celestial equator, usually expressed in degrees and minutes.
    /// </summary>
    public required double Latitude { get; init; }

    /// <summary>
    /// The angular distance of a place east or west of the meridian at Greenwich, England, or west of the standard meridian of a celestial object, usually expressed in degrees and minutes.
    /// </summary>
    public required double Longitude { get; init; }

    /// <summary>
    /// The circumference distance in kilometers from the given latitude and longitude.
    /// </summary>
    public required int Radius { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }
}
