using Act.Models.Enums;

namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesGet82Ba5566 operation.
/// </summary>
public sealed record NotesGet82Ba5566Request
{
    /// <summary>
    /// Specifics different formats that the API can convert the noteText ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
