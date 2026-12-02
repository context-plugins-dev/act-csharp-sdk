namespace Act.Requests.Database;

/// <summary>
/// The inputs of the DatabaseDeleteDatabaseBackup13928Ffb operation.
/// </summary>
public sealed record DatabaseDeleteDatabaseBackup13928FfbRequest
{
    /// <summary>
    /// The unique identifier (filename) for a given database backupUser file.
    /// </summary>
    public required string Filename { get; init; }
}
