using System;
using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.ActivitySeries;

/// <summary>
/// The inputs of the ActivitySeriesPatchDeprecated70F1Ee46 operation.
/// </summary>
public sealed record ActivitySeriesPatchDeprecated70F1Ee46Request
{
    /// <summary>
    /// The unique identifier (id) for a given series activity.
    /// </summary>
    public required string IdTemplate { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }

    /// <summary>
    /// A unique identifier that represents the activity.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// Indicates that the activity has been cleared.
    /// </summary>
    public bool? IsCleared { get; init; }

    public bool? IsAlarmCleared { get; init; }

    public bool? IsAlarmed { get; init; }

    public int? LeadMinutes { get; init; }

    public string? AlarmDue { get; init; }

    /// <summary>
    /// Gets the date and time for which this activity was originally scheduled.
    /// </summary>
    public DateTimeOffset? OriginalTime { get; init; }

    /// <summary>
    /// The time the activity is to begin
    /// </summary>
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time the activity is to end
    /// </summary>
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// Provides a unique identifier to an external system.
    /// </summary>
    public string? ExternalId { get; init; }

    /// <summary>
    /// Provides a unique calendar uid, common for all invited users.
    /// </summary>
    public string? CalendarUid { get; init; }

    /// <summary>
    /// Representing the difference between the start time and end time of the activity.
    /// </summary>
    public string? Duration { get; init; }

    /// <summary>
    /// Human-readable representation of the activity's duration (e.g. "1 hour"),
    ///             formatted identically to the Duration string on ActivityOccurrence.
    /// </summary>
    public string? DurationDisplay { get; init; }

    /// <summary>
    /// Describes the physical location that the activity is to take place.
    /// </summary>
    public string? Location { get; init; }

    /// <summary>
    /// Indicates whether a specifies action is to be completed at a specific time-of-day.
    /// </summary>
    public bool? IsTimeless { get; init; }

    /// <summary>
    /// Indicates whether a specified activity takes up entire day.
    /// </summary>
    public bool? IsAllDay { get; init; }

    /// <summary>
    /// Indicates elevated security that only the creator/owner has access to this activity.
    /// </summary>
    public bool? IsPrivate { get; init; }

    /// <summary>
    /// True: if activity is recurring, otherwise false.
    /// </summary>
    public bool? IsRecurring { get; init; }

    /// <summary>
    /// Displays the type of the activity.
    /// </summary>
    public int? ActivityPriorityId { get; init; }

    /// <summary>
    /// Displays the priority of the activity.
    /// </summary>
    public string? ActivityPriorityName { get; init; }

    /// <summary>
    /// Displays the type of the activity.
    /// </summary>
    public int? ActivityTypeId { get; init; }

    /// <summary>
    /// Displays the type of the activity.
    /// </summary>
    public string? ActivityTypeName { get; init; }

    /// <summary>
    /// Gets the attachment referenced by this note.
    /// </summary>
    public ActWebApiModelsAttachmentsAttachmentVariantEvjgva? Attachment { get; init; }

    /// <summary>
    /// The banner color.
    /// </summary>
    public string? BannerColor { get; init; }

    /// <summary>
    /// Additional detailed information about the activity.
    /// </summary>
    public string? Details { get; init; }

    /// <summary>
    /// A description of the action to be completed.
    /// </summary>
    public string? Subject { get; init; }

    /// <summary>
    /// The recurrence pattern for the activity.
    /// </summary>
    public ActWebApiModelsActivitiesRecurSpecVariantVdwzqe? RecurSpec { get; init; }

    /// <summary>
    /// The date and time the activity was created.
    /// </summary>
    public DateTimeOffset? Created { get; init; }

    /// <summary>
    /// The date and time the activity was last updated.
    /// </summary>
    public DateTimeOffset? Edited { get; init; }

    /// <summary>
    /// The id of the activity's organizer.
    /// </summary>
    public string? ScheduledById { get; init; }

    /// <summary>
    /// The contact who created this activity.
    /// </summary>
    public string? ScheduledBy { get; init; }

    /// <summary>
    /// The id of the activity's organizer.
    /// </summary>
    public string? ScheduledForId { get; init; }

    /// <summary>
    /// The name of the activity's organizer.
    /// </summary>
    public string? ScheduledFor { get; init; }

    /// <summary>
    /// Company name of the contact with whom this activity was scheduled. If more than one contact, first encountered
    /// </summary>
    public string? ScheduledWithCompany { get; init; }

    /// <summary>
    /// Business Email address of the contact with whom this activity was scheduled. If more than one contact, first encountered is used
    /// </summary>
    public string? ScheduledWithEmail { get; init; }

    /// <summary>
    /// Phone number of the contact with whom this activity was scheduled. If more than one contact, first encountered is used
    /// </summary>
    public string? ScheduledWithPhone { get; init; }

    /// <summary>
    /// Phone number extension of the contact with whom this activity was scheduled. If more than one contact, first encountered is used
    /// </summary>
    public string? ScheduledWithPhoneExt { get; init; }

    /// <summary>
    /// List of companies that are associated to this activity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsCompaniesEmbeddedCompany>? Companies { get; init; }

    /// <summary>
    /// The attendees scheduled for the activity.  Note: at least one contact is required.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsActivitiesEmbededActivityContact>? Contacts { get; init; }

    /// <summary>
    /// List a groups that are associated to this activity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsGroupsEmbeddedGroup>? Groups { get; init; }

    /// <summary>
    /// List a opportunities that are associated to this activity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsOpportunitiesEmbeddedOpportunity>? Opportunities { get; init; }
}
