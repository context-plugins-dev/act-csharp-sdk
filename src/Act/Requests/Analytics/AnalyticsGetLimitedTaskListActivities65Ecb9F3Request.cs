using System;
using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetLimitedTaskListActivities65Ecb9F3 operation.
/// </summary>
public sealed record AnalyticsGetLimitedTaskListActivities65Ecb9F3Request
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public int? Max { get; init; }

    public IReadOnlyList<string>? TypeIds { get; init; }

    public IReadOnlyList<string>? PriorityIds { get; init; }
}
