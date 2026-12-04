using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Definition for creating a new custom table (custom entity).
/// </summary>
public record ActWebApiModelsMetaDataSchemaNewCustomTable
{
    /// <summary>
    /// The technical name of the custom table. Becomes the physical table CUST_&amp;lt;NAME&amp;gt; and primary key &amp;lt;NAME&amp;gt;ID
    ///             (normalized to upper case). Letters, digits, and underscores only; must begin with a letter or underscore.
    ///             Maximum 27 characters (the framework prepends a 5-character "CUST_" prefix).
    /// </summary>
    [JsonPropertyName("name")]
    [StringLength(27, MinimumLength = 0)]
    [RegularExpression("^[A-Za-z_][A-Za-z0-9_]*$")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The user-facing display name of the custom table (the APC tab label). Stored verbatim. Maximum 32 characters.
    /// </summary>
    [JsonPropertyName("displayName")]
    [StringLength(32, MinimumLength = 0)]
    [RegularExpression("^.*\\S.*$")]
    public required string DisplayName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional description of the custom table. Maximum 128 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [StringLength(128, MinimumLength = 0)]
    public string? Description { get; init; }

    /// <summary>
    /// Indicates whether the custom table is visible in the Define Fields UI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isDefineField")]
    public bool? IsDefineField { get; init; }

    /// <summary>
    /// Optional parent entities to link this custom table to: Contacts, Groups, Companies, Opportunities.
    ///             When empty, a standalone top-level custom table is created; otherwise a sub-entity is created with a
    ///             many-to-many junction table to each named parent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentEntities")]
    public IReadOnlyList<string>? ParentEntities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsMetaDataSchemaNewCustomTable? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && DisplayName.ValueEquals(other.DisplayName)
            && Description.ValueEquals(other.Description)
            && IsDefineField.ValueEquals(other.IsDefineField)
            && ParentEntities.ValueEquals(other.ParentEntities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(DisplayName);
        hash.AddValue(Description);
        hash.AddValue(IsDefineField);
        hash.AddValue(ParentEntities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
