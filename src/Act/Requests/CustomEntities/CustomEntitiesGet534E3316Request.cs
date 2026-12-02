namespace Act.Requests.CustomEntities;

/// <summary>
/// The inputs of the CustomEntitiesGet534E3316 operation.
/// </summary>
public sealed record CustomEntitiesGet534E3316Request
{
    /// <summary>
    /// The name of the custom entity.
    /// </summary>
    public required string EntityName { get; init; }
}
