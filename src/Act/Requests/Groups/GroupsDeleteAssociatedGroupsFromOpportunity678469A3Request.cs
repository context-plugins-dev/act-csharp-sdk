namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsDeleteAssociatedGroupsFromOpportunity678469A3 operation.
/// </summary>
public sealed record GroupsDeleteAssociatedGroupsFromOpportunity678469A3Request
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
