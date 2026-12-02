namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersDeleteAndContact6643F4Aa operation.
/// </summary>
public sealed record UsersDeleteAndContact6643F4AaRequest
{
    /// <summary>
    /// The unique identifier (id) for a given user.
    /// </summary>
    public required string Id { get; init; }
}
