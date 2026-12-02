using System.Collections.Generic;

namespace Act.Requests.SyncData;

/// <summary>
/// The inputs of the SyncDataPostSearchSyncedExternalId8F2C702D operation.
/// </summary>
public sealed record SyncDataPostSearchSyncedExternalId8F2C702DRequest
{
    /// <summary>
    /// Array of external ids.
    /// </summary>
    public required IReadOnlyList<string> Body { get; init; }
}
