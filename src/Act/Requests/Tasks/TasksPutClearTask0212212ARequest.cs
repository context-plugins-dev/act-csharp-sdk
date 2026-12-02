using System.Collections.Generic;
using Act.Models;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksPutClearTask0212212A operation.
/// </summary>
public sealed record TasksPutClearTask0212212ARequest
{
    public ActWebApiModelsTasksClearResultType? Result { get; init; }

    /// <summary>
    /// Creates a history when clearing an activity
    /// </summary>
    public ActWebApiModelsTasksClearTaskHistory? History { get; init; }

    /// <summary>
    /// List of tasks identifiers.
    /// </summary>
    public IReadOnlyList<string>? Tasks { get; init; }
}
