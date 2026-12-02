namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersGetPermissionsBb6D4D6B operation.
/// </summary>
public sealed record UsersGetPermissionsBb6D4D6BRequest
{
    public required string UserId { get; init; }
}
