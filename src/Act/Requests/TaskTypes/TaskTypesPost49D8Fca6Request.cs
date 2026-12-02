using System.Collections.Generic;
using Act.Models;

namespace Act.Requests.TaskTypes;

/// <summary>
/// The inputs of the TaskTypesPost49D8Fca6 operation.
/// </summary>
public sealed record TaskTypesPost49D8Fca6Request
{
    public int? Id { get; init; }

    public string? Name { get; init; }

    public string? Description { get; init; }

    public bool? IsActive { get; init; }

    public bool? IsCustom { get; init; }

    /// <summary>
    /// Indicate that the task type can be deleted.
    /// </summary>
    public bool? IsDeletable { get; init; }

    public string? TaskTypeGuid { get; init; }

    public IReadOnlyList<ActWebApiModelsTaskTypesTaskTypesHistoryType>? HistoryTypes { get; init; }

    public ActWebApiModelsPreferencesTaskDefaultPreferences? DefaultPreferences { get; init; }
}
