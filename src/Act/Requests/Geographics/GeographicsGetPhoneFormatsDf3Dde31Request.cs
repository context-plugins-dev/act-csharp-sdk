namespace Act.Requests.Geographics;

/// <summary>
/// The inputs of the GeographicsGetPhoneFormatsDf3Dde31 operation.
/// </summary>
public sealed record GeographicsGetPhoneFormatsDf3Dde31Request
{
    /// <summary>
    /// Refreshing the Act! phone format mask cache.
    /// </summary>
    public bool? Refresh { get; init; }
}
