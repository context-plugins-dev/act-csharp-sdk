using Act.Models.Enums;

namespace Act.Requests.Documents;

/// <summary>
/// The inputs of the DocumentsGetByContact82B4A666 operation.
/// </summary>
public sealed record DocumentsGetByContact82B4A666Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
