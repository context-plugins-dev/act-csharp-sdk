using System.Collections.Generic;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksPutClearTaskAlarmsMulti6D1600Dd operation.
/// </summary>
public sealed record TasksPutClearTaskAlarmsMulti6D1600DdRequest
{
    /// <summary>
    /// IDs of the alarms to clear. Accepts either the 44-character composite format
    ///             (activityId + MMddyyyy, as returned by the alarms endpoint) or a plain 36-character
    ///             GUID (activityId only). When a GUID-only ID is provided, all occurrences of that
    ///             activity within the configured search range are cleared.
    /// </summary>
    public IReadOnlyList<string>? Ids { get; init; }
}
