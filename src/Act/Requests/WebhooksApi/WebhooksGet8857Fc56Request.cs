namespace Act.Requests.WebhooksApi;

/// <summary>
/// The inputs of the WebhooksGet8857Fc56 operation.
/// </summary>
public sealed record WebhooksGet8857Fc56Request
{
    /// <summary>
    /// The unique identifier (id) for a given webhook.
    /// </summary>
    public required string Id { get; init; }
}
