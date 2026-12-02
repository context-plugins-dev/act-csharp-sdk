namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoGetPicklist0Eaac225 operation.
/// </summary>
public sealed record MetadataInfoGetPicklist0Eaac225Request
{
    /// <summary>
    /// A unique identifier for a field.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifies the core mutable types within the ACT! application (Company, Contact, Group, Opportunity, Product or any custom entity name).
    /// </summary>
    public required string RecordType { get; init; }

    /// <summary>
    /// This defines if it only shows customizable (false) metadata or visible (true) metadata
    /// </summary>
    public bool? ShowAll { get; init; }
}
