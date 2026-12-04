using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

public record ActWebApiModelsImportMappingData
{
    /// <summary>
    /// List of fields valid for mapping
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetFields")]
    public IReadOnlyList<ActWebApiModelsImportWebImportField>? TargetFields { get; init; }

    /// <summary>
    /// Fields mappings
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mappings")]
    public IReadOnlyList<ActWebApiModelsImportResolvedMapping>? Mappings { get; init; }

    /// <summary>
    /// Define if all headers are unique
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uniqueHeaders")]
    public bool? UniqueHeaders { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsImportMappingData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetFields.ValueEquals(other.TargetFields)
            && Mappings.ValueEquals(other.Mappings)
            && UniqueHeaders.ValueEquals(other.UniqueHeaders)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetFields);
        hash.AddValue(Mappings);
        hash.AddValue(UniqueHeaders);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
