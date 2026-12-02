using Act.Models.Enums;

namespace Act.Requests.ActivitySeries;

/// <summary>
/// The inputs of the ActivitySeriesGetDeprecatedFe2F02D8 operation.
/// </summary>
public sealed record ActivitySeriesGetDeprecatedFe2F02D8Request
{
    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }

    public FilterBy? FilterBy { get; init; }
}
