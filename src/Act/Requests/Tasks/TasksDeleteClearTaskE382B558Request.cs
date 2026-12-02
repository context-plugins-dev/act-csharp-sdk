using System.Collections.Generic;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksDeleteClearTaskE382B558 operation.
/// </summary>
public sealed record TasksDeleteClearTaskE382B558Request
{
    /// <summary>
    /// List of tasks identifiers.
    /// </summary>
    public IReadOnlyList<string>? Tasks { get; init; }
}
