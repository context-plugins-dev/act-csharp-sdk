namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPutAssociatedOpportunitiesToContact11F1253C operation.
/// </summary>
public sealed record OpportunitiesPutAssociatedOpportunitiesToContact11F1253CRequest
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }
}
