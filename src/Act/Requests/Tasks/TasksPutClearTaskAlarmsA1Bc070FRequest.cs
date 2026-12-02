namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksPutClearTaskAlarmsA1Bc070F operation.
/// </summary>
public sealed record TasksPutClearTaskAlarmsA1Bc070FRequest
{
    /// <summary>
    /// The alarm identifier — either the 44-character composite format (activityId+MMddyyyy) or a plain 36-character activity GUID.
    /// </summary>
    public required string Id { get; init; }
}
