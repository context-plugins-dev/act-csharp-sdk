namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoDeleteField96Acdbd0 operation.
/// </summary>
public sealed record MetadataInfoDeleteField96Acdbd0Request
{
    /// <summary>
    /// Specifies the core mutable record types within the ACT! application (Company, Contact, Group, Opportunity, Product or any custom entity name).
    /// </summary>
    public required string RecordType { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given drop-down list.
    /// </summary>
    public required string Id { get; init; }
}
