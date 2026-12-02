namespace Act.Requests.Configurations;

/// <summary>
/// The inputs of the ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19Dc operation.
/// </summary>
public sealed record ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcRequest
{
    /// <summary>
    /// The unique identifier (id) for the user.
    /// </summary>
    public string? UserId { get; init; }

    /// <summary>
    /// The configuration schema definitions file (XML|Json)
    /// </summary>
    public string? Definition { get; init; }
}
