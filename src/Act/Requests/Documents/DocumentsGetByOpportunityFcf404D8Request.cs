using Act.Models.Enums;

namespace Act.Requests.Documents;

/// <summary>
/// The inputs of the DocumentsGetByOpportunityFcf404D8 operation.
/// </summary>
public sealed record DocumentsGetByOpportunityFcf404D8Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
