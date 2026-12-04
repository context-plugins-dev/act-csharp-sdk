using System;
using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesPatch5F3A0F8F operation.
/// </summary>
public sealed record NotesPatch5F3A0F8FRequest
{
    /// <summary>
    /// The unique identifier (id) for a given note.
    /// </summary>
    public required string IdTemplate { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the noteText ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }

    public string? Id { get; init; }

    public string? RecordManager { get; init; }

    public string? RecordManagerId { get; init; }

    public string? CreateUserId { get; init; }

    public bool? IsPrivate { get; init; }

    public string? NoteText { get; init; }

    /// <summary>
    /// The type of note.
    ///             POST: optional — defaults to 100 (General) if omitted.
    ///             PATCH: optional — existing value preserved if omitted.
    ///             PUT: required — omitting returns 400.
    /// </summary>
    public int? NoteTypeId { get; init; }

    public DateTimeOffset? DisplayDate { get; init; }

    public DateTimeOffset? Created { get; init; }

    public DateTimeOffset? Edited { get; init; }

    /// <summary>
    /// List of companies that are associated to this note entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsCompaniesEmbeddedCompany>? Companies { get; init; }

    /// <summary>
    /// List of companies that are associated to this note entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsContactsEmbeddedContact>? Contacts { get; init; }

    /// <summary>
    /// List a groups that are associated to this note entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsGroupsEmbeddedGroup>? Groups { get; init; }

    /// <summary>
    /// List a opportunities that are associated to this note entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsOpportunitiesEmbeddedOpportunity>? Opportunities { get; init; }

    /// <summary>
    /// Gets the attachment referenced by this note.
    /// </summary>
    public ActWebApiModelsAttachmentsAttachmentVariantEvjgva? Attachment { get; init; }
}
