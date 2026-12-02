using Act.Models.Enums;

namespace Act.Requests.History;

/// <summary>
/// The inputs of the HistoryGetByOpportunityBc00064D operation.
/// </summary>
public sealed record HistoryGetByOpportunityBc00064DRequest
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity that is associated with a history item.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
