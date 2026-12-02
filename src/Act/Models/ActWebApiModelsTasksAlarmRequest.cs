using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Request model for alarm operations that act on one or more activities.
/// </summary>
public record ActWebApiModelsTasksAlarmRequest
{
    /// <summary>
    /// The ActivityID values of the activities to act on.
    ///             Corresponds to the ActivityID field returned by the alarm endpoints.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activityIds")]
    public IReadOnlyList<string>? ActivityIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
