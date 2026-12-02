using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunityForecastByProduct6A5F800E operation.
/// </summary>
public sealed record AnalyticsGetOpportunityForecastByProduct6A5F800ERequest
{
    public IReadOnlyList<string>? ProductIds { get; init; }
}
