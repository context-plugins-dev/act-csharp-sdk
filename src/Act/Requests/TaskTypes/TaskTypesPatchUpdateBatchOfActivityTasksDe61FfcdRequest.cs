using System.Collections.Generic;
using Act.Models;

namespace Act.Requests.TaskTypes;

/// <summary>
/// The inputs of the TaskTypesPatchUpdateBatchOfActivityTasksDe61Ffcd operation.
/// </summary>
public sealed record TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdRequest
{
    /// <summary>
    /// The list of custom task type.
    /// </summary>
    public required IReadOnlyList<ActWebApiModelsTaskTypesTaskType> Body { get; init; }
}
