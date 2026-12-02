using System.Collections.Generic;
using Act.Models;

namespace Act.Requests.TaskTypes;

/// <summary>
/// The inputs of the TaskTypesPatchC3E0417B operation.
/// </summary>
public sealed record TaskTypesPatchC3E0417BRequest
{
    /// <summary>
    /// The unique identifier (id) for a given custom task type.
    /// </summary>
    public required int IdTemplate { get; init; }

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
