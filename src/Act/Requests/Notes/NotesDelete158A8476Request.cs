namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesDelete158A8476 operation.
/// </summary>
public sealed record NotesDelete158A8476Request
{
    /// <summary>
    /// The unique identifier (id) for a given note.
    /// </summary>
    public required string Id { get; init; }
}
