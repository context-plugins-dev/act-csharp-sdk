namespace Act.Requests.Geographics;

/// <summary>
/// The inputs of the GeographicsPutDefaultPhoneMaskB645F864 operation.
/// </summary>
public sealed record GeographicsPutDefaultPhoneMaskB645F864Request
{
    /// <summary>
    /// The unique identifier (id) for a given mask.
    /// </summary>
    public required string Id { get; init; }
}
