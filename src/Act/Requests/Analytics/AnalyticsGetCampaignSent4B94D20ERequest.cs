using System;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetCampaignSent4B94D20E operation.
/// </summary>
public sealed record AnalyticsGetCampaignSent4B94D20ERequest
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }
}
