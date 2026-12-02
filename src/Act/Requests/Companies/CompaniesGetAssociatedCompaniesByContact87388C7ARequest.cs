namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesGetAssociatedCompaniesByContact87388C7A operation.
/// </summary>
public sealed record CompaniesGetAssociatedCompaniesByContact87388C7ARequest
{
    /// <summary>
    /// The unique identifier (id) for a given contact.
    /// </summary>
    public required string ContactId { get; init; }
}
