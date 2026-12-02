namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesPutContactInNoteE698D4D1 operation.
/// </summary>
public sealed record NotesPutContactInNoteE698D4D1Request
{
    /// <summary>
    /// The unique identifier (id) for a given note.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact that is associated with a history item.
    /// </summary>
    public required string ContactId { get; init; }
}
