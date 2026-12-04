using System;
using System.Text.Json.Serialization;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// Provides information about the registered webhook.
/// </summary>
public record ActWebApiModelsWebHooksRegistrationViewModel
{
    /// <summary>
    /// The unique identifier (id) for this webhook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Gets the name of the webhook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The entity that the webhook will monitor and raise events for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("monitor")]
    public MonitorActWebApiModelsWebHooksRegistrationViewModel? Monitor { get; init; }

    /// <summary>
    /// The action that will trigger the webhook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerEvent")]
    public TriggerEventActWebApiModelsWebHooksRegistrationViewModel? TriggerEvent { get; init; }

    /// <summary>
    /// The entity name that the webhook will monitor and raise events for.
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
    /// The unique identifier (id) for the user that this webhooks is registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userId")]
    public string? UserId { get; init; }

    /// <summary>
    /// The username that this webhook will broadcast triggered events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    /// <summary>
    /// The database name where the webhook is monitoring for activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("database")]
    public string? Database { get; init; }

    /// <summary>
    /// The database server name where the webhook is monitoring for activity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("server")]
    public string? Server { get; init; }

    /// <summary>
    /// The address of the authentication server issuing the token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authority")]
    public string? Authority { get; init; }

    /// <summary>
    /// The resource URL that the webhook will monitor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceUrl")]
    public string? ResourceUrl { get; init; }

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
    /// The date that the webhook was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    /// <summary>
    /// The date that the webhook was modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edited")]
    public DateTimeOffset? Edited { get; init; }

    /// <summary>
    /// The date that the webhook was suspended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suspended")]
    public DateTimeOffset? Suspended { get; init; }

    /// <summary>
    /// The number of failed attempts that has occured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedAttempts")]
    public int? FailedAttempts { get; init; }

    /// <summary>
    /// The number of failed restarts that have occured after registration has been suspended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedRestarts")]
    public int? FailedRestarts { get; init; }

    /// <summary>
    /// The date of the last notification sent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastNotificationSent")]
    public DateTimeOffset? LastNotificationSent { get; init; }

    /// <summary>
    /// A brief description of why this webhook is being created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
