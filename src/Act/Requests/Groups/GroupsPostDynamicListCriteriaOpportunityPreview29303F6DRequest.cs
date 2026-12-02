namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsPostDynamicListCriteriaOpportunityPreview29303F6D operation.
/// </summary>
public sealed record GroupsPostDynamicListCriteriaOpportunityPreview29303F6DRequest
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
