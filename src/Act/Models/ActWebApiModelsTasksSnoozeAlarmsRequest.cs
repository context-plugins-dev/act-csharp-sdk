using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Request model for snoozing one or more activity alarms.
/// </summary>
public record ActWebApiModelsTasksSnoozeAlarmsRequest
{
    /// <summary>
    /// The ActivityID values of the activities whose alarms should be snoozed.
    ///             Corresponds to the ActivityID field returned by the alarm endpoints.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activityIds")]
    public IReadOnlyList<string>? ActivityIds { get; init; }

    /// <summary>
    /// The number of minutes to snooze the alarms for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snoozeMinutes")]
    public int? SnoozeMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsTasksSnoozeAlarmsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActivityIds.ValueEquals(other.ActivityIds)
            && SnoozeMinutes.ValueEquals(other.SnoozeMinutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActivityIds);
        hash.AddValue(SnoozeMinutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
