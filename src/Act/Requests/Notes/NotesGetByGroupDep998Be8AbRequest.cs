using Act.Models.Enums;

namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesGetByGroupDep998Be8Ab operation.
/// </summary>
public sealed record NotesGetByGroupDep998Be8AbRequest
{
    /// <summary>
    /// The unique identifier (id) for a given group that is associated with a note.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the noteText ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
