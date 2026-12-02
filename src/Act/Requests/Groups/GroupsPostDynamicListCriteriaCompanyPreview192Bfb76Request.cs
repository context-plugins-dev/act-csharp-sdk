namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsPostDynamicListCriteriaCompanyPreview192Bfb76 operation.
/// </summary>
public sealed record GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Request
{
    /// <summary>
    /// Include entities that are marked as private
    /// </summary>
    public bool? IncludePrivate { get; init; }

    /// <summary>
    /// Optional date format string for parsing date criteria values (e.g., "dd/MM/yyyy" or "MM/dd/yyyy"). If not provided, defaults to dd/MM/yyyy.
    /// </summary>
    public string? DateFormat { get; init; }
}
