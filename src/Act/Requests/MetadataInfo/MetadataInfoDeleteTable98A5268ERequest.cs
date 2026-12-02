namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoDeleteTable98A5268E operation.
/// </summary>
public sealed record MetadataInfoDeleteTable98A5268ERequest
{
    /// <summary>
    /// The name of the custom entity to delete.
    /// </summary>
    public required string RecordType { get; init; }
}
