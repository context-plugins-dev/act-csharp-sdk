namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesPutAssociatedCompaniesToContact49B35Db0 operation.
/// </summary>
public sealed record CompaniesPutAssociatedCompaniesToContact49B35Db0Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string CompanyId { get; init; }
}
