namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoGetField76332063 operation.
/// </summary>
public sealed record MetadataInfoGetField76332063Request
{
    /// <summary>
    /// This defines if it only shows customizable (false) metadata or visible (true) metadata
    /// </summary>
    public bool? ShowAll { get; init; }
}
