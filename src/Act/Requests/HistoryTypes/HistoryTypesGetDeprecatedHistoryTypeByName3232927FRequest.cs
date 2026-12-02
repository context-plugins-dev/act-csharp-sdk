namespace Act.Requests.HistoryTypes;

/// <summary>
/// The inputs of the HistoryTypesGetDeprecatedHistoryTypeByName3232927F operation.
/// </summary>
public sealed record HistoryTypesGetDeprecatedHistoryTypeByName3232927FRequest
{
    /// <summary>
    /// The name of the history document type.
    /// </summary>
    public required string Name { get; init; }
}
