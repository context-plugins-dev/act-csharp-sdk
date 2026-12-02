using System;
using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetActivityByUserEe78D56B operation.
/// </summary>
public sealed record AnalyticsGetActivityByUserEe78D56BRequest
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public IReadOnlyList<string>? TypeIds { get; init; }

    public IReadOnlyList<string>? UserIds { get; init; }
}
