namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesPostActivityAttachment1E201089 operation.
/// </summary>
public sealed record SupplementalFilesPostActivityAttachment1E201089Request
{
    /// <summary>
    /// The unique identifier (id) for a given activity.
    /// </summary>
    public required string Id { get; init; }
}
