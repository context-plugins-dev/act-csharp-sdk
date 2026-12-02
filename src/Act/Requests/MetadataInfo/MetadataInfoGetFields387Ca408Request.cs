namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoGetFields387Ca408 operation.
/// </summary>
public sealed record MetadataInfoGetFields387Ca408Request
{
    /// <summary>
    /// Specifies the core mutable record types within the ACT! application (Company, Contact, Group, Opportunity, Product or any custom entity name).
    /// </summary>
    public required string RecordType { get; init; }

    /// <summary>
    /// This defines if it only shows customizable (false) metadata or visible (true) metadata
    /// </summary>
    public bool? ShowAll { get; init; }
}
