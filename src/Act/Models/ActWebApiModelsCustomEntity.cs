using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Represents the base properties of a custom table.
/// </summary>
public record ActWebApiModelsCustomEntity
{
    /// <summary>
    /// The unique identifier (id) for this custom entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// List of companies that are associated to this custom entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companies")]
    public IReadOnlyList<ActWebApiModelsCompaniesEmbeddedCompany>? Companies { get; init; }

    /// <summary>
    /// List of contacts that are associated to this custom entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contacts")]
    public IReadOnlyList<ActWebApiModelsContactsEmbeddedContact>? Contacts { get; init; }

    /// <summary>
    /// List of groups that are associated to this custom entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<ActWebApiModelsGroupsEmbeddedGroup>? Groups { get; init; }

    /// <summary>
    /// List of opportunity that are associated to this custom entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opportunity")]
    public IReadOnlyList<ActWebApiModelsOpportunitiesEmbeddedOpportunity>? Opportunity { get; init; }

    /// <summary>
    /// The date that this record was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    /// <summary>
    /// The date that this record was edited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edited")]
    public DateTimeOffset? Edited { get; init; }

    /// <summary>
    /// The user's name that last editied this record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("editedBy")]
    public string? EditedBy { get; init; }

    /// <summary>
    /// The user's name that owners this record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordOwner")]
    public string? RecordOwner { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsCustomEntity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Companies.ValueEquals(other.Companies)
            && Contacts.ValueEquals(other.Contacts)
            && Groups.ValueEquals(other.Groups)
            && Opportunity.ValueEquals(other.Opportunity)
            && Created.ValueEquals(other.Created)
            && Edited.ValueEquals(other.Edited)
            && EditedBy.ValueEquals(other.EditedBy)
            && RecordOwner.ValueEquals(other.RecordOwner)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Companies);
        hash.AddValue(Contacts);
        hash.AddValue(Groups);
        hash.AddValue(Opportunity);
        hash.AddValue(Created);
        hash.AddValue(Edited);
        hash.AddValue(EditedBy);
        hash.AddValue(RecordOwner);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
