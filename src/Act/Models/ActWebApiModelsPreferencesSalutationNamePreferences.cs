using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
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

    public virtual bool Equals(ActWebApiModelsPreferencesSalutationNamePreferences? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NameAffixSettings.ValueEquals(other.NameAffixSettings)
            && SalutationSettings.ValueEquals(other.SalutationSettings)
            && AutoShowDialog.ValueEquals(other.AutoShowDialog)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NameAffixSettings);
        hash.AddValue(SalutationSettings);
        hash.AddValue(AutoShowDialog);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
