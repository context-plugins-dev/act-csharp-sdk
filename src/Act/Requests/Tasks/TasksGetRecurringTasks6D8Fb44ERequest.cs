using Act.Models.Enums;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksGetRecurringTasks6D8Fb44E operation.
/// </summary>
public sealed record TasksGetRecurringTasks6D8Fb44ERequest
{
    /// <summary>
    /// The unique identifier (id) for a given recurring tasks.
    /// </summary>
    public required string RecurringId { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
