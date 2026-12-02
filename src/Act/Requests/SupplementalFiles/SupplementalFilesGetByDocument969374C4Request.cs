namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesGetByDocument969374C4 operation.
/// </summary>
public sealed record SupplementalFilesGetByDocument969374C4Request
{
    /// <summary>
    /// The unique identifier for the history item.
    /// </summary>
    public required string Id { get; init; }
}
