namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesPostDocumentAttachments32Fdfb20 operation.
/// </summary>
public sealed record SupplementalFilesPostDocumentAttachments32Fdfb20Request
{
    /// <summary>
    /// The unique identifier (id) for a given history item.
    /// </summary>
    public required string Id { get; init; }
}
