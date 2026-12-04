using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Result of contacts import
/// </summary>
public record ActWebApiModelsImportImportResult
{
    /// <summary>
    /// Define if import completed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isReady")]
    public bool? IsReady { get; init; }

    /// <summary>
    /// Define if import was successful
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    /// <summary>
    /// Error message if import went wrong
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Count of successfully added/merged records
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("successCount")]
    public int? SuccessCount { get; init; }

    /// <summary>
    /// Count of failed records
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedCount")]
    public int? FailedCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedErrors")]
    public IReadOnlyList<string>? FailedErrors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsImportImportResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IsReady.ValueEquals(other.IsReady)
            && Success.ValueEquals(other.Success)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && SuccessCount.ValueEquals(other.SuccessCount)
            && FailedCount.ValueEquals(other.FailedCount)
            && FailedErrors.ValueEquals(other.FailedErrors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IsReady);
        hash.AddValue(Success);
        hash.AddValue(ErrorMessage);
        hash.AddValue(SuccessCount);
        hash.AddValue(FailedCount);
        hash.AddValue(FailedErrors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
