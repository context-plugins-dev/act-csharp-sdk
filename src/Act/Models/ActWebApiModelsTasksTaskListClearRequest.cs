using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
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

    public virtual bool Equals(ActWebApiModelsTasksTaskListClearRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Result.ValueEquals(other.Result)
            && History.ValueEquals(other.History)
            && Tasks.ValueEquals(other.Tasks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Result);
        hash.AddValue(History);
        hash.AddValue(Tasks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
