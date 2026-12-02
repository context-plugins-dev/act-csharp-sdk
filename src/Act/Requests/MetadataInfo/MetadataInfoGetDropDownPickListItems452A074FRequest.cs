namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoGetDropDownPickListItems452A074F operation.
/// </summary>
public sealed record MetadataInfoGetDropDownPickListItems452A074FRequest
{
    /// <summary>
    /// The unique identifier (id) for a given PickList.
    /// </summary>
    public required string List { get; init; }
}
