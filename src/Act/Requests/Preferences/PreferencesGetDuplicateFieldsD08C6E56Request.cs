using Act.Models.Enums;

namespace Act.Requests.Preferences;

/// <summary>
/// The inputs of the PreferencesGetDuplicateFieldsD08C6E56 operation.
/// </summary>
public sealed record PreferencesGetDuplicateFieldsD08C6E56Request
{
    /// <summary>
    /// Record type identifier (Contact|Company|Group).
    /// </summary>
    public required RecordTypeActWebApiPreferencesApi RecordType { get; init; }
}
