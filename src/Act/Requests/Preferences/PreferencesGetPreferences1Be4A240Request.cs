using System.Collections.Generic;

namespace Act.Requests.Preferences;

/// <summary>
/// The inputs of the PreferencesGetPreferences1Be4A240 operation.
/// </summary>
public sealed record PreferencesGetPreferences1Be4A240Request
{
    /// <summary>
    /// A comma delimited base64 string of preference keys.
    /// </summary>
    public IReadOnlyList<string>? Search { get; init; }
}
