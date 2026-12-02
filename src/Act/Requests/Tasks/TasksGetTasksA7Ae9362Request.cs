using Act.Models.Enums;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksGetTasksA7Ae9362 operation.
/// </summary>
public sealed record TasksGetTasksA7Ae9362Request
{
    /// <summary>
    /// The unique identifier (id) for a given tasks.
    /// </summary>
    public required string TaskId { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
