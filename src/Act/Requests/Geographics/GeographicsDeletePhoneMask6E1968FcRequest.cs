namespace Act.Requests.Geographics;

/// <summary>
/// The inputs of the GeographicsDeletePhoneMask6E1968Fc operation.
/// </summary>
public sealed record GeographicsDeletePhoneMask6E1968FcRequest
{
    /// <summary>
    /// The unique identifier (id) for a given mask.
    /// </summary>
    public required string Id { get; init; }
}
