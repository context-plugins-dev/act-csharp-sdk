using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

public record ActWebApiModelsPreferencesSalutationNamePreferences
{
    /// <summary>
    /// List of affix types and values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nameAffixSettings")]
    public IReadOnlyList<ActWebApiModelsPreferencesNameAffixSetting>? NameAffixSettings { get; init; }

    /// <summary>
    /// List of salutation types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("salutationSettings")]
    public IReadOnlyList<ActWebApiModelsPreferencesSalutationSetting>? SalutationSettings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoShowDialog")]
    public bool? AutoShowDialog { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
