using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

public record ActWebApiModelsPreferencesTaskDefaultPreferences
{
    /// <summary>
    /// Tasks type priority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// The number of minutes before the tasks starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reminder")]
    public int? Reminder { get; init; }

    /// <summary>
    /// The number of minutes which the task with exists or lasts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// All day event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isAllDayEvent")]
    public bool? IsAllDayEvent { get; init; }

    /// <summary>
    /// Allow auto roll over to today.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoRollover")]
    public bool? AutoRollover { get; init; }

    /// <summary>
    /// Calendar hex color for a given task type [Green = #00b19e, Orange = #fe5000, Purple = #566bee, Plum = #9d04b8, Blue = #03b3ff, Yellow = #e5cd48, Raspberry = #be2951, Emerald = #26906f, DarkBlue = #008cc5, Grape = #263690] | &lt;b&gt;GET: api/preferences/task-types/color-palette&lt;/b&gt;.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    public string? Color { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskDropDownFields")]
    public IReadOnlyList<ActWebApiModelsPreferencesTaskTypeDropDownFieldPreferences>? TaskDropDownFields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsPreferencesTaskDefaultPreferences? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Priority.ValueEquals(other.Priority)
            && Reminder.ValueEquals(other.Reminder)
            && Duration.ValueEquals(other.Duration)
            && IsAllDayEvent.ValueEquals(other.IsAllDayEvent)
            && AutoRollover.ValueEquals(other.AutoRollover)
            && Color.ValueEquals(other.Color)
            && TaskDropDownFields.ValueEquals(other.TaskDropDownFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Priority);
        hash.AddValue(Reminder);
        hash.AddValue(Duration);
        hash.AddValue(IsAllDayEvent);
        hash.AddValue(AutoRollover);
        hash.AddValue(Color);
        hash.AddValue(TaskDropDownFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
