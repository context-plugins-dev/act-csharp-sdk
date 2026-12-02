using System;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32 operation.
/// </summary>
public sealed record AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Request
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public required string UserId { get; init; }
}
