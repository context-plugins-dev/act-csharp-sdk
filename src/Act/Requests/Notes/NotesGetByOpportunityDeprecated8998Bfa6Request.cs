using Act.Models.Enums;

namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesGetByOpportunityDeprecated8998Bfa6 operation.
/// </summary>
public sealed record NotesGetByOpportunityDeprecated8998Bfa6Request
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
