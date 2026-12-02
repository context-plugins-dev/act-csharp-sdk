namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315Ea operation.
/// </summary>
public sealed record OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaRequest
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }
}
