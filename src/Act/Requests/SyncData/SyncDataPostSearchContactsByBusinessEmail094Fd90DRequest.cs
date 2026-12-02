using System.Collections.Generic;

namespace Act.Requests.SyncData;

/// <summary>
/// The inputs of the SyncDataPostSearchContactsByBusinessEmail094Fd90D operation.
/// </summary>
public sealed record SyncDataPostSearchContactsByBusinessEmail094Fd90DRequest
{
    /// <summary>
    /// Array of business emails.
    /// </summary>
    public required IReadOnlyList<string> Body { get; init; }
}
