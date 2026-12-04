using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Provides information about the current culture.
/// </summary>
public record ActWebApiModelsUtilitiesCulture
{
    /// <summary>
    /// Gets the full localized culture name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// Gets the culture name in the format languagecode2-country/regioncode2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Gets the culture name, consisting of the language, the country/region, and the optional script, that the culture is set to display.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nativeName")]
    public string? NativeName { get; init; }

    /// <summary>
    /// Gets the ISO 639-2 three-letter code for the language of the current System.Globalization.CultureInfo.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("threeLetterISOLanguageName")]
    public string? ThreeLetterIsoLanguageName { get; init; }

    /// <summary>
    /// Gets the ISO 639-1 two-letter code for the language of the current System.Globalization.CultureInfo.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("twoLetterISOLanguageName")]
    public string? TwoLetterIsoLanguageName { get; init; }

    /// <summary>
    /// The Culture
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateTimeFormat")]
    public ActWebApiModelsUtilitiesDateFormatActWebApiModelsUtilitiesCulture? DateTimeFormat { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
