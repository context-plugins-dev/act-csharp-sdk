namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoGetAllowedDataTypesC0Bd5F64 operation.
/// </summary>
public sealed record MetadataInfoGetAllowedDataTypesC0Bd5F64Request
{
    /// <summary>
    /// Specifies the core mutable record types within the ACT! application (Company, Contact, Group, Opportunity, Product or any custom entity name).
    /// </summary>
    public string? RecordType { get; init; }
}
