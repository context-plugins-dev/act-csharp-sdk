namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersGet8564C547 operation.
/// </summary>
public sealed record UsersGet8564C547Request
{
    /// <summary>
    /// The unique identifier (id) for a given user.
    /// </summary>
    public required string Id { get; init; }
}
