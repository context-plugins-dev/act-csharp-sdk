using System;
using Act.Models.Enums;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunityCloseReasonCountAbe6C32D operation.
/// </summary>
public sealed record AnalyticsGetOpportunityCloseReasonCountAbe6C32DRequest
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public required Status Status { get; init; }
}
