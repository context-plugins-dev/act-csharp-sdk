namespace Act.Requests.Products;

/// <summary>
/// The inputs of the ProductsDelete8Eb4A086 operation.
/// </summary>
public sealed record ProductsDelete8Eb4A086Request
{
    /// <summary>
    /// The unique identifier (id) for a given product.
    /// </summary>
    public required string Id { get; init; }
}
