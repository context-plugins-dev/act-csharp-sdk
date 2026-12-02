using System;
using Act.Models.Enums;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunityCloseReasonDetails6Bba1207 operation.
/// </summary>
public sealed record AnalyticsGetOpportunityCloseReasonDetails6Bba1207Request
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public required Status Status { get; init; }

    public required string CloseReason { get; init; }
}
