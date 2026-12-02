namespace Act.Requests.DocumentTypes;

/// <summary>
/// The inputs of the DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724 operation.
/// </summary>
public sealed record DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Request
{
    /// <summary>
    /// The name of the history document type.
    /// </summary>
    public required string Name { get; init; }
}
