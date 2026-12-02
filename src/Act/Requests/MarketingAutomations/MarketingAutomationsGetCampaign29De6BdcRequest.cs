namespace Act.Requests.MarketingAutomations;

/// <summary>
/// The inputs of the MarketingAutomationsGetCampaign29De6Bdc operation.
/// </summary>
public sealed record MarketingAutomationsGetCampaign29De6BdcRequest
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string Id { get; init; }
}
