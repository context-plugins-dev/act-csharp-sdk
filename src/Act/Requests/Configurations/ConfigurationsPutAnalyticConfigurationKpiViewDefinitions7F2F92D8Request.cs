namespace Act.Requests.Configurations;

/// <summary>
/// The inputs of the ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8 operation.
/// </summary>
public sealed record ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Request
{
    /// <summary>
    /// The kpi container name
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The unique identifier (id) for the user.
    /// </summary>
    public string? UserId { get; init; }

    /// <summary>
    /// The configuration schema definitions file (XML|Json)
    /// </summary>
    public string? Definition { get; init; }
}
