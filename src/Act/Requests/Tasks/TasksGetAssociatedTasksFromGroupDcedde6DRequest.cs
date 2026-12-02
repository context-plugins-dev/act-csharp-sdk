using Act.Models.Enums;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksGetAssociatedTasksFromGroupDcedde6D operation.
/// </summary>
public sealed record TasksGetAssociatedTasksFromGroupDcedde6DRequest
{
    /// <summary>
    /// The unique identifier (id) for a given group that is associated with a tasks.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
