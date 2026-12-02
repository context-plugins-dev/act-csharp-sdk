namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersDelete3C7F08Ed operation.
/// </summary>
public sealed record UsersDelete3C7F08EdRequest
{
    /// <summary>
    /// The unique identifier (id) for a given user.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The unique identifier (id) for the user to reassign records to.  If null, all records for this user will be deleted.
    /// </summary>
    public string? ReassignTo { get; init; }

    /// <summary>
    /// If true, the contact for this user will also be removed.
    /// </summary>
    public bool? RemoveContact { get; init; }
}
