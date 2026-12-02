using System;
using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetCampaignLeadInfoE08Ec92C operation.
/// </summary>
public sealed record AnalyticsGetCampaignLeadInfoE08Ec92CRequest
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public IReadOnlyList<string>? Statuses { get; init; }

    public IReadOnlyList<string>? UserIds { get; init; }

    public IReadOnlyList<string>? CampaignIds { get; init; }
}
