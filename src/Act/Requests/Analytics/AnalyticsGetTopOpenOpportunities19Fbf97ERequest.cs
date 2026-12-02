using System;
using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetTopOpenOpportunities19Fbf97E operation.
/// </summary>
public sealed record AnalyticsGetTopOpenOpportunities19Fbf97ERequest
{
    public DateTimeOffset? Start { get; init; }

    public DateTimeOffset? End { get; init; }

    public int? DateType { get; init; }

    public int? ValueType { get; init; }

    public int? ProbabilityValue { get; init; }

    public string? ProbabilityOperation { get; init; }

    public double? AmountValue { get; init; }

    public string? AmountOperation { get; init; }

    public bool? OmitPrivate { get; init; }

    public int? Max { get; init; }

    public IReadOnlyList<string>? TypeIds { get; init; }

    public IReadOnlyList<string>? UserIds { get; init; }

    public IReadOnlyList<string>? StageIds { get; init; }

    public IReadOnlyList<string>? PickListItemIds { get; init; }

    public IReadOnlyList<string>? Statuses { get; init; }
}
