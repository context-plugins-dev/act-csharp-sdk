using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Represents an activity with an active alarm.
/// </summary>
public record ActWebApiModelsActivitiesAlarmedActivity
{
    /// <summary>
    /// A composite identifier combining the activity ID and occurrence date (activityId + MMddyyyy).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The unique identifier of the underlying activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activityID")]
    public string? ActivityId { get; init; }

    /// <summary>
    /// The unique identifier of the accessor-specific activity instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessorId")]
    public string? AccessorId { get; init; }

    /// <summary>
    /// A description of the action to be completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    public string? Subject { get; init; }

    /// <summary>
    /// The activity type identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activityTypeId")]
    public int? ActivityTypeId { get; init; }

    /// <summary>
    /// The activity type name (e.g. Call, Meeting, To-do).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activityTypeName")]
    public string? ActivityTypeName { get; init; }

    /// <summary>
    /// The banner color associated with the activity type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bannerColor")]
    public string? BannerColor { get; init; }

    /// <summary>
    /// The activity occurrence time in the server's local timezone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The local time at which the alarm is due to fire.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarmTime")]
    public DateTimeOffset? AlarmTime { get; init; }

    /// <summary>
    /// The last time the activity was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edited")]
    public DateTimeOffset? Edited { get; init; }

    /// <summary>
    /// True if activity is recurring, otherwise false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isRecurring")]
    public bool? IsRecurring { get; init; }

    /// <summary>
    /// The activity priority identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activityPriorityId")]
    public int? ActivityPriorityId { get; init; }

    /// <summary>
    /// Indicates whether this activity has no specific time (all-day).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isTimeless")]
    public bool? IsTimeless { get; init; }

    /// <summary>
    /// Indicates whether there is an active snooze that has not yet been acknowledged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isUnreadSnooze")]
    public bool? IsUnreadSnooze { get; init; }

    /// <summary>
    /// Indicates whether the current user can edit this activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canEdit")]
    public bool? CanEdit { get; init; }

    /// <summary>
    /// Indicates whether the current user can navigate to the activity's associated contacts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canGoTo")]
    public bool? CanGoTo { get; init; }

    /// <summary>
    /// Display names of companies associated with this activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companies")]
    public IReadOnlyList<string>? Companies { get; init; }

    /// <summary>
    /// Display names of relevant contacts associated with this activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contacts")]
    public IReadOnlyList<string>? Contacts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
