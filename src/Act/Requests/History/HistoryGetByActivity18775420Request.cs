using Act.Models.Enums;

namespace Act.Requests.History;

/// <summary>
/// The inputs of the HistoryGetByActivity18775420 operation.
/// </summary>
public sealed record HistoryGetByActivity18775420Request
{
    /// <summary>
    /// The unique identifier (id) for a given activity.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
