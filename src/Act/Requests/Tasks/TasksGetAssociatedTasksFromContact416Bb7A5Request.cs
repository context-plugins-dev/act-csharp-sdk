using Act.Models.Enums;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksGetAssociatedTasksFromContact416Bb7A5 operation.
/// </summary>
public sealed record TasksGetAssociatedTasksFromContact416Bb7A5Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact that is associated with a tasks.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
