using Act.Models.Enums;

namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesGetByCompaniesAfa93Dff operation.
/// </summary>
public sealed record NotesGetByCompaniesAfa93DffRequest
{
    /// <summary>
    /// The unique identifier (id) for a given company that is associated with a note.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Filtering based on associations: 0 = All associations, 1 = Company associations, 2 = Company contact associations.
    /// </summary>
    public ShowFor? ShowFor { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the noteText ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
