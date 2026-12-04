using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

public record ActWebApiModelsImportImportDataRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mappings")]
    public IReadOnlyList<ActWebApiModelsImportResolvedMapping>? Mappings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasHeaders")]
    public bool? HasHeaders { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentType")]
    public string? ContentType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityType")]
    public EntityType? EntityType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tempFilePath")]
    public string? TempFilePath { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsImportImportDataRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Mappings.ValueEquals(other.Mappings)
            && HasHeaders.ValueEquals(other.HasHeaders)
            && ContentType.ValueEquals(other.ContentType)
            && EntityType.ValueEquals(other.EntityType)
            && TempFilePath.ValueEquals(other.TempFilePath)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Mappings);
        hash.AddValue(HasHeaders);
        hash.AddValue(ContentType);
        hash.AddValue(EntityType);
        hash.AddValue(TempFilePath);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
