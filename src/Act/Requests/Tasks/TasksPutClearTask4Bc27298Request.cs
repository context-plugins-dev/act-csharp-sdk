using Act.Models;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksPutClearTask4Bc27298 operation.
/// </summary>
public sealed record TasksPutClearTask4Bc27298Request
{
    /// <summary>
    /// The unique identifier (id) for a given tasks.
    /// </summary>
    public required string TaskId { get; init; }

    public ActWebApiModelsTasksClearResultType? Result { get; init; }

    /// <summary>
    /// Creates a history when clearing an activity
    /// </summary>
    public ActWebApiModelsTasksClearTaskHistory? History { get; init; }
}
