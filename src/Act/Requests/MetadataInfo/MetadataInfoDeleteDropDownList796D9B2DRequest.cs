namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoDeleteDropDownList796D9B2D operation.
/// </summary>
public sealed record MetadataInfoDeleteDropDownList796D9B2DRequest
{
    /// <summary>
    /// The unique identifier (id) for a given drop-down list.
    /// </summary>
    public required string Id { get; init; }
}
