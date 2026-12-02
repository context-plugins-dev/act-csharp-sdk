using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Request model for the bulk clear-alarms operation.
/// </summary>
public record ActWebApiModelsTasksClearAlarmsRequest
{
    /// <summary>
    /// IDs of the alarms to clear. Accepts either the 44-character composite format
    ///             (activityId + MMddyyyy, as returned by the alarms endpoint) or a plain 36-character
    ///             GUID (activityId only). When a GUID-only ID is provided, all occurrences of that
    ///             activity within the configured search range are cleared.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ids")]
    public IReadOnlyList<string>? Ids { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
