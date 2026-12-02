namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetAssociatedOpportunitiesFromContactDfc33Eae operation.
/// </summary>
public sealed record OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeRequest
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }
}
