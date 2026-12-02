using System.Collections.Generic;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksPutSnoozeTaskAlarms0Badf053 operation.
/// </summary>
public sealed record TasksPutSnoozeTaskAlarms0Badf053Request
{
    /// <summary>
    /// The ActivityID values of the activities whose alarms should be snoozed.
    ///             Corresponds to the ActivityID field returned by the alarm endpoints.
    /// </summary>
    public IReadOnlyList<string>? ActivityIds { get; init; }

    /// <summary>
    /// The number of minutes to snooze the alarms for.
    /// </summary>
    public int? SnoozeMinutes { get; init; }
}
