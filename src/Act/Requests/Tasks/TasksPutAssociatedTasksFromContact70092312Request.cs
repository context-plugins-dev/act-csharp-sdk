namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksPutAssociatedTasksFromContact70092312 operation.
/// </summary>
public sealed record TasksPutAssociatedTasksFromContact70092312Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given task.
    /// </summary>
    public required string TaskId { get; init; }
}
