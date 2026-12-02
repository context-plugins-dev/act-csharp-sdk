using System;

namespace Act.Requests.Products;

/// <summary>
/// The inputs of the ProductsPost37Ad3De4 operation.
/// </summary>
public sealed record ProductsPost37Ad3De4Request
{
    /// <summary>
    /// A unique identifier (id) for a given product.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// The name of the product.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The cost of the product.
    /// </summary>
    public double? Cost { get; init; }

    /// <summary>
    /// The date that the product was created.
    /// </summary>
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The date that the opportunity product was lasted modified.
    /// </summary>
    public DateTimeOffset? EditDate { get; init; }

    /// <summary>
    /// A item number assigned to this opportunity product.
    /// </summary>
    public string? ItemNumber { get; init; }

    /// <summary>
    /// The price of the opportunity product.
    /// </summary>
    public double? Price { get; init; }
}
