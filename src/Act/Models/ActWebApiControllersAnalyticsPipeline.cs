using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

public record ActWebApiControllersAnalyticsPipeline
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("start")]
    public DateTimeOffset? Start { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("end")]
    public DateTimeOffset? End { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dateType")]
    public int? DateType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valueType")]
    public int? ValueType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("probabilityValue")]
    public int? ProbabilityValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("probabilityOperation")]
    public string? ProbabilityOperation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountValue")]
    public double? AmountValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amountOperation")]
    public string? AmountOperation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("omitPrivate")]
    public bool? OmitPrivate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("typeIds")]
    public IReadOnlyList<string>? TypeIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userIds")]
    public IReadOnlyList<string>? UserIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stageIds")]
    public IReadOnlyList<string>? StageIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pickListItemIds")]
    public IReadOnlyList<string>? PickListItemIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statuses")]
    public IReadOnlyList<string>? Statuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiControllersAnalyticsPipeline? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Start.ValueEquals(other.Start)
            && End.ValueEquals(other.End)
            && DateType.ValueEquals(other.DateType)
            && ValueType.ValueEquals(other.ValueType)
            && ProbabilityValue.ValueEquals(other.ProbabilityValue)
            && ProbabilityOperation.ValueEquals(other.ProbabilityOperation)
            && AmountValue.ValueEquals(other.AmountValue)
            && AmountOperation.ValueEquals(other.AmountOperation)
            && OmitPrivate.ValueEquals(other.OmitPrivate)
            && TypeIds.ValueEquals(other.TypeIds)
            && UserIds.ValueEquals(other.UserIds)
            && StageIds.ValueEquals(other.StageIds)
            && PickListItemIds.ValueEquals(other.PickListItemIds)
            && Statuses.ValueEquals(other.Statuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Start);
        hash.AddValue(End);
        hash.AddValue(DateType);
        hash.AddValue(ValueType);
        hash.AddValue(ProbabilityValue);
        hash.AddValue(ProbabilityOperation);
        hash.AddValue(AmountValue);
        hash.AddValue(AmountOperation);
        hash.AddValue(OmitPrivate);
        hash.AddValue(TypeIds);
        hash.AddValue(UserIds);
        hash.AddValue(StageIds);
        hash.AddValue(PickListItemIds);
        hash.AddValue(Statuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
