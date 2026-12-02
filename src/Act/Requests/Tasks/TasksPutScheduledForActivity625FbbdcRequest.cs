namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksPutScheduledForActivity625Fbbdc operation.
/// </summary>
public sealed record TasksPutScheduledForActivity625FbbdcRequest
{
    /// <summary>
    /// The unique identifier (id) for a given task.
    /// </summary>
    public required string TaskId { get; init; }

    /// <summary>
    /// The unique identifier (id) for the user that is organizing the task (ScheduledFor).
    /// </summary>
    public required string UserId { get; init; }
}
