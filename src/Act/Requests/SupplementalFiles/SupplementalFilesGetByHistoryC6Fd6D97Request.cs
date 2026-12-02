namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesGetByHistoryC6Fd6D97 operation.
/// </summary>
public sealed record SupplementalFilesGetByHistoryC6Fd6D97Request
{
    /// <summary>
    /// The unique identifier for the history item.
    /// </summary>
    public required string Id { get; init; }
}
