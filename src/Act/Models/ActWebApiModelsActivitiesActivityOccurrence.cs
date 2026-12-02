using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

public record ActWebApiModelsActivitiesActivityOccurrence
{
    /// <summary>
    /// A unique identifier that represents the activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Indicates that the activity has been cleared.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isCleared")]
    public bool? IsCleared { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isAlarmCleared")]
    public bool? IsAlarmCleared { get; init; }

    /// <summary>
    /// Turns on/off an alarm for this activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isAlarmed")]
    public bool? IsAlarmed { get; init; }

    /// <summary>
    /// Indicates the number of minutes the alarm will sounds before an activity is scheduled to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leadMinutes")]
    public int? LeadMinutes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alarmDue")]
    public string? AlarmDue { get; init; }

    /// <summary>
    /// A unique identifier that represents the activity.  The id that is returned is based on if it is a recurring or not.
    ///             Recurrent activity: RecurSourceActivityId or Single Occurence activity: ActivityID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seriesID")]
    public string? SeriesId { get; init; }

    /// <summary>
    /// Gets the date and time for which this activity was originally scheduled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("originalTime")]
    public DateTimeOffset? OriginalTime { get; init; }

    /// <summary>
    /// The time the activity is to begin
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time the activity is to end
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The difference between the start time and end time of the {act.web.api.models.Activities.ActivityOccurrence}.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration")]
    public string? Duration { get; init; }

    /// <summary>
    /// Provides a unique identifier to an external system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// Provides a unique calendar uid, common for all invited users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("calendarUid")]
    public string? CalendarUid { get; init; }

    /// <summary>
    /// The unique id of the activity accessor who's view of the this.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessorId")]
    public string? AccessorId { get; init; }

    /// <summary>
    /// Describes the physical location that the activity is to take place.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    /// <summary>
    /// Indicates whether a specifies action is to be completed at a specific time-of-day.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isTimeless")]
    public bool? IsTimeless { get; init; }

    /// <summary>
    /// Indicates whether a specified activity takes up entire day.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isAllDay")]
    public bool? IsAllDay { get; init; }

    /// <summary>
    /// Indicates elevated security that only the creator/owner has access to this activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrivate")]
    public bool? IsPrivate { get; init; }

    /// <summary>
    /// True: if activity is recurring, otherwise false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isRecurring")]
    public bool? IsRecurring { get; init; }

    /// <summary>
    /// Displays the type of the activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activityPriorityId")]
    public int? ActivityPriorityId { get; init; }

    /// <summary>
    /// Displays the priority of the activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activityPriorityName")]
    public string? ActivityPriorityName { get; init; }

    /// <summary>
    /// Displays the type of the activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activityTypeId")]
    public int? ActivityTypeId { get; init; }

    /// <summary>
    /// Displays the type of the activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("activityTypeName")]
    public string? ActivityTypeName { get; init; }

    /// <summary>
    /// Gets the attachment referenced by this note.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachment")]
    public ActWebApiModelsAttachmentsAttachment1ActWebApiTasksApi? Attachment { get; init; }

    /// <summary>
    /// The banner color.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bannerColor")]
    public string? BannerColor { get; init; }

    /// <summary>
    /// Additional detailed information about the activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("details")]
    public string? Details { get; init; }

    /// <summary>
    /// A description of the action to be completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    public string? Subject { get; init; }

    /// <summary>
    /// The recurrence pattern for the activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurSpec")]
    public ActWebApiModelsActivitiesRecurSpec2? RecurSpec { get; init; }

    /// <summary>
    /// The date and time the activity was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    /// <summary>
    /// The date and time the activity was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edited")]
    public DateTimeOffset? Edited { get; init; }

    /// <summary>
    /// The id of the activity's organizer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledById")]
    public string? ScheduledById { get; init; }

    /// <summary>
    /// The contact who created this activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledBy")]
    public string? ScheduledBy { get; init; }

    /// <summary>
    /// The id of the activity's organizer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledForId")]
    public string? ScheduledForId { get; init; }

    /// <summary>
    /// The name of the activity's organizer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledFor")]
    public string? ScheduledFor { get; init; }

    /// <summary>
    /// Company name of the contact with whom this activity was scheduled. If more than one contact, first encountered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledWithCompany")]
    public string? ScheduledWithCompany { get; init; }

    /// <summary>
    /// Business Email address of the contact with whom this activity was scheduled. If more than one contact, first encountered is used
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledWithEmail")]
    public string? ScheduledWithEmail { get; init; }

    /// <summary>
    /// Phone number of the contact with whom this activity was scheduled. If more than one contact, first encountered is used
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledWithPhone")]
    public string? ScheduledWithPhone { get; init; }

    /// <summary>
    /// Phone number extension of the contact with whom this activity was scheduled. If more than one contact, first encountered is used
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledWithPhoneExt")]
    public string? ScheduledWithPhoneExt { get; init; }

    /// <summary>
    /// List of companies that are associated to this activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companies")]
    public IReadOnlyList<ActWebApiModelsCompaniesEmbeddedCompany>? Companies { get; init; }

    /// <summary>
    /// The attendees scheduled for the activity.  Note: at least one contact is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contacts")]
    public IReadOnlyList<ActWebApiModelsActivitiesEmbededActivityContact>? Contacts { get; init; }

    /// <summary>
    /// List a groups that are associated to this activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<ActWebApiModelsGroupsEmbeddedGroup>? Groups { get; init; }

    /// <summary>
    /// List a opportunities that are associated to this activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opportunities")]
    public IReadOnlyList<ActWebApiModelsOpportunitiesEmbeddedOpportunity>? Opportunities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
