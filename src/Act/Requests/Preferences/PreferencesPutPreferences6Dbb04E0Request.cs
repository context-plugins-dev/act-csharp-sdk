using System.Collections.Generic;
using System.Text.Json;

namespace Act.Requests.Preferences;

/// <summary>
/// The inputs of the PreferencesPutPreferences6Dbb04E0 operation.
/// </summary>
public sealed record PreferencesPutPreferences6Dbb04E0Request
{
    public required string IdTemplate { get; init; }

    /// <summary>
    /// A base64 representation of the unique identifier (name).
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// A unique identifier (key) for this preference.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The preference setting.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement>? Value { get; init; }

    public bool? IsAdmin { get; init; }
}
