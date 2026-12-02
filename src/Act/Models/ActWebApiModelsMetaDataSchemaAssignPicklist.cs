using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

public record ActWebApiModelsMetaDataSchemaAssignPicklist
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("isLimitToList")]
    public required bool IsLimitToList { get; init; }

    [JsonPropertyName("isMultiSelect")]
    public required bool IsMultiSelect { get; init; }

    [JsonPropertyName("isTypeAhead")]
    public required bool IsTypeAhead { get; init; }

    [JsonPropertyName("showDescription")]
    public required bool ShowDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
