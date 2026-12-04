using Act.Models.Enums;

namespace Act.Requests.History;

/// <summary>
/// The inputs of the HistoryGetByGroupB093613F operation.
/// </summary>
public sealed record HistoryGetByGroupB093613FRequest
{
    /// <summary>
    /// The unique identifier (id) for a given contact that is associated with a history item.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Filtering based on associations: 0 = All associations, 1 = Company associations, 2 = Company contact associations.
    /// </summary>
    public ShowForHistoryGetByGroupB093613F? ShowFor { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
