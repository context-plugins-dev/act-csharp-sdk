using System;
using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Documents;

/// <summary>
/// The inputs of the DocumentsPut33A1Cd5B operation.
/// </summary>
public sealed record DocumentsPut33A1Cd5BRequest
{
    /// <summary>
    /// The unique identifier (id) for a given history item.
    /// </summary>
    public required string IdTemplate { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }

    public string? Id { get; init; }

    public string? RecordManagerId { get; init; }

    public string? RecordManager { get; init; }

    public string? CreateUserId { get; init; }

    public string? CreateUserName { get; init; }

    public string? EditUserId { get; init; }

    public string? EditUserName { get; init; }

    public string? ContactEmail { get; init; }

    public string? ContactPhone { get; init; }

    public string? ContactPhoneExt { get; init; }

    public string? ContactCompany { get; init; }

    public bool? IsPrivate { get; init; }

    public string? Details { get; init; }

    public string? Regarding { get; init; }

    public string? Duration { get; init; }

    public DateTimeOffset? StartTime { get; init; }

    public DateTimeOffset? EndTime { get; init; }

    public string? OutlookId { get; init; }

    public int? HistoryTypeId { get; init; }

    /// <summary>
    /// This class provides information about the history event.
    /// </summary>
    public ActWebApiModelsHistoriesHistoryType? HistoryType { get; init; }

    public DateTimeOffset? Created { get; init; }

    public DateTimeOffset? Edited { get; init; }

    /// <summary>
    /// List of companies that are associated to this history entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsCompaniesEmbeddedCompany>? Companies { get; init; }

    /// <summary>
    /// List of contacts that are associated to this history entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsContactsEmbeddedContact>? Contacts { get; init; }

    /// <summary>
    /// List a groups that are associated to this history entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsGroupsEmbeddedGroup>? Groups { get; init; }

    /// <summary>
    /// List a opportunities that are associated to this history entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsOpportunitiesEmbeddedOpportunity>? Opportunities { get; init; }

    /// <summary>
    /// Gets the attachment referenced by this history item.
    /// </summary>
    public ActWebApiModelsAttachmentsAttachmentVariantCzfkdr? Attachment { get; init; }
}
