namespace Act.Requests.Configurations;

/// <summary>
/// The inputs of the ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79A operation.
/// </summary>
public sealed record ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79ARequest
{
    /// <summary>
    /// The unique identifier (id) the user.
    /// </summary>
    public string? UserId { get; init; }

    /// <summary>
    /// The configuration schema definitions file (XML|Json)
    /// </summary>
    public string? SettingsDefinition { get; init; }
}
