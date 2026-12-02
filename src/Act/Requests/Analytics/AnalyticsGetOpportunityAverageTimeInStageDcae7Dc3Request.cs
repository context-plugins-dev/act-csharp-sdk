using System;
using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3 operation.
/// </summary>
public sealed record AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Request
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public IReadOnlyList<string>? StageIds { get; init; }
}
