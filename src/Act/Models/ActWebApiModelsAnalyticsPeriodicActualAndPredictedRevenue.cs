using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// This model describes actual revenue vs. potential revenue vs. projected (weighted) revenue for a given time period. Projected values
///             are available for future time periods and describe the weighted total value of open activities. Potential is the total value
///             of all active opportunities for the time period
/// </summary>
public record ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue
{
    /// <summary>
    /// The name of a specific time interval
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timePeriod")]
    public string? TimePeriod { get; init; }

    /// <summary>
    /// The actual revenue with the time period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actual")]
    public double? Actual { get; init; }

    /// <summary>
    /// The total value of all active opportunities for the time period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("potential")]
    public double? Potential { get; init; }

    /// <summary>
    /// The projected weighted revenue for a given time period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projected")]
    public double? Projected { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
