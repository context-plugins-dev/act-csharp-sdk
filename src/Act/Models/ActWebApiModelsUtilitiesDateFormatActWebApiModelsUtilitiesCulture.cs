using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// The Culture
/// </summary>
public record ActWebApiModelsUtilitiesDateFormatActWebApiModelsUtilitiesCulture
{
    /// <summary>
    /// Gets the custom format string for a long date and long time value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fullDateTimePattern")]
    public string? FullDateTimePattern { get; init; }

    /// <summary>
    /// Gets the custom format string for a long date value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("longDatePattern")]
    public string? LongDatePattern { get; init; }

    /// <summary>
    /// Gets the custom format string for a long time value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("longTimePattern")]
    public string? LongTimePattern { get; init; }

    /// <summary>
    /// Gets the custom format string for a short date value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shortDatePattern")]
    public string? ShortDatePattern { get; init; }

    /// <summary>
    /// Gets the custom format string for a short time value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shortTimePattern")]
    public string? ShortTimePattern { get; init; }

    /// <summary>
    /// Gets the custom format string for a sortable date and time value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sortableDateTimePattern")]
    public string? SortableDateTimePattern { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
