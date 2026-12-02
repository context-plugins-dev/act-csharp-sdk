namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesGetByActivityCf24B225 operation.
/// </summary>
public sealed record SupplementalFilesGetByActivityCf24B225Request
{
    /// <summary>
    /// The unique identifier for the activity.
    /// </summary>
    public required string Id { get; init; }
}
