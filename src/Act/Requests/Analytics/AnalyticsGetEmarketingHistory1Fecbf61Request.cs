using System;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetEmarketingHistory1Fecbf61 operation.
/// </summary>
public sealed record AnalyticsGetEmarketingHistory1Fecbf61Request
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }
}
