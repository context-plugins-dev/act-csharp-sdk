using System;
using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetCampaignResults0F89Cfc0 operation.
/// </summary>
public sealed record AnalyticsGetCampaignResults0F89Cfc0Request
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public IReadOnlyList<string>? CampaignIds { get; init; }
}
