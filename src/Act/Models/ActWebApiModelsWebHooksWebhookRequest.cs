using System.Text.Json.Serialization;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// WebhookRequest URL parameters
/// </summary>
public record ActWebApiModelsWebHooksWebhookRequest
{
    /// <summary>
    /// The entity the webhook will monitor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monitor")]
    public MonitorEnum? Monitor { get; init; }

    /// <summary>
    /// WebhookRequest action on the monitored table.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerEvent")]
    public TriggerEvent? TriggerEvent { get; init; }

    /// <summary>
    /// The entity name the webhook will monitor (only need to set for custom tables.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monitorName")]
    public string? MonitorName { get; init; }

    /// <summary>
    /// This defines a composite OData query options that can be used to perform query composition. Currently this only supports $filter, $orderby, $top, $skip, and $count
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryOption")]
    public string? QueryOption { get; init; }

    /// <summary>
    /// The callback url that the webhook will send the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("callbackUrl")]
    public string? CallbackUrl { get; init; }

    /// <summary>
    /// Client defined unique identifier (id) for this webhook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("callbackId")]
    public string? CallbackId { get; init; }

    /// <summary>
    /// The callback client secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("callbackToken")]
    public string? CallbackToken { get; init; }

    /// <summary>
    /// The SHA1 hash value for the X.509v3 certificate as a hexadecimal string to verify https calls to callback URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certHashString")]
    public string? CertHashString { get; init; }

    /// <summary>
    /// A brief description of why this webhook is being created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
