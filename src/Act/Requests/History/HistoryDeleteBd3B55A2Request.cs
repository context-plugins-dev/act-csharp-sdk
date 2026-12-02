namespace Act.Requests.History;

/// <summary>
/// The inputs of the HistoryDeleteBd3B55A2 operation.
/// </summary>
public sealed record HistoryDeleteBd3B55A2Request
{
    /// <summary>
    /// The unique identifier (id) for a given history entry.
    /// </summary>
    public required string Id { get; init; }
}
