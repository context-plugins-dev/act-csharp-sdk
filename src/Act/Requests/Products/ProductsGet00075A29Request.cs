namespace Act.Requests.Products;

/// <summary>
/// The inputs of the ProductsGet00075A29 operation.
/// </summary>
public sealed record ProductsGet00075A29Request
{
    /// <summary>
    /// The unique identifier (id) for a given product.
    /// </summary>
    public required string Id { get; init; }
}
