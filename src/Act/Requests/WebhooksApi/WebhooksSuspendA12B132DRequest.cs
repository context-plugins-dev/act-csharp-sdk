namespace Act.Requests.WebhooksApi;

/// <summary>
/// The inputs of the WebhooksSuspendA12B132D operation.
/// </summary>
public sealed record WebhooksSuspendA12B132DRequest
{
    /// <summary>
    /// The unique identifier (id) for a given webhook.
    /// </summary>
    public required string Id { get; init; }
}
