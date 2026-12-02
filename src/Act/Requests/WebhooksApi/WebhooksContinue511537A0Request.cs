namespace Act.Requests.WebhooksApi;

/// <summary>
/// The inputs of the WebhooksContinue511537A0 operation.
/// </summary>
public sealed record WebhooksContinue511537A0Request
{
    /// <summary>
    /// The unique identifier (id) for a given webhook.
    /// </summary>
    public required string Id { get; init; }
}
