using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Describes historical e-marketing information.
/// </summary>
public record ActWebApiModelsAnalyticsEmarketingHistory
{
    /// <summary>
    /// Gets the total number of e-marketing emails sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sends")]
    public int? Sends { get; init; }

    /// <summary>
    /// Describes information about e-marketing email actions
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emailActions")]
    public IReadOnlyList<ActWebApiModelsAnalyticsEmailAction>? EmailActions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
