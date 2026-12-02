namespace Act.Requests.DocumentTypes;

/// <summary>
/// The inputs of the DocumentTypesGetHistoryTypesByDocumentType82E4F41A operation.
/// </summary>
public sealed record DocumentTypesGetHistoryTypesByDocumentType82E4F41ARequest
{
    /// <summary>
    /// The name of the history document type.
    /// </summary>
    public required string Name { get; init; }
}
