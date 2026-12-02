namespace Act.Requests.History;

/// <summary>
/// The inputs of the HistoryDeleteContact20F52D44 operation.
/// </summary>
public sealed record HistoryDeleteContact20F52D44Request
{
    /// <summary>
    /// The unique identifier (id) for a given history item.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact that is associated with history item.
    /// </summary>
    public required string ContactId { get; init; }
}
