using Act.Models.Enums;

namespace Act.Requests.WebhooksApi;

/// <summary>
/// The inputs of the WebhooksPatchB8C243E8 operation.
/// </summary>
public sealed record WebhooksPatchB8C243E8Request
{
    /// <summary>
    /// The unique identifier (id) for a given webhook.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The entity the webhook will monitor.
    /// </summary>
    public MonitorEnum? Monitor { get; init; }

    /// <summary>
    /// WebhookRequest action on the monitored table.
    /// </summary>
    public TriggerEvent? TriggerEvent { get; init; }

    /// <summary>
    /// The entity name the webhook will monitor (only need to set for custom tables.
    /// </summary>
    public string? MonitorName { get; init; }

    /// <summary>
    /// This defines a composite OData query options that can be used to perform query composition. Currently this only supports $filter, $orderby, $top, $skip, and $count
    /// </summary>
    public string? QueryOption { get; init; }

    /// <summary>
    /// The callback url that the webhook will send the response.
    /// </summary>
    public string? CallbackUrl { get; init; }

    /// <summary>
    /// Client defined unique identifier (id) for this webhook.
    /// </summary>
    public string? CallbackId { get; init; }

    /// <summary>
    /// The callback client secret.
    /// </summary>
    public string? CallbackToken { get; init; }

    /// <summary>
    /// The SHA1 hash value for the X.509v3 certificate as a hexadecimal string to verify https calls to callback URL.
    /// </summary>
    public string? CertHashString { get; init; }

    /// <summary>
    /// A brief description of why this webhook is being created.
    /// </summary>
    public string? Description { get; init; }
}
