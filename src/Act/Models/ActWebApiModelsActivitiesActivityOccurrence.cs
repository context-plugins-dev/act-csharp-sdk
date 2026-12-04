using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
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
    public ActWebApiModelsAttachmentsAttachmentVariantEvjgva? Attachment { get; init; }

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
    public ActWebApiModelsActivitiesRecurSpecVariantVdwzqe? RecurSpec { get; init; }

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

    public virtual bool Equals(ActWebApiModelsActivitiesActivityOccurrence? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && IsCleared.ValueEquals(other.IsCleared)
            && IsAlarmCleared.ValueEquals(other.IsAlarmCleared)
            && IsAlarmed.ValueEquals(other.IsAlarmed)
            && LeadMinutes.ValueEquals(other.LeadMinutes)
            && AlarmDue.ValueEquals(other.AlarmDue)
            && SeriesId.ValueEquals(other.SeriesId)
            && OriginalTime.ValueEquals(other.OriginalTime)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Duration.ValueEquals(other.Duration)
            && ExternalId.ValueEquals(other.ExternalId)
            && CalendarUid.ValueEquals(other.CalendarUid)
            && AccessorId.ValueEquals(other.AccessorId)
            && Location.ValueEquals(other.Location)
            && IsTimeless.ValueEquals(other.IsTimeless)
            && IsAllDay.ValueEquals(other.IsAllDay)
            && IsPrivate.ValueEquals(other.IsPrivate)
            && IsRecurring.ValueEquals(other.IsRecurring)
            && ActivityPriorityId.ValueEquals(other.ActivityPriorityId)
            && ActivityPriorityName.ValueEquals(other.ActivityPriorityName)
            && ActivityTypeId.ValueEquals(other.ActivityTypeId)
            && ActivityTypeName.ValueEquals(other.ActivityTypeName)
            && Attachment.ValueEquals(other.Attachment)
            && BannerColor.ValueEquals(other.BannerColor)
            && Details.ValueEquals(other.Details)
            && Subject.ValueEquals(other.Subject)
            && RecurSpec.ValueEquals(other.RecurSpec)
            && Created.ValueEquals(other.Created)
            && Edited.ValueEquals(other.Edited)
            && ScheduledById.ValueEquals(other.ScheduledById)
            && ScheduledBy.ValueEquals(other.ScheduledBy)
            && ScheduledForId.ValueEquals(other.ScheduledForId)
            && ScheduledFor.ValueEquals(other.ScheduledFor)
            && ScheduledWithCompany.ValueEquals(other.ScheduledWithCompany)
            && ScheduledWithEmail.ValueEquals(other.ScheduledWithEmail)
            && ScheduledWithPhone.ValueEquals(other.ScheduledWithPhone)
            && ScheduledWithPhoneExt.ValueEquals(other.ScheduledWithPhoneExt)
            && Companies.ValueEquals(other.Companies)
            && Contacts.ValueEquals(other.Contacts)
            && Groups.ValueEquals(other.Groups)
            && Opportunities.ValueEquals(other.Opportunities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(IsCleared);
        hash.AddValue(IsAlarmCleared);
        hash.AddValue(IsAlarmed);
        hash.AddValue(LeadMinutes);
        hash.AddValue(AlarmDue);
        hash.AddValue(SeriesId);
        hash.AddValue(OriginalTime);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Duration);
        hash.AddValue(ExternalId);
        hash.AddValue(CalendarUid);
        hash.AddValue(AccessorId);
        hash.AddValue(Location);
        hash.AddValue(IsTimeless);
        hash.AddValue(IsAllDay);
        hash.AddValue(IsPrivate);
        hash.AddValue(IsRecurring);
        hash.AddValue(ActivityPriorityId);
        hash.AddValue(ActivityPriorityName);
        hash.AddValue(ActivityTypeId);
        hash.AddValue(ActivityTypeName);
        hash.AddValue(Attachment);
        hash.AddValue(BannerColor);
        hash.AddValue(Details);
        hash.AddValue(Subject);
        hash.AddValue(RecurSpec);
        hash.AddValue(Created);
        hash.AddValue(Edited);
        hash.AddValue(ScheduledById);
        hash.AddValue(ScheduledBy);
        hash.AddValue(ScheduledForId);
        hash.AddValue(ScheduledFor);
        hash.AddValue(ScheduledWithCompany);
        hash.AddValue(ScheduledWithEmail);
        hash.AddValue(ScheduledWithPhone);
        hash.AddValue(ScheduledWithPhoneExt);
        hash.AddValue(Companies);
        hash.AddValue(Contacts);
        hash.AddValue(Groups);
        hash.AddValue(Opportunities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
