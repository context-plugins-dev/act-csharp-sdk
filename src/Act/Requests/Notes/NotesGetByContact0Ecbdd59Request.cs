using Act.Models.Enums;

namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesGetByContact0Ecbdd59 operation.
/// </summary>
public sealed record NotesGetByContact0Ecbdd59Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact that is associated with a note.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the noteText ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
