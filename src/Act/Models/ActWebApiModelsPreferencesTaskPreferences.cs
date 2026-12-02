using System.Text.Json.Serialization;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// Activity preferences model.
/// </summary>
public record ActWebApiModelsPreferencesTaskPreferences
{
    /// <summary>
    /// When clearing tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clearingTasks")]
    public ClearingTasks? ClearingTasks { get; init; }

    /// <summary>
    /// Activity conflict checking.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskConflictChecking")]
    public bool? TaskConflictChecking { get; init; }

    /// <summary>
    /// Make new activity public.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("makeNewTaskPublic")]
    public bool? MakeNewTaskPublic { get; init; }

    /// <summary>
    /// Schedule separate activities.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingSeparateTasks")]
    public bool? SchedulingSeparateTasks { get; init; }

    /// <summary>
    /// Prompt to schedule an task for new contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleTaskForNewContact")]
    public bool? ScheduleTaskForNewContact { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
