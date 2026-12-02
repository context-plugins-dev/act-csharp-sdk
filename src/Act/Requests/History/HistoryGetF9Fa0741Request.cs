using Act.Models.Enums;

namespace Act.Requests.History;

/// <summary>
/// The inputs of the HistoryGetF9Fa0741 operation.
/// </summary>
public sealed record HistoryGetF9Fa0741Request
{
    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
