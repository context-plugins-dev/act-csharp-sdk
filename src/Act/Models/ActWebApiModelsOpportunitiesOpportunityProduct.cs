using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// This class describes a particular product that is associated with an opportunity.
/// </summary>
public record ActWebApiModelsOpportunitiesOpportunityProduct
{
    /// <summary>
    /// A unique identifier (id) for a given opportunity product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the opportunity product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The cost of the opportunity product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cost")]
    public double? Cost { get; init; }

    /// <summary>
    /// The date that the opportunity product was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The opportunity product's discounted percentage (ignore on updates).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discount")]
    public double? Discount { get; init; }

    /// <summary>
    /// The discounted price of the opportunity product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discountPrice")]
    public double? DiscountPrice { get; init; }

    /// <summary>
    /// The date that the opportunity product was lasted modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("editDate")]
    public DateTimeOffset? EditDate { get; init; }

    /// <summary>
    /// A item number assigned to this opportunity product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("itemNumber")]
    public string? ItemNumber { get; init; }

    /// <summary>
    /// A unique identifier (id) for a given opportunity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opportunityID")]
    public string? OpportunityId { get; init; }

    /// <summary>
    /// The price of the opportunity product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("price")]
    public double? Price { get; init; }

    /// <summary>
    /// A unique identifier (id) for a given product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("productID")]
    public string? ProductId { get; init; }

    /// <summary>
    /// The quantity of opportunity products.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quantity")]
    public double? Quantity { get; init; }

    /// <summary>
    /// The quantity of opportunity products.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// The total pricie of the opportunity product (adjusted price * quantity).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total")]
    public double? Total { get; init; }

    /// <summary>
    /// Define is product linked with Quickbooks Product
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isQuickbooksProduct")]
    public bool? IsQuickbooksProduct { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customFields")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? CustomFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edited")]
    public DateTimeOffset? Edited { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("editedBy")]
    public string? EditedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordManager")]
    public string? RecordManager { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsOpportunitiesOpportunityProduct? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Cost.ValueEquals(other.Cost)
            && CreateDate.ValueEquals(other.CreateDate)
            && Discount.ValueEquals(other.Discount)
            && DiscountPrice.ValueEquals(other.DiscountPrice)
            && EditDate.ValueEquals(other.EditDate)
            && ItemNumber.ValueEquals(other.ItemNumber)
            && OpportunityId.ValueEquals(other.OpportunityId)
            && Price.ValueEquals(other.Price)
            && ProductId.ValueEquals(other.ProductId)
            && Quantity.ValueEquals(other.Quantity)
            && Type.ValueEquals(other.Type)
            && Total.ValueEquals(other.Total)
            && IsQuickbooksProduct.ValueEquals(other.IsQuickbooksProduct)
            && CustomFields.ValueEquals(other.CustomFields)
            && Created.ValueEquals(other.Created)
            && Edited.ValueEquals(other.Edited)
            && EditedBy.ValueEquals(other.EditedBy)
            && RecordManager.ValueEquals(other.RecordManager)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Cost);
        hash.AddValue(CreateDate);
        hash.AddValue(Discount);
        hash.AddValue(DiscountPrice);
        hash.AddValue(EditDate);
        hash.AddValue(ItemNumber);
        hash.AddValue(OpportunityId);
        hash.AddValue(Price);
        hash.AddValue(ProductId);
        hash.AddValue(Quantity);
        hash.AddValue(Type);
        hash.AddValue(Total);
        hash.AddValue(IsQuickbooksProduct);
        hash.AddValue(CustomFields);
        hash.AddValue(Created);
        hash.AddValue(Edited);
        hash.AddValue(EditedBy);
        hash.AddValue(RecordManager);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
