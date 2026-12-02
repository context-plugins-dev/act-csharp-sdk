namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesGetByNoteE6495E1B operation.
/// </summary>
public sealed record SupplementalFilesGetByNoteE6495E1BRequest
{
    /// <summary>
    /// The unique identifier for the note.
    /// </summary>
    public required string Id { get; init; }
}
