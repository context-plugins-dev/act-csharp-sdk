namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsGetDynamicListCriteria02B7B98D operation.
/// </summary>
public sealed record GroupsGetDynamicListCriteria02B7B98DRequest
{
    /// <summary>
    /// The unique identifier (id) for a given list
    /// </summary>
    public required string ListId { get; init; }
}
