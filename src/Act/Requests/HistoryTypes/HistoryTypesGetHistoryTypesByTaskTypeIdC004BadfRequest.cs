namespace Act.Requests.HistoryTypes;

/// <summary>
/// The inputs of the HistoryTypesGetHistoryTypesByTaskTypeIdC004Badf operation.
/// </summary>
public sealed record HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfRequest
{
    /// <summary>
    /// The unique identifier (id) for a given activity type.
    /// </summary>
    public required int Id { get; init; }
}
