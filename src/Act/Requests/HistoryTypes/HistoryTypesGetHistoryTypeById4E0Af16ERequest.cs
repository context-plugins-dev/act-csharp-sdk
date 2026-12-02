namespace Act.Requests.HistoryTypes;

/// <summary>
/// The inputs of the HistoryTypesGetHistoryTypeById4E0Af16E operation.
/// </summary>
public sealed record HistoryTypesGetHistoryTypeById4E0Af16ERequest
{
    /// <summary>
    /// The unique identifier (id) for a given history type.
    /// </summary>
    public required int Id { get; init; }
}
