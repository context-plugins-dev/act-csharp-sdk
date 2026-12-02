namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesGetUploadStatusA24Af9D4 operation.
/// </summary>
public sealed record SupplementalFilesGetUploadStatusA24Af9D4Request
{
    /// <summary>
    /// The unique identifier of the entity being uploaded to.
    /// </summary>
    public required string Id { get; init; }
}
