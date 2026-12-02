using System.Collections.Generic;

namespace Act.Requests.SyncData;

/// <summary>
/// The inputs of the SyncDataPostSearchSyncedCalendarUidsAc7119F4 operation.
/// </summary>
public sealed record SyncDataPostSearchSyncedCalendarUidsAc7119F4Request
{
    /// <summary>
    /// Array of calendar uids.
    /// </summary>
    public required IReadOnlyList<string> Body { get; init; }
}
