using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// The current process for a given opportunity.
/// </summary>
public record ActWebApiModelsOpportunitiesProcessRequest
{
    /// <summary>
    /// The name of the process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusVariantHzilgy? Status { get; init; }

    /// <summary>
    /// The description of the process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Customized stages for the new process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stages")]
    public IReadOnlyList<ActWebApiModelsOpportunitiesStageInfo>? Stages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsOpportunitiesProcessRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && Description.ValueEquals(other.Description)
            && Stages.ValueEquals(other.Stages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(Description);
        hash.AddValue(Stages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
