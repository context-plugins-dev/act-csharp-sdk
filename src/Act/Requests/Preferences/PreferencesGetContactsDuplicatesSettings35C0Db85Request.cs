using Act.Models.Enums;

namespace Act.Requests.Preferences;

/// <summary>
/// The inputs of the PreferencesGetContactsDuplicatesSettings35C0Db85 operation.
/// </summary>
public sealed record PreferencesGetContactsDuplicatesSettings35C0Db85Request
{
    /// <summary>
    /// Record type identifier (Contact|Company|Group).
    /// </summary>
    public required RecordTypeActWebApiPreferencesApi RecordType { get; init; }
}
