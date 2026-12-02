using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Assign opportunities request model.
/// </summary>
public record ActWebApiModelsOpportunitiesOpportunityListRequest
{
    /// <summary>
    /// List of opportunity identifiers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opportunities")]
    public IReadOnlyList<string>? Opportunities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
