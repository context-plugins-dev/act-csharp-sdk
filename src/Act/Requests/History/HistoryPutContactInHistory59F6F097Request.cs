namespace Act.Requests.History;

/// <summary>
/// The inputs of the HistoryPutContactInHistory59F6F097 operation.
/// </summary>
public sealed record HistoryPutContactInHistory59F6F097Request
{
    /// <summary>
    /// The unique identifier (id) for a given history item.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact that is associated with a history item.
    /// </summary>
    public required string ContactId { get; init; }
}
