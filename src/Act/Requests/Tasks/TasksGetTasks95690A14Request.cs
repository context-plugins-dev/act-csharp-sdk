using System.Collections.Generic;
using Act.Models.Enums;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksGetTasks95690A14 operation.
/// </summary>
public sealed record TasksGetTasks95690A14Request
{
    /// <summary>
    /// An array of unique identifier (id) for a given tasks.
    /// </summary>
    public required IReadOnlyList<string> TaskIds { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
