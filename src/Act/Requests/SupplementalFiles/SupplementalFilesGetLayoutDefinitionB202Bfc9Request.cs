namespace Act.Requests.SupplementalFiles;

/// <summary>
/// The inputs of the SupplementalFilesGetLayoutDefinitionB202Bfc9 operation.
/// </summary>
public sealed record SupplementalFilesGetLayoutDefinitionB202Bfc9Request
{
    /// <summary>
    /// The filename for the layout definition.
    /// </summary>
    public required string Filename { get; init; }
}
