namespace Act.Requests.Contacts;

/// <summary>
/// The inputs of the ContactsPutWebInfo802Ba403 operation.
/// </summary>
public sealed record ContactsPutWebInfo802Ba403Request
{
    /// <summary>
    /// The unique identifier (id) for a given WebInfo Group.
    /// </summary>
    public required string IdTemplate { get; init; }

    /// <summary>
    /// The unique identifier (id) for a WebInfo Group HyperLink.
    /// </summary>
    public required string LinkId { get; init; }

    public string? Id { get; init; }

    /// <summary>
    /// Name of the anchor link tag
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Specifies the URL of the page the link will redirect to.
    /// </summary>
    public string? Href { get; init; }
}
