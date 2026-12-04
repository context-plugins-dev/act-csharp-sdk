using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Act.Requests.Opportunities;

/// <summary>
/// The inputs of the OpportunitiesPatchOpportunityProduct647E55Bb operation.
/// </summary>
public sealed record OpportunitiesPatchOpportunityProduct647E55BbRequest
{
    /// <summary>
    /// The unique identifier (id) for a given opportunity.
    /// </summary>
    public required string OpportunityIdTemplate { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given opportunity product.
    /// </summary>
    public required string ProductIdTemplate { get; init; }

    /// <summary>
    /// A unique identifier (id) for a given opportunity product.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// The name of the opportunity product.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The cost of the opportunity product.
    /// </summary>
    public double? Cost { get; init; }

    /// <summary>
    /// The date that the opportunity product was created.
    /// </summary>
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The opportunity product's discounted percentage (ignore on updates).
    /// </summary>
    public double? Discount { get; init; }

    /// <summary>
    /// The discounted price of the opportunity product.
    /// </summary>
    public double? DiscountPrice { get; init; }

    /// <summary>
    /// The date that the opportunity product was lasted modified.
    /// </summary>
    public DateTimeOffset? EditDate { get; init; }

    /// <summary>
    /// A item number assigned to this opportunity product.
    /// </summary>
    public string? ItemNumber { get; init; }

    /// <summary>
    /// A unique identifier (id) for a given opportunity.
    /// </summary>
    public string? OpportunityId { get; init; }

    /// <summary>
    /// The price of the opportunity product.
    /// </summary>
    public double? Price { get; init; }

    /// <summary>
    /// A unique identifier (id) for a given product.
    /// </summary>
    public string? ProductId { get; init; }

    /// <summary>
    /// The quantity of opportunity products.
    /// </summary>
    public double? Quantity { get; init; }

    /// <summary>
    /// The quantity of opportunity products.
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// The total pricie of the opportunity product (adjusted price * quantity).
    /// </summary>
    public double? Total { get; init; }

    /// <summary>
    /// Define is product linked with Quickbooks Product
    /// </summary>
    public bool? IsQuickbooksProduct { get; init; }

    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? CustomFields { get; init; }

    public DateTimeOffset? Created { get; init; }

    public DateTimeOffset? Edited { get; init; }

    public string? EditedBy { get; init; }

    public string? RecordManager { get; init; }
}
