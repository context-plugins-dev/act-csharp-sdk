namespace Act.Requests.WebhooksApi;

/// <summary>
/// The inputs of the WebhooksDelete649F8293 operation.
/// </summary>
public sealed record WebhooksDelete649F8293Request
{
    /// <summary>
    /// The unique identifier (id) for a given webhook.
    /// </summary>
    public required string Id { get; init; }
}
