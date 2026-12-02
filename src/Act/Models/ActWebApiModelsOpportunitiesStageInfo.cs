using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// A class describes the stage of a particular {act.web.api.models.Opportunities.Opportunity} object.
/// </summary>
public record ActWebApiModelsOpportunitiesStageInfo
{
    /// <summary>
    /// The name of the stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The description of the stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The probability of the stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("probability")]
    public int? Probability { get; init; }

    /// <summary>
    /// The order of the stage progresses throw the process lifecycle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("number")]
    public int? Number { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
