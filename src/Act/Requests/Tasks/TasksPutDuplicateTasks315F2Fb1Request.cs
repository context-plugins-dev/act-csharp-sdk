namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksPutDuplicateTasks315F2Fb1 operation.
/// </summary>
public sealed record TasksPutDuplicateTasks315F2Fb1Request
{
    /// <summary>
    /// The unique identifier (id) for a given tasks.
    /// </summary>
    public required string TaskId { get; init; }
}
