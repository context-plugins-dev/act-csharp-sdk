namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoGetDropDownListE02B587D operation.
/// </summary>
public sealed record MetadataInfoGetDropDownListE02B587DRequest
{
    /// <summary>
    /// A unique identifier for a field.
    /// </summary>
    public required string Id { get; init; }
}
