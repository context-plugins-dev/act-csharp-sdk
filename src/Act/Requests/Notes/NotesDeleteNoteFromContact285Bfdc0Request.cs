namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesDeleteNoteFromContact285Bfdc0 operation.
/// </summary>
public sealed record NotesDeleteNoteFromContact285Bfdc0Request
{
    /// <summary>
    /// The unique identifier (id) for a given note.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact that is associated with a note.
    /// </summary>
    public required string ContactId { get; init; }
}
