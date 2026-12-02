using System.Collections.Generic;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86 operation.
/// </summary>
public sealed record TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Request
{
    /// <summary>
    /// The ActivityID values of the activities to act on.
    ///             Corresponds to the ActivityID field returned by the alarm endpoints.
    /// </summary>
    public IReadOnlyList<string>? ActivityIds { get; init; }
}
