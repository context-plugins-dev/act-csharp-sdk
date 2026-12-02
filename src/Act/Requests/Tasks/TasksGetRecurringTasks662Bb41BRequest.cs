using Act.Models.Enums;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksGetRecurringTasks662Bb41B operation.
/// </summary>
public sealed record TasksGetRecurringTasks662Bb41BRequest
{
    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }

    /// <summary>
    /// Controls how each recurring series is represented: All (every occurrence), FirstOccurrence (the first occurrence of each series - the default), or FirstUnclearedOccurrence (the first uncleared occurrence). Defaults to FirstOccurrence.
    /// </summary>
    public Restriction? Restriction { get; init; }

    /// <summary>
    /// Controls how a startTime filter is interpreted: InRange (the default - the filter selects occurrences in the range, so a series spanning several ranges is returned once per range) or InSeries (the filter is applied to the first occurrence of the whole series, so each series is returned only from the range containing its first occurrence). InSeries requires a startTime filter and cannot be combined with restriction=FirstUnclearedOccurrence.
    /// </summary>
    public FilterBy? FilterBy { get; init; }
}
