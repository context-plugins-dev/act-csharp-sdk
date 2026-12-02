using System.Collections.Generic;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksGetTaskAlarmUpdates31784C81 operation.
/// </summary>
public sealed record TasksGetTaskAlarmUpdates31784C81Request
{
    /// <summary>
    /// The activity IDs to check.
    /// </summary>
    public required IReadOnlyList<string> ActivityIds { get; init; }
}
