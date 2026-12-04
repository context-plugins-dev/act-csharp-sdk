using System;
using System.Collections.Generic;
using System.Text.Json;
using Act.Models;

namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesPatchCompany316D8304 operation.
/// </summary>
public sealed record CompaniesPatchCompany316D8304Request
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }

    /// <summary>
    /// The unique identifier (id) for this company.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// The company's given name.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// The company's business address.
    /// </summary>
    public ActWebApiModelsAddressVariantSuwimi? Address { get; init; }

    /// <summary>
    /// The company's billing address.
    /// </summary>
    public ActWebApiModelsAddressVariantWxdvxv? BillingAddress { get; init; }

    /// <summary>
    /// A brief written representation or account of this company.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The name of a smaller part of a parent company tasked with overseeing different types of products or services than those offered by the parent company.
    /// </summary>
    public string? Division { get; init; }

    /// <summary>
    /// The company's fax phone number.
    /// </summary>
    public string? Fax { get; init; }

    /// <summary>
    /// The company's fax phone number extension.
    /// </summary>
    public string? FaxExtension { get; init; }

    /// <summary>
    /// This readonly property indicates that this company has divisions.
    /// </summary>
    public bool? HasDivisions { get; init; }

    /// <summary>
    /// The positional level of where this company lays within a company hierarchy.
    /// </summary>
    public int? HierarchyLevel { get; init; }

    /// <summary>
    /// The relative social or professional position of an individual within a group or organization.
    /// </summary>
    public string? IdStatus { get; init; }

    /// <summary>
    /// This readonly property displays the date that the opportunity was imported into the system.
    /// </summary>
    public DateTimeOffset? ImportDate { get; init; }

    /// <summary>
    /// Economic activity concerned with the processing of raw materials and manufacture of goods in factories.
    /// </summary>
    public string? Industry { get; init; }

    /// <summary>
    /// Indicates elevated security that only the creator/owner has access to this company.
    /// </summary>
    public bool? IsPrivate { get; init; }

    /// <summary>
    /// Access Levels
    /// </summary>
    public string? Acl { get; init; }

    /// <summary>
    /// The total number of employees that this company operates with.
    /// </summary>
    public int? NumberOfEmployees { get; init; }

    /// <summary>
    /// The unique identifier (id) of the parent company.
    /// </summary>
    public string? RootParentId { get; init; }

    /// <summary>
    /// The unique identifier (id) of the parent company.
    /// </summary>
    public string? ParentId { get; init; }

    /// <summary>
    /// The company's phone number.
    /// </summary>
    public string? Phone { get; init; }

    /// <summary>
    /// The company's phone number extension.
    /// </summary>
    public string? PhoneExtension { get; init; }

    /// <summary>
    /// Mention or allude to.
    /// </summary>
    public string? ReferredBy { get; init; }

    /// <summary>
    /// A part of a country, of the world, etc., that is different or separate from other parts in some way.
    /// </summary>
    public string? Region { get; init; }

    /// <summary>
    /// The amount of money that this company actually receives during a specific period, including discounts and deductions for returned merchandise.
    /// </summary>
    public double? Revenue { get; init; }

    /// <summary>
    /// The company's shipping address.
    /// </summary>
    public ActWebApiModelsAddressVariantUbgfaa? ShippingAddress { get; init; }

    /// <summary>
    /// Standard Industrial Classification (SIC) codes are four-digit numerical codes assigned by the U.S. government to business establishments to identify the primary business of the establishment.
    /// </summary>
    public string? SicCode { get; init; }

    /// <summary>
    /// Geographical area.
    /// </summary>
    public string? Territory { get; init; }

    /// <summary>
    /// An arrangement of characters (usually letters) representing a particular security listed on an exchange or otherwise traded publicly.
    /// </summary>
    public string? TickerSymbol { get; init; }

    /// <summary>
    /// The company's toll free phone number.
    /// </summary>
    public string? TollFreePhone { get; init; }

    /// <summary>
    /// The company's toll free phone number.
    /// </summary>
    public string? TollFreeExtension { get; init; }

    /// <summary>
    /// The company's website.
    /// </summary>
    public string? Website { get; init; }

    /// <summary>
    /// The record manager.
    /// </summary>
    public string? RecordManagerId { get; init; }

    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? CustomFields { get; init; }

    public DateTimeOffset? Created { get; init; }

    public DateTimeOffset? Edited { get; init; }

    public string? EditedBy { get; init; }

    public string? RecordManager { get; init; }
}
