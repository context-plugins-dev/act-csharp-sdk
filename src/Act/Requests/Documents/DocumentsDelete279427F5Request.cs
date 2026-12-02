namespace Act.Requests.Documents;

/// <summary>
/// The inputs of the DocumentsDelete279427F5 operation.
/// </summary>
public sealed record DocumentsDelete279427F5Request
{
    /// <summary>
    /// The unique identifier (id) for a given history document.
    /// </summary>
    public required string Id { get; init; }
}
