using System;
using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunitySalesByRep75Fc5215 operation.
/// </summary>
public sealed record AnalyticsGetOpportunitySalesByRep75Fc5215Request
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public IReadOnlyList<string>? UserIds { get; init; }
}
