namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesPostNoteAttachmentsAcc89468 operation.
/// </summary>
public sealed record SupplementalFilesPostNoteAttachmentsAcc89468Request
{
    /// <summary>
    /// The unique identifier (id) for a given note.
    /// </summary>
    public required string Id { get; init; }
}
