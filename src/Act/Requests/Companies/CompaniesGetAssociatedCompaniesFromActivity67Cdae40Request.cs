namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesGetAssociatedCompaniesFromActivity67Cdae40 operation.
/// </summary>
public sealed record CompaniesGetAssociatedCompaniesFromActivity67Cdae40Request
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ActivityId { get; init; }
}
