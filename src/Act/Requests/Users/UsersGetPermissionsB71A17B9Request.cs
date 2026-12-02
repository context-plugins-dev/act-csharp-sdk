namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersGetPermissionsB71A17B9 operation.
/// </summary>
public sealed record UsersGetPermissionsB71A17B9Request
{
    /// <summary>
    /// Unique identifier for the user's permission.
    /// </summary>
    public required string Id { get; init; }
}
