using System;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunityWonVersusLost797C4A7F operation.
/// </summary>
public sealed record AnalyticsGetOpportunityWonVersusLost797C4A7FRequest
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }
}
