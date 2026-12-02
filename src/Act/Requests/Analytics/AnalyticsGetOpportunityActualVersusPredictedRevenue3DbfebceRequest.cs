using System;
using Act.Models.Enums;

namespace Act.Requests.Analytics;

/// <summary>
/// The inputs of the AnalyticsGetOpportunityActualVersusPredictedRevenue3Dbfebce operation.
/// </summary>
public sealed record AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceRequest
{
    /// <summary>
    /// An intervening period of time.
    /// </summary>
    public ArgsInterval? ArgsInterval { get; init; }

    /// <summary>
    /// The start date that the period requesting.
    /// </summary>
    public DateTimeOffset? ArgsStart { get; init; }

    /// <summary>
    /// The end date that the period requesting.
    /// </summary>
    public DateTimeOffset? ArgsEnd { get; init; }

    /// <summary>
    /// The oppourtunity products that will be evaludated to generate the revenue data.
    /// </summary>
    public int? ArgsFiscalYearStart { get; init; }
}
