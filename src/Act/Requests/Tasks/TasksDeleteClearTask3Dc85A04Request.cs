namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksDeleteClearTask3Dc85A04 operation.
/// </summary>
public sealed record TasksDeleteClearTask3Dc85A04Request
{
    /// <summary>
    /// The unique identifier (id) for a given tasks.
    /// </summary>
    public required string TaskId { get; init; }
}
