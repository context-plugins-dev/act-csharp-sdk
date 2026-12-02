namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesDeleteByDocumentD3D6Ec90 operation.
/// </summary>
public sealed record SupplementalFilesDeleteByDocumentD3D6Ec90Request
{
    /// <summary>
    /// The unique identifier (id) for a given history item.
    /// </summary>
    public required string Id { get; init; }
}
