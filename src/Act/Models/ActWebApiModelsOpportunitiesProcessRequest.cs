using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// The current process for a given opportunity.
/// </summary>
public record ActWebApiModelsOpportunitiesProcessRequest
{
    /// <summary>
    /// The name of the process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public Status1ActWebApiOpportunitiesApi? Status { get; init; }

    /// <summary>
    /// The description of the process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Customized stages for the new process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stages")]
    public IReadOnlyList<ActWebApiModelsOpportunitiesStageInfo>? Stages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
