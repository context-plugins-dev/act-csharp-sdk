namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesPostHistoryAttachmentsB509Af9D operation.
/// </summary>
public sealed record SupplementalFilesPostHistoryAttachmentsB509Af9DRequest
{
    /// <summary>
    /// The unique identifier (id) for a given history item.
    /// </summary>
    public required string Id { get; init; }
}
