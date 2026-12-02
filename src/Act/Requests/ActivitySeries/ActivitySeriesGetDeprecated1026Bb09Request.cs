using Act.Models.Enums;

namespace Act.Requests.ActivitySeries;

/// <summary>
/// The inputs of the ActivitySeriesGetDeprecated1026Bb09 operation.
/// </summary>
public sealed record ActivitySeriesGetDeprecated1026Bb09Request
{
    /// <summary>
    /// The unique identifier (id) for a given series activity.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
