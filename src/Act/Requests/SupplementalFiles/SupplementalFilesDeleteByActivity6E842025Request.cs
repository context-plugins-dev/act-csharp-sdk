namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesDeleteByActivity6E842025 operation.
/// </summary>
public sealed record SupplementalFilesDeleteByActivity6E842025Request
{
    /// <summary>
    /// The unique identifier (id) for a given activity.
    /// </summary>
    public required string Id { get; init; }
}
