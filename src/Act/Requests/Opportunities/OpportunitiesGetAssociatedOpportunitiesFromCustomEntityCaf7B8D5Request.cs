namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5 operation.
/// </summary>
public sealed record OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Request
{
    /// <summary>
    /// The name of the custom entity.
    /// </summary>
    public required string EntityName { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given entity row
    /// </summary>
    public required string Id { get; init; }
}
