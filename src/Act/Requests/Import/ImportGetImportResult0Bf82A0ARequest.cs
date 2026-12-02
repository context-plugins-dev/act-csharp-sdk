namespace Act.Requests.Import;

/// <summary>
/// The inputs of the ImportGetImportResult0Bf82A0A operation.
/// </summary>
public sealed record ImportGetImportResult0Bf82A0ARequest
{
    /// <summary>
    /// Unique import identifier.
    /// </summary>
    public required string Id { get; init; }
}
