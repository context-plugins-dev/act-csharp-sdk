namespace Act.Requests.CustomEntities;

/// <summary>
/// The inputs of the CustomEntitiesDeleteB426Ab4B operation.
/// </summary>
public sealed record CustomEntitiesDeleteB426Ab4BRequest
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
