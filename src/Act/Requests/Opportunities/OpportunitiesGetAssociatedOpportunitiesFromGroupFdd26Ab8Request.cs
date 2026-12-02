namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8 operation.
/// </summary>
public sealed record OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Request
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }
}
