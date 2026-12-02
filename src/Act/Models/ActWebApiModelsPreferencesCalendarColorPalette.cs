using System.Text.Json.Serialization;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

public record ActWebApiModelsPreferencesCalendarColorPalette
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public Name? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hex")]
    public string? Hex { get; init; }

    /// <summary>
    /// Stands for "Red Green Blue." RGB refers to three hues of light that can be mixed together to create different colors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rgb")]
    public string? Rgb { get; init; }

    /// <summary>
    /// Stands for "Cyan Magenta Yellow Black." These are the four basic colors used for printing color images.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cmyk")]
    public string? Cmyk { get; init; }

    /// <summary>
    /// HSV (hue, saturation, value).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hsv")]
    public string? Hsv { get; init; }

    /// <summary>
    /// HSL (hue, saturation, lighting).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hsl")]
    public string? Hsl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
