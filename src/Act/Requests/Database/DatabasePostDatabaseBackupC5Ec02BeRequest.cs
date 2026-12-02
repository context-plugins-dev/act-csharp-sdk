namespace Act.Requests.Database;

/// <summary>
/// The inputs of the DatabasePostDatabaseBackupC5Ec02Be operation.
/// </summary>
public sealed record DatabasePostDatabaseBackupC5Ec02BeRequest
{
    /// <summary>
    /// An Act! user that has administrative privileges
    /// </summary>
    public string? Username { get; init; }

    /// <summary>
    /// The password that will be used to secure the database basckup file.
    /// </summary>
    public string? Password { get; init; }
}
