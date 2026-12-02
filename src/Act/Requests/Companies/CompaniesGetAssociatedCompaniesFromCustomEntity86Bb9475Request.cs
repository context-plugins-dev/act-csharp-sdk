namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475 operation.
/// </summary>
public sealed record CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Request
{
    /// <summary>
    /// The name of the custom entity.
    /// </summary>
    public required string EntityName { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given entity row
    /// </summary>
    public required string Id { get; init; }
}
