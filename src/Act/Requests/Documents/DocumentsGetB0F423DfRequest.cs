using Act.Models.Enums;

namespace Act.Requests.Documents;

/// <summary>
/// The inputs of the DocumentsGetB0F423Df operation.
/// </summary>
public sealed record DocumentsGetB0F423DfRequest
{
    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
