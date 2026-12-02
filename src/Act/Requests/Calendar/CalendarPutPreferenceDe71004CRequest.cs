using System;
using Act.Models.Enums;

namespace Act.Requests.Calendar;

/// <summary>
/// The inputs of the CalendarPutPreferenceDe71004C operation.
/// </summary>
public sealed record CalendarPutPreferenceDe71004CRequest
{
    public FirsDayOfWorkWeek? FirsDayOfWorkWeek { get; init; }

    public int? NumberOfWorkWeekDays { get; init; }

    public DateTimeOffset? StartTime { get; init; }

    public DateTimeOffset? EndTme { get; init; }

    public int? DailyCalendarIncrement { get; init; }

    public int? WorkWeekCalendarIncrement { get; init; }

    public FirsDayOfWeek? FirsDayOfWeek { get; init; }

    public int? FirstWeekOfYearMonth { get; init; }

    public int? FirstWeekOfYearDay { get; init; }

    public string? CalendarShowOn { get; init; }

    public string? EnablePopupsFor { get; init; }

    public int? ActivityDurationBanner { get; init; }

    public bool? DisplayEvents { get; init; }
}
