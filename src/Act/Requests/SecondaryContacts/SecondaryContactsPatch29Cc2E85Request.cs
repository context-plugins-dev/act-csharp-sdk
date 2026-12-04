using System;
using System.Collections.Generic;
using System.Text.Json;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.SecondaryContacts;

/// <summary>
/// The inputs of the SecondaryContactsPatch29Cc2E85 operation.
/// </summary>
public sealed record SecondaryContactsPatch29Cc2E85Request
{
    /// <summary>
    /// The unique identifier for the primary contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given secondary contact.
    /// </summary>
    public required string IdTemplate { get; init; }

    public PhoneFormat? PhoneFormat { get; init; }

    /// <summary>
    /// The unique identifier (id) for this contact.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// The relative social or professional position of an individual within a group or organization.
    /// </summary>
    public string? IdStatus { get; init; }

    /// <summary>
    /// An indicator if this contact is also a user within the system.
    /// </summary>
    public bool? IsUser { get; init; }

    /// <summary>
    /// The organization that this contact is associated with.
    /// </summary>
    public string? Company { get; init; }

    /// <summary>
    /// An area of special expertise or responsibility.
    /// </summary>
    public string? Department { get; init; }

    /// <summary>
    /// The unique identifier (companyID) for a given companies.
    /// </summary>
    public string? CompanyId { get; init; }

    /// <summary>
    /// The type of contact: Contact, Secondary, or User.
    /// </summary>
    public string? ContactType { get; init; }

    /// <summary>
    /// A patronymic prefix.
    /// </summary>
    public string? NamePrefix { get; init; }

    /// <summary>
    /// A personal given name.
    /// </summary>
    public string? FirstName { get; init; }

    /// <summary>
    /// A name between one's first name and surname.
    /// </summary>
    public string? MiddleName { get; init; }

    /// <summary>
    /// The family name or surname.
    /// </summary>
    public string? LastName { get; init; }

    /// <summary>
    /// Provides additional information about the person that identifies an individual position, educational degree, accreditation, orffice, or honors.
    /// </summary>
    public string? NameSuffix { get; init; }

    /// <summary>
    /// The first name, any middle names, and surname of a contact.  This may also include name prefixes and sufixes that are defined within Act!
    /// </summary>
    public string? FullName { get; init; }

    /// <summary>
    /// Assign this contact as a favorite.
    /// </summary>
    public bool? IsFavorite { get; init; }

    /// <summary>
    /// Identifies last communication or action with a contact.
    /// </summary>
    public bool? IsImported { get; init; }

    /// <summary>
    /// This readonly property displays the date that the opportunity was imported into the system.
    /// </summary>
    public DateTimeOffset? ImportDate { get; init; }

    /// <summary>
    /// Identifies last communication or action with a contact.
    /// </summary>
    public bool? IsPrivate { get; init; }

    /// <summary>
    /// Access Levels
    /// </summary>
    public string? Acl { get; init; }

    /// <summary>
    /// Identifies last communication or action with a contact.
    /// </summary>
    public string? LastResults { get; init; }

    public DateTimeOffset? LastEmail { get; init; }

    public DateTimeOffset? LastAttempt { get; init; }

    public DateTimeOffset? LastReach { get; init; }

    public DateTimeOffset? LastMeeting { get; init; }

    public DateTimeOffset? LastLetterSent { get; init; }

    /// <summary>
    /// An online identifier alias.
    /// </summary>
    public string? MessengerId { get; init; }

    /// <summary>
    /// Indicates how this contact came about.
    /// </summary>
    public string? ReferredBy { get; init; }

    /// <summary>
    /// A gesture or utterance made as a greeting or acknowledgment.
    /// </summary>
    public string? Salutation { get; init; }

    /// <summary>
    /// The title or position this contact holds.
    /// </summary>
    public string? JobTitle { get; init; }

    /// <summary>
    /// The contact's
    /// </summary>
    public int? AmaScore { get; init; }

    /// <summary>
    /// A unique electronic address that an individual can be contacted.
    /// </summary>
    public string? EmailAddress { get; init; }

    /// <summary>
    /// A unique electronic address that an individual can be contacted.
    /// </summary>
    public string? AltEmailAddress { get; init; }

    /// <summary>
    /// A unique electronic address that an individual can be contacted.
    /// </summary>
    public string? PersonalEmailAddress { get; init; }

    /// <summary>
    /// The contact's web site.
    /// </summary>
    public string? Website { get; init; }

    /// <summary>
    /// The anniversary of the day on which a person was born.
    /// </summary>
    public DateTimeOffset? Birthday { get; init; }

    /// <summary>
    /// The contact's business address.
    /// </summary>
    public ActWebApiModelsAddressVariantHnjfvw? BusinessAddress { get; init; }

    /// <summary>
    /// The contact's business phone number.
    /// </summary>
    public string? BusinessPhone { get; init; }

    /// <summary>
    /// The contact's business phone number extension.
    /// </summary>
    public string? BusinessExtension { get; init; }

    /// <summary>
    /// The contact's business phone country code.
    /// </summary>
    public int? BusinessCountryCode { get; init; }

    /// <summary>
    /// The contact's business phone mask format.
    /// </summary>
    public string? BusinessMaskFormat { get; init; }

    /// <summary>
    /// The contact's mobile phone number.
    /// </summary>
    public string? MobilePhone { get; init; }

    /// <summary>
    /// The contact's mobile phone extension.
    /// </summary>
    public string? MobileExtension { get; init; }

    /// <summary>
    /// The contact's mobile phone country code.
    /// </summary>
    public int? MobileCountryCode { get; init; }

    /// <summary>
    /// The contact's mobile phone mask format.
    /// </summary>
    public string? MobileMaskFormat { get; init; }

    /// <summary>
    /// The contact's fax phone number.
    /// </summary>
    public string? FaxPhone { get; init; }

    /// <summary>
    /// The contact's fax phone number extension.
    /// </summary>
    public string? FaxExtension { get; init; }

    /// <summary>
    /// The contact's fax phone country code.
    /// </summary>
    public int? FaxCountryCode { get; init; }

    /// <summary>
    /// The contact's fax phone mask format.
    /// </summary>
    public string? FaxMaskFormat { get; init; }

    /// <summary>
    /// The contact's home address.
    /// </summary>
    public ActWebApiModelsAddressVariantBhwthg? HomeAddress { get; init; }

    /// <summary>
    /// The contact's home phone number.
    /// </summary>
    public string? HomePhone { get; init; }

    /// <summary>
    /// The contact's home phone extension.
    /// </summary>
    public string? HomeExtension { get; init; }

    /// <summary>
    /// The contact's home phone country code.
    /// </summary>
    public int? HomeCountryCode { get; init; }

    /// <summary>
    /// The contact's home phone mask format.
    /// </summary>
    public string? HomeMaskFormat { get; init; }

    /// <summary>
    /// The contact's alternate phone number.
    /// </summary>
    public string? AlternatePhone { get; init; }

    /// <summary>
    /// The contact's alternate phone number extension.
    /// </summary>
    public string? AlternateExtension { get; init; }

    /// <summary>
    /// The contact's alternate phone country code.
    /// </summary>
    public int? AlternateCountryCode { get; init; }

    /// <summary>
    /// The contact's alternate phone mask.
    /// </summary>
    public string? AlternateMaskFormat { get; init; }

    /// <summary>
    /// The contact's pager phone number.
    /// </summary>
    public string? PagerPhone { get; init; }

    /// <summary>
    /// The contact's pager phone number extension
    /// </summary>
    public string? PagerExtension { get; init; }

    /// <summary>
    /// The contact's pager phone country code.
    /// </summary>
    public int? PagerCountryCode { get; init; }

    /// <summary>
    /// The contact's pager phone mask.
    /// </summary>
    public string? PagerMaskFormat { get; init; }

    public bool? AemOptOut { get; init; }

    public bool? AemBounceBack { get; init; }

    /// <summary>
    /// The record manager.
    /// </summary>
    public string? RecordManagerId { get; init; }

    /// <summary>
    /// Quickbooks external Id to match record with quickbooks contact
    /// </summary>
    public string? QuickbooksId { get; init; }

    /// <summary>
    /// Nylas contact Id to match record with a contact
    /// </summary>
    public string? NylasContactId { get; init; }

    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? CustomFields { get; init; }

    public DateTimeOffset? Created { get; init; }

    public DateTimeOffset? Edited { get; init; }

    public string? EditedBy { get; init; }

    public string? RecordManager { get; init; }
}
