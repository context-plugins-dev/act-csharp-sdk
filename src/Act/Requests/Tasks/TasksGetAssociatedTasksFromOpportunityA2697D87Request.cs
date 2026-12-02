using Act.Models.Enums;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksGetAssociatedTasksFromOpportunityA2697D87 operation.
/// </summary>
public sealed record TasksGetAssociatedTasksFromOpportunityA2697D87Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity that is associated with a task.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
