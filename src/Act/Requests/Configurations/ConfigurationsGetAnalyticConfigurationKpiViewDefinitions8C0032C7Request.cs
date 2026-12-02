namespace Act.Requests.Configurations;

/// <summary>
/// The inputs of the ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7 operation.
/// </summary>
public sealed record ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Request
{
    /// <summary>
    /// The kpi view container name.
    /// </summary>
    public required string Name { get; init; }
}
