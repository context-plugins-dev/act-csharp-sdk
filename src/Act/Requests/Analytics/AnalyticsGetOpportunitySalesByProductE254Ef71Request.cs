using System;
using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunitySalesByProductE254Ef71 operation.
/// </summary>
public sealed record AnalyticsGetOpportunitySalesByProductE254Ef71Request
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public IReadOnlyList<string>? ProductIds { get; init; }
}
