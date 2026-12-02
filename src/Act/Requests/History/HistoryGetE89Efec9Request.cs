using Act.Models.Enums;

namespace Act.Requests.History;

/// <summary>
/// The inputs of the HistoryGetE89Efec9 operation.
/// </summary>
public sealed record HistoryGetE89Efec9Request
{
    /// <summary>
    /// The unique identifier (id) for a given history entry.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
