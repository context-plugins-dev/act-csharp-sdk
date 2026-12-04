using System;
using System.Text.Json.Serialization;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// The recurrence pattern for the activity.
/// </summary>
public record ActWebApiModelsActivitiesRecurSpecVariantVdwzqe
{
    /// <summary>
    /// Specifying the starting time for a given day.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seriesStart")]
    public DateTimeOffset? SeriesStart { get; init; }

    /// <summary>
    /// Specifying the day of a recurrence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("day")]
    public ActWebApiModelsActivitiesRecurDay? Day { get; init; }

    /// <summary>
    /// Specifying the ending time for a given day.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seriesEnd")]
    public DateTimeOffset? SeriesEnd { get; init; }

    /// <summary>
    /// Flag denoting whether an end date has been specified for the pattern. Note: If false, the following defaults are used: For Daily and Weekly: 2 years beyond the start date For Monthly and Yearly: June 6, 2073.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isEndless")]
    public bool? IsEndless { get; init; }

    /// <summary>
    /// Represents the specific month for certain recurrence patterns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("month")]
    public int? Month { get; init; }

    /// <summary>
    /// Represents how often for the recurrence patterns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("frequency")]
    public int? Frequency { get; init; }

    /// <summary>
    /// Represents a unit of time used to separate recurences (i.e. Daily, Weekly, Monthly, Yearly).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recurType")]
    public RecurType? RecurType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
