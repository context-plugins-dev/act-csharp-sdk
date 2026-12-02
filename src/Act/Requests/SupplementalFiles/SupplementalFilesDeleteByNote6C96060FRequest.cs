namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesDeleteByNote6C96060F operation.
/// </summary>
public sealed record SupplementalFilesDeleteByNote6C96060FRequest
{
    /// <summary>
    /// The unique identifier (id) for a given note.
    /// </summary>
    public required string Id { get; init; }
}
