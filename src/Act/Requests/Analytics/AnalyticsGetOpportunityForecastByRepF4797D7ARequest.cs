using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunityForecastByRepF4797D7A operation.
/// </summary>
public sealed record AnalyticsGetOpportunityForecastByRepF4797D7ARequest
{
    public IReadOnlyList<string>? UserIds { get; init; }
}
