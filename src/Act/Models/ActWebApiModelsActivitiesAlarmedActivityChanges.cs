using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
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

    public virtual bool Equals(ActWebApiModelsActivitiesAlarmedActivityChanges? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeletedIds.ValueEquals(other.DeletedIds)
            && Alarms.ValueEquals(other.Alarms)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeletedIds);
        hash.AddValue(Alarms);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
