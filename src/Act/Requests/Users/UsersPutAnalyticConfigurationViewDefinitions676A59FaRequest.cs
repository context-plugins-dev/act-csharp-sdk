namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersPutAnalyticConfigurationViewDefinitions676A59Fa operation.
/// </summary>
public sealed record UsersPutAnalyticConfigurationViewDefinitions676A59FaRequest
{
    /// <summary>
    /// The unique identifier (id) for the current logged in user.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The unique identifier (id) for the user.
    /// </summary>
    public string? UserId { get; init; }

    /// <summary>
    /// The configuration schema definitions file (XML|Json)
    /// </summary>
    public string? Definition { get; init; }
}
