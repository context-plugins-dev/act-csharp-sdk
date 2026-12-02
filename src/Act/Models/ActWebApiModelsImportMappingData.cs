using System.Collections.Generic;
using System.Text.Json.Serialization;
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
}
