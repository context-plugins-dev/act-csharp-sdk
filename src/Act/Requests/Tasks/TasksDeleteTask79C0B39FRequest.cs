namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksDeleteTask79C0B39F operation.
/// </summary>
public sealed record TasksDeleteTask79C0B39FRequest
{
    /// <summary>
    /// A unique identifier (id) for a given task.
    /// </summary>
    public required string TaskId { get; init; }
}
