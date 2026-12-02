using System.Collections.Generic;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksPutDuplicateTasks207483Be operation.
/// </summary>
public sealed record TasksPutDuplicateTasks207483BeRequest
{
    /// <summary>
    /// List of tasks identifiers.
    /// </summary>
    public IReadOnlyList<string>? Tasks { get; init; }
}
