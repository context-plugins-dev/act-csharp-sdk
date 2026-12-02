namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsPostDynamicListCriteriaContactPreview04388Db5 operation.
/// </summary>
public sealed record GroupsPostDynamicListCriteriaContactPreview04388Db5Request
{
    /// <summary>
    /// Include entities that are marked as private
    /// </summary>
    public bool? IncludePrivate { get; init; }

    /// <summary>
    /// Include contacts and users
    /// </summary>
    public bool? IncludeUsers { get; init; }

    /// <summary>
    /// Optional date format string for parsing date criteria values (e.g., "dd/MM/yyyy" or "MM/dd/yyyy"). If not provided, defaults to dd/MM/yyyy.
    /// </summary>
    public string? DateFormat { get; init; }
}
