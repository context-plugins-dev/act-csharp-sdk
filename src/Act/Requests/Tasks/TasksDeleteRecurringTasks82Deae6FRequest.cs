namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksDeleteRecurringTasks82Deae6F operation.
/// </summary>
public sealed record TasksDeleteRecurringTasks82Deae6FRequest
{
    /// <summary>
    /// The unique identifier (id) for a given recurring tasks.
    /// </summary>
    public required string RecurringId { get; init; }
}
