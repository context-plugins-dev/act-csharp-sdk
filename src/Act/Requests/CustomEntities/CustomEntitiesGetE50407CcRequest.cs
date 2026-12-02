namespace Act.Requests.CustomEntities;

/// <summary>
/// The inputs of the CustomEntitiesGetE50407Cc operation.
/// </summary>
public sealed record CustomEntitiesGetE50407CcRequest
{
    /// <summary>
    /// The name of the custom entity.
    /// </summary>
    public required string EntityName { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given custom entity.
    /// </summary>
    public required string Id { get; init; }
}
