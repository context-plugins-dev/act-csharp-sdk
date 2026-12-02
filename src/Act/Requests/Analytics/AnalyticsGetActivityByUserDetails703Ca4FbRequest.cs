using System;
using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetActivityByUserDetails703Ca4Fb operation.
/// </summary>
public sealed record AnalyticsGetActivityByUserDetails703Ca4FbRequest
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public required IReadOnlyList<string> TypeIds { get; init; }

    public required string UserId { get; init; }
}
