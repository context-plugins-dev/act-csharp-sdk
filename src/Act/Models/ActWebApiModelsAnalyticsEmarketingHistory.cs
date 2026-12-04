using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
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

    public virtual bool Equals(ActWebApiModelsAnalyticsEmarketingHistory? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Sends.ValueEquals(other.Sends)
            && EmailActions.ValueEquals(other.EmailActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Sends);
        hash.AddValue(EmailActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
