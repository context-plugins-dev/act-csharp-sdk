using System;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunitySalesByProductDetails89Ce77Dd operation.
/// </summary>
public sealed record AnalyticsGetOpportunitySalesByProductDetails89Ce77DdRequest
{
    public required DateTimeOffset Start { get; init; }

    public required DateTimeOffset End { get; init; }

    public required string ProductId { get; init; }
}
