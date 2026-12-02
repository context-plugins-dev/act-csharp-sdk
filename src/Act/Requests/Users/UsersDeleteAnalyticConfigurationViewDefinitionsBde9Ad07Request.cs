namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07 operation.
/// </summary>
public sealed record UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Request
{
    /// <summary>
    /// The unique identifier (id) for the current logged in user.
    /// </summary>
    public required string Id { get; init; }
}
