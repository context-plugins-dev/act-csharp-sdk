namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersPutOpportunityPipelineViewSettingsCb26E079 operation.
/// </summary>
public sealed record UsersPutOpportunityPipelineViewSettingsCb26E079Request
{
    /// <summary>
    /// The unique identifier (id) for the current logged in user.
    /// </summary>
    public required string UserIdTemplate { get; init; }

    /// <summary>
    /// The unique identifier (id) the user.
    /// </summary>
    public string? UserId { get; init; }

    /// <summary>
    /// The configuration schema definitions file (XML|Json)
    /// </summary>
    public string? SettingsDefinition { get; init; }
}
