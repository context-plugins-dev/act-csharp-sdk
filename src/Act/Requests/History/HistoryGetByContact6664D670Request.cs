using Act.Models.Enums;

namespace Act.Requests.History;

/// <summary>
/// The inputs of the HistoryGetByContact6664D670 operation.
/// </summary>
public sealed record HistoryGetByContact6664D670Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact that is associated with a history item.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
