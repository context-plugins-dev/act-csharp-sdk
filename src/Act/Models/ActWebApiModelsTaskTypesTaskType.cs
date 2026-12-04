using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

public record ActWebApiModelsTaskTypesTaskType
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public int? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isActive")]
    public bool? IsActive { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isCustom")]
    public bool? IsCustom { get; init; }

    /// <summary>
    /// Indicate that the task type can be deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isDeletable")]
    public bool? IsDeletable { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskTypeGuid")]
    public string? TaskTypeGuid { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("historyTypes")]
    public IReadOnlyList<ActWebApiModelsTaskTypesTaskTypesHistoryType>? HistoryTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultPreferences")]
    public ActWebApiModelsPreferencesTaskDefaultPreferences? DefaultPreferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsTaskTypesTaskType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && IsActive.ValueEquals(other.IsActive)
            && IsCustom.ValueEquals(other.IsCustom)
            && IsDeletable.ValueEquals(other.IsDeletable)
            && TaskTypeGuid.ValueEquals(other.TaskTypeGuid)
            && HistoryTypes.ValueEquals(other.HistoryTypes)
            && DefaultPreferences.ValueEquals(other.DefaultPreferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(IsActive);
        hash.AddValue(IsCustom);
        hash.AddValue(IsDeletable);
        hash.AddValue(TaskTypeGuid);
        hash.AddValue(HistoryTypes);
        hash.AddValue(DefaultPreferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
