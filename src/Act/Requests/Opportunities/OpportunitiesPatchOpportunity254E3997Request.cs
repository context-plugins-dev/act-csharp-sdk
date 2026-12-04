using System;
using System.Collections.Generic;
using System.Text.Json;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPatchOpportunity254E3997 operation.
/// </summary>
public sealed record OpportunitiesPatchOpportunity254E3997Request
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityId { get; init; }

    /// <summary>
    /// A unique identifier that represents a potential piece of business.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// The name of an opportunity.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The date that the opportunity as closed.
    /// </summary>
    public DateTimeOffset? ActualCloseDate { get; init; }

    /// <summary>
    /// List of companies that are associated to this opportunity entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsCompaniesEmbeddedCompany>? Companies { get; init; }

    /// <summary>
    /// Gets the name of the competitor for this opportunity.
    /// </summary>
    public string? Competitor { get; init; }

    /// <summary>
    /// The names of the contacts associated with this opportunity.
    /// </summary>
    public string? ContactNames { get; init; }

    /// <summary>
    /// List of contacts that are associated to this opportunity entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsContactsEmbeddedContact>? Contacts { get; init; }

    /// <summary>
    /// The name of the creator of this opportunity.
    /// </summary>
    public string? Creator { get; init; }

    /// <summary>
    /// The number of days this opportunity has been opened.
    /// </summary>
    public int? DaysOpen { get; init; }

    /// <summary>
    /// the number of days this opportunity has been in a given stage.
    /// </summary>
    public int? DaysInStage { get; init; }

    /// <summary>
    /// The date the opportunity is expected to be closed.
    /// </summary>
    public DateTimeOffset? EstimatedCloseDate { get; init; }

    /// <summary>
    /// The date the opportunity stage started.
    /// </summary>
    public DateTimeOffset? StageStartDate { get; init; }

    /// <summary>
    /// Represents the net sales less the cost of goods and services sold.
    /// </summary>
    public double? GrossMargin { get; init; }

    /// <summary>
    /// List of groups that are associated to this opportunity entity.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsGroupsEmbeddedGroup>? Groups { get; init; }

    /// <summary>
    /// Indicates whether this opportunity is private
    /// </summary>
    public bool? IsPrivate { get; init; }

    /// <summary>
    /// Access Levels
    /// </summary>
    public string? Acl { get; init; }

    /// <summary>
    /// The date the opportunity was opened.
    /// </summary>
    public DateTimeOffset? OpenDate { get; init; }

    /// <summary>
    /// The likelihood this opportunity will will be won by the close date.
    /// </summary>
    public int? Probability { get; init; }

    /// <summary>
    /// The total cost of the product or services.
    /// </summary>
    public double? ProductTotal { get; init; }

    /// <summary>
    /// Comma-delimited list of product names.
    /// </summary>
    public string? Product { get; init; }

    /// <summary>
    /// Describes why the opportunity status changed.
    /// </summary>
    public string? Reason { get; init; }

    /// <summary>
    /// Describes the source of the opportunity.
    /// </summary>
    public string? Source { get; init; }

    /// <summary>
    /// The external source id for the opportunity
    /// </summary>
    public string? SourceId { get; init; }

    /// <summary>
    /// The stage of the opportunity.
    /// </summary>
    public ActWebApiModelsOpportunitiesStageVariantVthvwc? Stage { get; init; }

    /// <summary>
    /// This gets/sets the opportunity status (0 = Open, 1 = Won, 2 = Lost, or 3 = inactive).
    /// </summary>
    public StatusOpen? Status { get; init; }

    /// <summary>
    /// This displays the opportunity status name (Open, Won, Lost, or inactive).
    /// </summary>
    public string? StatusName { get; init; }

    /// <summary>
    /// This readonly property displays the date that the opportunity was imported into the system.
    /// </summary>
    public DateTimeOffset? ImportDate { get; init; }

    /// <summary>
    /// The average total per associated company.
    /// </summary>
    public double? TotalPerCompany { get; init; }

    /// <summary>
    /// The average total per associated contact.
    /// </summary>
    public double? TotalPerContact { get; init; }

    /// <summary>
    /// The average total per associated group.
    /// </summary>
    public double? TotalPerGroup { get; init; }

    /// <summary>
    /// The weight of the product.
    /// </summary>
    public double? WeightedTotal { get; init; }

    /// <summary>
    /// Quickbooks external Id to match record with quickbooks contact
    /// </summary>
    public string? QuickbooksInvoiceId { get; init; }

    /// <summary>
    /// If true: prevents related entities from serializing.
    /// </summary>
    public bool? RelatedEntitiesResolver { get; init; }

    /// <summary>
    /// The record manager.
    /// </summary>
    public string? RecordManagerId { get; init; }

    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? CustomFields { get; init; }

    public DateTimeOffset? Created { get; init; }

    public DateTimeOffset? Edited { get; init; }

    public string? EditedBy { get; init; }

    public string? RecordManager { get; init; }
}
