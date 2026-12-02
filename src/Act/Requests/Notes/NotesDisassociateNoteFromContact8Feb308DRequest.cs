namespace Act.Requests.Notes;

/// <summary>
/// The inputs of the NotesDisassociateNoteFromContact8Feb308D operation.
/// </summary>
public sealed record NotesDisassociateNoteFromContact8Feb308DRequest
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
