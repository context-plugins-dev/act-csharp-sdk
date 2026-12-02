using Act.Models.Enums;

namespace Act.Requests.Preferences;

/// <summary>
/// The inputs of the PreferencesPutTasksPreferences33Bb4F54 operation.
/// </summary>
public sealed record PreferencesPutTasksPreferences33Bb4F54Request
{
    /// <summary>
    /// When clearing tasks.
    /// </summary>
    public ClearingTasks? ClearingTasks { get; init; }

    /// <summary>
    /// Activity conflict checking.
    /// </summary>
    public bool? TaskConflictChecking { get; init; }

    /// <summary>
    /// Make new activity public.
    /// </summary>
    public bool? MakeNewTaskPublic { get; init; }

    /// <summary>
    /// Schedule separate activities.
    /// </summary>
    public bool? SchedulingSeparateTasks { get; init; }

    /// <summary>
    /// Prompt to schedule an task for new contact.
    /// </summary>
    public bool? ScheduleTaskForNewContact { get; init; }
}
