namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersGetPermissionsFae9Ef9C operation.
/// </summary>
public sealed record UsersGetPermissionsFae9Ef9CRequest
{
    public required string UserId { get; init; }

    public required string Id { get; init; }
}
