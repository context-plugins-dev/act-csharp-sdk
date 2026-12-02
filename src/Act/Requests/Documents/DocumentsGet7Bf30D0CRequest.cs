using Act.Models.Enums;

namespace Act.Requests.Documents;

/// <summary>
/// The inputs of the DocumentsGet7Bf30D0C operation.
/// </summary>
public sealed record DocumentsGet7Bf30D0CRequest
{
    /// <summary>
    /// The unique identifier (id) for a given history document.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
