namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesDeprecateDisassociateNoteFromContactA08A29Ee operation.
/// </summary>
public sealed record NotesDeprecateDisassociateNoteFromContactA08A29EeRequest
{
    /// <summary>
    /// The unique identifier (id) for a given note.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact that is associated with history item.
    /// </summary>
    public required string ContactId { get; init; }
}
