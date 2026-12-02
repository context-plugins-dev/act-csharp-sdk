using System.Text.Json.Serialization;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// The request model when posting a database lock.
/// </summary>
public record ActWebApiModelsDatabaseLockRequest
{
    /// <summary>
    /// A brief description for the database lock.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comments")]
    public string? Comments { get; init; }

    /// <summary>
    /// The number of minutes to delay before a lock is placed on the database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delayUntilLock")]
    public int? DelayUntilLock { get; init; }

    /// <summary>
    /// The reason for the lock.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public Reason? Reason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
