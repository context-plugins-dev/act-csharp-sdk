using System.Collections.Generic;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksDeleteTasks1Fef77B8 operation.
/// </summary>
public sealed record TasksDeleteTasks1Fef77B8Request
{
    /// <summary>
    /// List of tasks identifiers.
    /// </summary>
    public IReadOnlyList<string>? Tasks { get; init; }
}
