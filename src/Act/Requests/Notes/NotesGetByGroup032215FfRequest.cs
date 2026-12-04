using Act.Models.Enums;

namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesGetByGroup032215Ff operation.
/// </summary>
public sealed record NotesGetByGroup032215FfRequest
{
    /// <summary>
    /// The unique identifier (id) for a given group that is associated with a note.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Filtering based on associations: 0 = All associations, 1 = Company associations, 2 = Company contact associations.
    /// </summary>
    public ShowForNotesGetByGroup032215Ff? ShowFor { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the noteText ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
