using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// Represents a single criteria item for filtering opportunities
/// </summary>
public record ActWebApiModelsListsCriteria
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("columnId")]
    public string? ColumnId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tableName")]
    public string? TableName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("columnName")]
    public string? ColumnName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tableDisplayName")]
    public string? TableDisplayName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("columnDisplayName")]
    public string? ColumnDisplayName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public Domain? Domain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operator")]
    public Operator? Operator { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leftParentheses")]
    public int? LeftParentheses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rightParentheses")]
    public int? RightParentheses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("values")]
    public IReadOnlyList<ActWebApiModelsListsXmlValue>? Values { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logicalOperator")]
    public LogicalOperator? LogicalOperator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsListsCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ColumnId.ValueEquals(other.ColumnId)
            && TableName.ValueEquals(other.TableName)
            && ColumnName.ValueEquals(other.ColumnName)
            && TableDisplayName.ValueEquals(other.TableDisplayName)
            && ColumnDisplayName.ValueEquals(other.ColumnDisplayName)
            && Domain.ValueEquals(other.Domain)
            && Operator.ValueEquals(other.Operator)
            && LeftParentheses.ValueEquals(other.LeftParentheses)
            && RightParentheses.ValueEquals(other.RightParentheses)
            && Values.ValueEquals(other.Values)
            && LogicalOperator.ValueEquals(other.LogicalOperator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ColumnId);
        hash.AddValue(TableName);
        hash.AddValue(ColumnName);
        hash.AddValue(TableDisplayName);
        hash.AddValue(ColumnDisplayName);
        hash.AddValue(Domain);
        hash.AddValue(Operator);
        hash.AddValue(LeftParentheses);
        hash.AddValue(RightParentheses);
        hash.AddValue(Values);
        hash.AddValue(LogicalOperator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
