using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// A contact or company which has been qualified.
/// </summary>
public record ActWebApiModelsOpportunitiesOpportunity
{
    /// <summary>
    /// A unique identifier that represents a potential piece of business.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of an opportunity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The date that the opportunity as closed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actualCloseDate")]
    public DateTimeOffset? ActualCloseDate { get; init; }

    /// <summary>
    /// List of companies that are associated to this opportunity entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companies")]
    public IReadOnlyList<ActWebApiModelsCompaniesEmbeddedCompany>? Companies { get; init; }

    /// <summary>
    /// Gets the name of the competitor for this opportunity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("competitor")]
    public string? Competitor { get; init; }

    /// <summary>
    /// The names of the contacts associated with this opportunity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactNames")]
    public string? ContactNames { get; init; }

    /// <summary>
    /// List of contacts that are associated to this opportunity entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contacts")]
    public IReadOnlyList<ActWebApiModelsContactsEmbeddedContact>? Contacts { get; init; }

    /// <summary>
    /// The name of the creator of this opportunity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creator")]
    public string? Creator { get; init; }

    /// <summary>
    /// The number of days this opportunity has been opened.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daysOpen")]
    public int? DaysOpen { get; init; }

    /// <summary>
    /// the number of days this opportunity has been in a given stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daysInStage")]
    public int? DaysInStage { get; init; }

    /// <summary>
    /// The date the opportunity is expected to be closed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedCloseDate")]
    public DateTimeOffset? EstimatedCloseDate { get; init; }

    /// <summary>
    /// The date the opportunity stage started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stageStartDate")]
    public DateTimeOffset? StageStartDate { get; init; }

    /// <summary>
    /// Represents the net sales less the cost of goods and services sold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("grossMargin")]
    public double? GrossMargin { get; init; }

    /// <summary>
    /// List of groups that are associated to this opportunity entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<ActWebApiModelsGroupsEmbeddedGroup>? Groups { get; init; }

    /// <summary>
    /// Indicates whether this opportunity is private
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrivate")]
    public bool? IsPrivate { get; init; }

    /// <summary>
    /// Access Levels
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acl")]
    public string? Acl { get; init; }

    /// <summary>
    /// The date the opportunity was opened.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("openDate")]
    public DateTimeOffset? OpenDate { get; init; }

    /// <summary>
    /// The likelihood this opportunity will will be won by the close date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("probability")]
    public int? Probability { get; init; }

    /// <summary>
    /// The total cost of the product or services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productTotal")]
    public double? ProductTotal { get; init; }

    /// <summary>
    /// Comma-delimited list of product names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product")]
    public string? Product { get; init; }

    /// <summary>
    /// Describes why the opportunity status changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// Describes the source of the opportunity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public string? Source { get; init; }

    /// <summary>
    /// The external source id for the opportunity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceId")]
    public string? SourceId { get; init; }

    /// <summary>
    /// The stage of the opportunity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public ActWebApiModelsOpportunitiesStageActWebApiModelsOpportunitiesOpportunity? Stage { get; init; }

    /// <summary>
    /// This gets/sets the opportunity status (0 = Open, 1 = Won, 2 = Lost, or 3 = inactive).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusActWebApiModelsOpportunitiesOpportunity? Status { get; init; }

    /// <summary>
    /// This displays the opportunity status name (Open, Won, Lost, or inactive).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusName")]
    public string? StatusName { get; init; }

    /// <summary>
    /// This readonly property displays the date that the opportunity was imported into the system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importDate")]
    public DateTimeOffset? ImportDate { get; init; }

    /// <summary>
    /// The average total per associated company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalPerCompany")]
    public double? TotalPerCompany { get; init; }

    /// <summary>
    /// The average total per associated contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalPerContact")]
    public double? TotalPerContact { get; init; }

    /// <summary>
    /// The average total per associated group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totalPerGroup")]
    public double? TotalPerGroup { get; init; }

    /// <summary>
    /// The weight of the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("weightedTotal")]
    public double? WeightedTotal { get; init; }

    /// <summary>
    /// Quickbooks external Id to match record with quickbooks contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quickbooksInvoiceId")]
    public string? QuickbooksInvoiceId { get; init; }

    /// <summary>
    /// If true: prevents related entities from serializing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedEntitiesResolver")]
    public bool? RelatedEntitiesResolver { get; init; }

    /// <summary>
    /// The record manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordManagerID")]
    public string? RecordManagerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? CustomFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edited")]
    public DateTimeOffset? Edited { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("editedBy")]
    public string? EditedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordManager")]
    public string? RecordManager { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsOpportunitiesOpportunity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && ActualCloseDate.ValueEquals(other.ActualCloseDate)
            && Companies.ValueEquals(other.Companies)
            && Competitor.ValueEquals(other.Competitor)
            && ContactNames.ValueEquals(other.ContactNames)
            && Contacts.ValueEquals(other.Contacts)
            && Creator.ValueEquals(other.Creator)
            && DaysOpen.ValueEquals(other.DaysOpen)
            && DaysInStage.ValueEquals(other.DaysInStage)
            && EstimatedCloseDate.ValueEquals(other.EstimatedCloseDate)
            && StageStartDate.ValueEquals(other.StageStartDate)
            && GrossMargin.ValueEquals(other.GrossMargin)
            && Groups.ValueEquals(other.Groups)
            && IsPrivate.ValueEquals(other.IsPrivate)
            && Acl.ValueEquals(other.Acl)
            && OpenDate.ValueEquals(other.OpenDate)
            && Probability.ValueEquals(other.Probability)
            && ProductTotal.ValueEquals(other.ProductTotal)
            && Product.ValueEquals(other.Product)
            && Reason.ValueEquals(other.Reason)
            && Source.ValueEquals(other.Source)
            && SourceId.ValueEquals(other.SourceId)
            && Stage.ValueEquals(other.Stage)
            && Status.ValueEquals(other.Status)
            && StatusName.ValueEquals(other.StatusName)
            && ImportDate.ValueEquals(other.ImportDate)
            && TotalPerCompany.ValueEquals(other.TotalPerCompany)
            && TotalPerContact.ValueEquals(other.TotalPerContact)
            && TotalPerGroup.ValueEquals(other.TotalPerGroup)
            && WeightedTotal.ValueEquals(other.WeightedTotal)
            && QuickbooksInvoiceId.ValueEquals(other.QuickbooksInvoiceId)
            && RelatedEntitiesResolver.ValueEquals(other.RelatedEntitiesResolver)
            && RecordManagerId.ValueEquals(other.RecordManagerId)
            && CustomFields.ValueEquals(other.CustomFields)
            && Created.ValueEquals(other.Created)
            && Edited.ValueEquals(other.Edited)
            && EditedBy.ValueEquals(other.EditedBy)
            && RecordManager.ValueEquals(other.RecordManager)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(ActualCloseDate);
        hash.AddValue(Companies);
        hash.AddValue(Competitor);
        hash.AddValue(ContactNames);
        hash.AddValue(Contacts);
        hash.AddValue(Creator);
        hash.AddValue(DaysOpen);
        hash.AddValue(DaysInStage);
        hash.AddValue(EstimatedCloseDate);
        hash.AddValue(StageStartDate);
        hash.AddValue(GrossMargin);
        hash.AddValue(Groups);
        hash.AddValue(IsPrivate);
        hash.AddValue(Acl);
        hash.AddValue(OpenDate);
        hash.AddValue(Probability);
        hash.AddValue(ProductTotal);
        hash.AddValue(Product);
        hash.AddValue(Reason);
        hash.AddValue(Source);
        hash.AddValue(SourceId);
        hash.AddValue(Stage);
        hash.AddValue(Status);
        hash.AddValue(StatusName);
        hash.AddValue(ImportDate);
        hash.AddValue(TotalPerCompany);
        hash.AddValue(TotalPerContact);
        hash.AddValue(TotalPerGroup);
        hash.AddValue(WeightedTotal);
        hash.AddValue(QuickbooksInvoiceId);
        hash.AddValue(RelatedEntitiesResolver);
        hash.AddValue(RecordManagerId);
        hash.AddValue(CustomFields);
        hash.AddValue(Created);
        hash.AddValue(Edited);
        hash.AddValue(EditedBy);
        hash.AddValue(RecordManager);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
