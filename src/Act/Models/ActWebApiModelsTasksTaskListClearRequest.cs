using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Creates a history when clearing an activity
/// </summary>
public record ActWebApiModelsTasksTaskListClearRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("result")]
    public ActWebApiModelsTasksClearResultType? Result { get; init; }

    /// <summary>
    /// Creates a history when clearing an activity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("history")]
    public ActWebApiModelsTasksClearTaskHistory? History { get; init; }

    /// <summary>
    /// List of tasks identifiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tasks")]
    public IReadOnlyList<string>? Tasks { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
