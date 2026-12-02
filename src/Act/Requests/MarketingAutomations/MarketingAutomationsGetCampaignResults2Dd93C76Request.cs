namespace Act.Requests.MarketingAutomations;

/// <summary>
/// The inputs of the MarketingAutomationsGetCampaignResults2Dd93C76 operation.
/// </summary>
public sealed record MarketingAutomationsGetCampaignResults2Dd93C76Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string Id { get; init; }
}
