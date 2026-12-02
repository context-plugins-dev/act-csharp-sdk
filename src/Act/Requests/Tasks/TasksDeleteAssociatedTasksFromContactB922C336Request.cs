namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksDeleteAssociatedTasksFromContactB922C336 operation.
/// </summary>
public sealed record TasksDeleteAssociatedTasksFromContactB922C336Request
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
