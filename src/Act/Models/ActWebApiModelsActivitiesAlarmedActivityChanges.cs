using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Represents the result of a poll for alarm updates: activities whose alarm state
///             has changed since the client last checked.
/// </summary>
public record ActWebApiModelsActivitiesAlarmedActivityChanges
{
    /// <summary>
    /// Activity IDs from the client's tracked set that are no longer alarmed
    ///             (cleared, snoozed past expiry, or deleted).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletedIds")]
    public IReadOnlyList<string>? DeletedIds { get; init; }

    /// <summary>
    /// The current state of alarmed activities matching the requested IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarms")]
    public IReadOnlyList<ActWebApiModelsActivitiesAlarmedActivity>? Alarms { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
