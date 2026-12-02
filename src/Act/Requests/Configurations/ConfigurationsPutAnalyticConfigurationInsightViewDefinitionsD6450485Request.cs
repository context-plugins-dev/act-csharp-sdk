namespace Act.Requests.Configurations;

/// <summary>
/// The inputs of the ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485 operation.
/// </summary>
public sealed record ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Request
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
