using Act.Models.Enums;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksGetTasks82532732 operation.
/// </summary>
public sealed record TasksGetTasks82532732Request
{
    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
