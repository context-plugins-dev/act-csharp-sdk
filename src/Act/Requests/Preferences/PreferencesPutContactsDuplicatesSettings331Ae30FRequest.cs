using Act.Models.Enums;

namespace Act.Requests.Preferences;

/// <summary>
/// The inputs of the PreferencesPutContactsDuplicatesSettings331Ae30F operation.
/// </summary>
public sealed record PreferencesPutContactsDuplicatesSettings331Ae30FRequest
{
    /// <summary>
    /// Record type identifier (Contact|Company|Group).
    /// </summary>
    public required RecordTypeActWebApiPreferencesApi RecordType { get; init; }

    /// <summary>
    /// List of selected indexes
    /// </summary>
    public string? Fields { get; init; }
}
