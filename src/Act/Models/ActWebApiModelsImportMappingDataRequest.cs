using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

public record ActWebApiModelsImportMappingDataRequest
{
    /// <summary>
    /// Array of headers to map with fields
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("headers")]
    public IReadOnlyList<string>? Headers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
