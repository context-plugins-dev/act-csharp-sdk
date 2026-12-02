namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoGetDropDownPickListItemC1E8E2A4 operation.
/// </summary>
public sealed record MetadataInfoGetDropDownPickListItemC1E8E2A4Request
{
    /// <summary>
    /// The unique identifier (id) for a given PickList.
    /// </summary>
    public required string List { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given item within a PickList.
    /// </summary>
    public required string Item { get; init; }
}
