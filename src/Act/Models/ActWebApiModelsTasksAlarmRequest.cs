using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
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

    public virtual bool Equals(ActWebApiModelsTasksAlarmRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActivityIds.ValueEquals(other.ActivityIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActivityIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
