namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesDeleteByHistoryA660565D operation.
/// </summary>
public sealed record SupplementalFilesDeleteByHistoryA660565DRequest
{
    /// <summary>
    /// The unique identifier (id) for a given history item.
    /// </summary>
    public required string Id { get; init; }
}
