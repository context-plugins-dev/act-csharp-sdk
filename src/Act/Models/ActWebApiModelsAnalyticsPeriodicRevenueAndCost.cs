using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Sales revenue or revenues is income received from selling goods or services over a period of time.
/// </summary>
public record ActWebApiModelsAnalyticsPeriodicRevenueAndCost
{
    /// <summary>
    /// The name of a specific time interval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timePeriod")]
    public string? TimePeriod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alternateText")]
    public string? AlternateText { get; init; }

    /// <summary>
    /// The income generated from sale of goods or services, or any other use of capital or assets, associated with the main operations of an organization before any costs or expenses are deducted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revenue")]
    public double? Revenue { get; init; }

    /// <summary>
    /// An amount that has to be paid or given up in order to get something.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cost")]
    public double? Cost { get; init; }

    /// <summary>
    /// Total count of opportunity produces assicated with the revenue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oppCount")]
    public int? OppCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
