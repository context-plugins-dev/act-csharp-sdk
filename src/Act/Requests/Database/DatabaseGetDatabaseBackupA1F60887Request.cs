namespace Act.Requests.Database;

/// <summary>
/// The inputs of the DatabaseGetDatabaseBackupA1F60887 operation.
/// </summary>
public sealed record DatabaseGetDatabaseBackupA1F60887Request
{
    /// <summary>
    /// The unique identifier (filename) for a given database backupUser file.
    /// </summary>
    public required string Filename { get; init; }
}
