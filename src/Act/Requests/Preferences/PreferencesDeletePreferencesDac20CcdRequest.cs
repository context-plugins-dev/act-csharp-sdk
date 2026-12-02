namespace Act.Requests.Preferences;

/// <summary>
/// The inputs of the PreferencesDeletePreferencesDac20Ccd operation.
/// </summary>
public sealed record PreferencesDeletePreferencesDac20CcdRequest
{
    /// <summary>
    /// The unique identifier (id) for a given user preference.
    /// </summary>
    public required string Id { get; init; }
}
