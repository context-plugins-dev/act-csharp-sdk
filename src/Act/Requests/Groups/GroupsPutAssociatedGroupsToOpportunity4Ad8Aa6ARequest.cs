namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6A operation.
/// </summary>
public sealed record GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6ARequest
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }
}
