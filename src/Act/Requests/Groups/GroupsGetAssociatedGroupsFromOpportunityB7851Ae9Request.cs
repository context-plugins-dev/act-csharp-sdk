namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsGetAssociatedGroupsFromOpportunityB7851Ae9 operation.
/// </summary>
public sealed record GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }
}
