using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// A company is any entity that engages in business.
/// </summary>
public record ActWebApiModelsCompaniesSubCompany
{
    /// <summary>
    /// The unique identifier (id) for this company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The company's given name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The unique identifier (id) of the parent company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rootParentID")]
    public string? RootParentId { get; init; }

    /// <summary>
    /// The unique identifier (id) of the parent company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentID")]
    public string? ParentId { get; init; }

    /// <summary>
    /// This readonly property indicates that this company has divisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasDivisions")]
    public bool? HasDivisions { get; init; }

    /// <summary>
    /// The positional level of where this company lays within a company hierarchy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hierarchyLevel")]
    public int? HierarchyLevel { get; init; }

    /// <summary>
    /// List of divisions (sub-companies) that are associated to this opportunity entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("divisions")]
    public IReadOnlyList<ActWebApiModelsCompaniesSubCompany>? Divisions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsCompaniesSubCompany? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && RootParentId.ValueEquals(other.RootParentId)
            && ParentId.ValueEquals(other.ParentId)
            && HasDivisions.ValueEquals(other.HasDivisions)
            && HierarchyLevel.ValueEquals(other.HierarchyLevel)
            && Divisions.ValueEquals(other.Divisions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(RootParentId);
        hash.AddValue(ParentId);
        hash.AddValue(HasDivisions);
        hash.AddValue(HierarchyLevel);
        hash.AddValue(Divisions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
