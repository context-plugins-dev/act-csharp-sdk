namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoGetField92E2951A operation.
/// </summary>
public sealed record MetadataInfoGetField92E2951ARequest
{
    /// <summary>
    /// A unique identifier for a field.
    /// </summary>
    public required string Id { get; init; }
}
