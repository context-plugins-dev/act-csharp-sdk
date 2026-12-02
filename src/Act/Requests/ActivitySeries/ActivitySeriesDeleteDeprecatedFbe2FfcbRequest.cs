namespace Act.Requests.ActivitySeries;

/// <summary>
/// The inputs of the ActivitySeriesDeleteDeprecatedFbe2Ffcb operation.
/// </summary>
public sealed record ActivitySeriesDeleteDeprecatedFbe2FfcbRequest
{
    /// <summary>
    /// The unique identifier (id) for a given series activity.
    /// </summary>
    public required string Id { get; init; }
}
