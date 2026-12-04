using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// A company is any entity that engages in business.
/// </summary>
public record ActWebApiModelsCompaniesCompanyActWebApiGroupsApi
{
    /// <summary>
    /// The unique identifier (id) for this company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The company's given name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The company's business address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("address")]
    public ActWebApiModelsAddressActWebApiModelsCompaniesCompany? Address { get; init; }

    /// <summary>
    /// The company's billing address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("billingAddress")]
    public ActWebApiModelsAddressActWebApiModelsCompaniesCompanyVariantWxdvxv? BillingAddress { get; init; }

    /// <summary>
    /// A brief written representation or account of this company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The name of a smaller part of a parent company tasked with overseeing different types of products or services than those offered by the parent company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("division")]
    public string? Division { get; init; }

    /// <summary>
    /// The company's fax phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fax")]
    public string? Fax { get; init; }

    /// <summary>
    /// The company's fax phone number extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("faxExtension")]
    public string? FaxExtension { get; init; }

    /// <summary>
    /// This readonly property indicates that this company has divisions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hasDivisions")]
    public bool? HasDivisions { get; init; }

    /// <summary>
    /// The positional level of where this company lays within a company hierarchy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hierarchyLevel")]
    public int? HierarchyLevel { get; init; }

    /// <summary>
    /// The relative social or professional position of an individual within a group or organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idStatus")]
    public string? IdStatus { get; init; }

    /// <summary>
    /// This readonly property displays the date that the opportunity was imported into the system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importDate")]
    public DateTimeOffset? ImportDate { get; init; }

    /// <summary>
    /// Economic activity concerned with the processing of raw materials and manufacture of goods in factories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industry")]
    public string? Industry { get; init; }

    /// <summary>
    /// Indicates elevated security that only the creator/owner has access to this company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrivate")]
    public bool? IsPrivate { get; init; }

    /// <summary>
    /// Access Levels
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acl")]
    public string? Acl { get; init; }

    /// <summary>
    /// The total number of employees that this company operates with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfEmployees")]
    public int? NumberOfEmployees { get; init; }

    /// <summary>
    /// The unique identifier (id) of the parent company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rootParentID")]
    public string? RootParentId { get; init; }

    /// <summary>
    /// The unique identifier (id) of the parent company.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentID")]
    public string? ParentId { get; init; }

    /// <summary>
    /// The company's phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    /// <summary>
    /// The company's phone number extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phoneExtension")]
    public string? PhoneExtension { get; init; }

    /// <summary>
    /// Mention or allude to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referredBy")]
    public string? ReferredBy { get; init; }

    /// <summary>
    /// A part of a country, of the world, etc., that is different or separate from other parts in some way.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    /// <summary>
    /// The amount of money that this company actually receives during a specific period, including discounts and deductions for returned merchandise.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revenue")]
    public double? Revenue { get; init; }

    /// <summary>
    /// The company's shipping address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shippingAddress")]
    public ActWebApiModelsAddressActWebApiModelsCompaniesCompanyVariantUbgfaa? ShippingAddress { get; init; }

    /// <summary>
    /// Standard Industrial Classification (SIC) codes are four-digit numerical codes assigned by the U.S. government to business establishments to identify the primary business of the establishment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sicCode")]
    public string? SicCode { get; init; }

    /// <summary>
    /// Geographical area.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("territory")]
    public string? Territory { get; init; }

    /// <summary>
    /// An arrangement of characters (usually letters) representing a particular security listed on an exchange or otherwise traded publicly.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tickerSymbol")]
    public string? TickerSymbol { get; init; }

    /// <summary>
    /// The company's toll free phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tollFreePhone")]
    public string? TollFreePhone { get; init; }

    /// <summary>
    /// The company's toll free phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tollFreeExtension")]
    public string? TollFreeExtension { get; init; }

    /// <summary>
    /// The company's website.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("website")]
    public string? Website { get; init; }

    /// <summary>
    /// The record manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordManagerID")]
    public string? RecordManagerId { get; init; }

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

    public virtual bool Equals(ActWebApiModelsCompaniesCompanyActWebApiGroupsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Address.ValueEquals(other.Address)
            && BillingAddress.ValueEquals(other.BillingAddress)
            && Description.ValueEquals(other.Description)
            && Division.ValueEquals(other.Division)
            && Fax.ValueEquals(other.Fax)
            && FaxExtension.ValueEquals(other.FaxExtension)
            && HasDivisions.ValueEquals(other.HasDivisions)
            && HierarchyLevel.ValueEquals(other.HierarchyLevel)
            && IdStatus.ValueEquals(other.IdStatus)
            && ImportDate.ValueEquals(other.ImportDate)
            && Industry.ValueEquals(other.Industry)
            && IsPrivate.ValueEquals(other.IsPrivate)
            && Acl.ValueEquals(other.Acl)
            && NumberOfEmployees.ValueEquals(other.NumberOfEmployees)
            && RootParentId.ValueEquals(other.RootParentId)
            && ParentId.ValueEquals(other.ParentId)
            && Phone.ValueEquals(other.Phone)
            && PhoneExtension.ValueEquals(other.PhoneExtension)
            && ReferredBy.ValueEquals(other.ReferredBy)
            && Region.ValueEquals(other.Region)
            && Revenue.ValueEquals(other.Revenue)
            && ShippingAddress.ValueEquals(other.ShippingAddress)
            && SicCode.ValueEquals(other.SicCode)
            && Territory.ValueEquals(other.Territory)
            && TickerSymbol.ValueEquals(other.TickerSymbol)
            && TollFreePhone.ValueEquals(other.TollFreePhone)
            && TollFreeExtension.ValueEquals(other.TollFreeExtension)
            && Website.ValueEquals(other.Website)
            && RecordManagerId.ValueEquals(other.RecordManagerId)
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
        hash.AddValue(Address);
        hash.AddValue(BillingAddress);
        hash.AddValue(Description);
        hash.AddValue(Division);
        hash.AddValue(Fax);
        hash.AddValue(FaxExtension);
        hash.AddValue(HasDivisions);
        hash.AddValue(HierarchyLevel);
        hash.AddValue(IdStatus);
        hash.AddValue(ImportDate);
        hash.AddValue(Industry);
        hash.AddValue(IsPrivate);
        hash.AddValue(Acl);
        hash.AddValue(NumberOfEmployees);
        hash.AddValue(RootParentId);
        hash.AddValue(ParentId);
        hash.AddValue(Phone);
        hash.AddValue(PhoneExtension);
        hash.AddValue(ReferredBy);
        hash.AddValue(Region);
        hash.AddValue(Revenue);
        hash.AddValue(ShippingAddress);
        hash.AddValue(SicCode);
        hash.AddValue(Territory);
        hash.AddValue(TickerSymbol);
        hash.AddValue(TollFreePhone);
        hash.AddValue(TollFreeExtension);
        hash.AddValue(Website);
        hash.AddValue(RecordManagerId);
        hash.AddValue(CustomFields);
        hash.AddValue(Created);
        hash.AddValue(Edited);
        hash.AddValue(EditedBy);
        hash.AddValue(RecordManager);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
