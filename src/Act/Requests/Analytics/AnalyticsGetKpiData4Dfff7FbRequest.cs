using System;
using System.Collections.Generic;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetKpiData4Dfff7Fb operation.
/// </summary>
public sealed record AnalyticsGetKpiData4Dfff7FbRequest
{
    public required string GroupName { get; init; }

    public DateTimeOffset? Start { get; init; }

    public DateTimeOffset? End { get; init; }

    public int? DateType { get; init; }

    public int? ValueType { get; init; }

    public int? ProbabilityValue { get; init; }

    public string? ProbabilityOperation { get; init; }

    public double? AmountValue { get; init; }

    public string? AmountOperation { get; init; }

    public bool? OmitPrivate { get; init; }

    public IReadOnlyList<string>? TypeIds { get; init; }

    public IReadOnlyList<string>? UserIds { get; init; }

    public IReadOnlyList<string>? StageIds { get; init; }

    public IReadOnlyList<string>? PickListItemIds { get; init; }

    public IReadOnlyList<string>? Statuses { get; init; }
}
