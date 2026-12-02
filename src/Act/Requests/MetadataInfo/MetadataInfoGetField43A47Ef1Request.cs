namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoGetField43A47Ef1 operation.
/// </summary>
public sealed record MetadataInfoGetField43A47Ef1Request
{
    /// <summary>
    /// Specifies the core mutable record types within the ACT! application (Company, Contact, Group, Opportunity, Product or any custom entity name).
    /// </summary>
    public required string RecordType { get; init; }

    /// <summary>
    /// A unique identifier for a field.
    /// </summary>
    public required string Id { get; init; }
}
