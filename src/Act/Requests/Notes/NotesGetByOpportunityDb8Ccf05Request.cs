using Act.Models.Enums;

namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesGetByOpportunityDb8Ccf05 operation.
/// </summary>
public sealed record NotesGetByOpportunityDb8Ccf05Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity that is associated with a note.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the noteText ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
