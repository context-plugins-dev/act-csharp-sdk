using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// The person who is designated for giving information or being a representative for an organization.
/// </summary>
public record ActWebApiModelsContactsContactActWebApiGroupsApi
{
    /// <summary>
    /// The unique identifier (id) for this contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The relative social or professional position of an individual within a group or organization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idStatus")]
    public string? IdStatus { get; init; }

    /// <summary>
    /// An indicator if this contact is also a user within the system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isUser")]
    public bool? IsUser { get; init; }

    /// <summary>
    /// The organization that this contact is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company")]
    public string? Company { get; init; }

    /// <summary>
    /// An area of special expertise or responsibility.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("department")]
    public string? Department { get; init; }

    /// <summary>
    /// The unique identifier (companyID) for a given companies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companyID")]
    public string? CompanyId { get; init; }

    /// <summary>
    /// The type of contact: Contact, Secondary, or User.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactType")]
    public string? ContactType { get; init; }

    /// <summary>
    /// A patronymic prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namePrefix")]
    public string? NamePrefix { get; init; }

    /// <summary>
    /// A personal given name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// A name between one's first name and surname.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("middleName")]
    public string? MiddleName { get; init; }

    /// <summary>
    /// The family name or surname.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// Provides additional information about the person that identifies an individual position, educational degree, accreditation, orffice, or honors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nameSuffix")]
    public string? NameSuffix { get; init; }

    /// <summary>
    /// The first name, any middle names, and surname of a contact.  This may also include name prefixes and sufixes that are defined within Act!
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fullName")]
    public string? FullName { get; init; }

    /// <summary>
    /// Assign this contact as a favorite.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isFavorite")]
    public bool? IsFavorite { get; init; }

    /// <summary>
    /// Identifies last communication or action with a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isImported")]
    public bool? IsImported { get; init; }

    /// <summary>
    /// This readonly property displays the date that the opportunity was imported into the system.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importDate")]
    public DateTimeOffset? ImportDate { get; init; }

    /// <summary>
    /// Identifies last communication or action with a contact.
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
    /// Identifies last communication or action with a contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastResults")]
    public string? LastResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastEmail")]
    public DateTimeOffset? LastEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastAttempt")]
    public DateTimeOffset? LastAttempt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastReach")]
    public DateTimeOffset? LastReach { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastMeeting")]
    public DateTimeOffset? LastMeeting { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastLetterSent")]
    public DateTimeOffset? LastLetterSent { get; init; }

    /// <summary>
    /// An online identifier alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messengerID")]
    public string? MessengerId { get; init; }

    /// <summary>
    /// Indicates how this contact came about.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referredBy")]
    public string? ReferredBy { get; init; }

    /// <summary>
    /// A gesture or utterance made as a greeting or acknowledgment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("salutation")]
    public string? Salutation { get; init; }

    /// <summary>
    /// The title or position this contact holds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTitle")]
    public string? JobTitle { get; init; }

    /// <summary>
    /// The contact's
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("amaScore")]
    public int? AmaScore { get; init; }

    /// <summary>
    /// A unique electronic address that an individual can be contacted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emailAddress")]
    public string? EmailAddress { get; init; }

    /// <summary>
    /// A unique electronic address that an individual can be contacted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("altEmailAddress")]
    public string? AltEmailAddress { get; init; }

    /// <summary>
    /// A unique electronic address that an individual can be contacted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personalEmailAddress")]
    public string? PersonalEmailAddress { get; init; }

    /// <summary>
    /// The contact's web site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("website")]
    public string? Website { get; init; }

    /// <summary>
    /// The anniversary of the day on which a person was born.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("birthday")]
    public DateTimeOffset? Birthday { get; init; }

    /// <summary>
    /// The contact's business address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessAddress")]
    public ActWebApiModelsAddressActWebApiModelsContactsContactVariantHnjfvw? BusinessAddress { get; init; }

    /// <summary>
    /// The contact's business phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessPhone")]
    public string? BusinessPhone { get; init; }

    /// <summary>
    /// The contact's business phone number extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessExtension")]
    public string? BusinessExtension { get; init; }

    /// <summary>
    /// The contact's business phone country code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessCountryCode")]
    public int? BusinessCountryCode { get; init; }

    /// <summary>
    /// The contact's business phone mask format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessMaskFormat")]
    public string? BusinessMaskFormat { get; init; }

    /// <summary>
    /// The contact's mobile phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mobilePhone")]
    public string? MobilePhone { get; init; }

    /// <summary>
    /// The contact's mobile phone extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mobileExtension")]
    public string? MobileExtension { get; init; }

    /// <summary>
    /// The contact's mobile phone country code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mobileCountryCode")]
    public int? MobileCountryCode { get; init; }

    /// <summary>
    /// The contact's mobile phone mask format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mobileMaskFormat")]
    public string? MobileMaskFormat { get; init; }

    /// <summary>
    /// The contact's fax phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("faxPhone")]
    public string? FaxPhone { get; init; }

    /// <summary>
    /// The contact's fax phone number extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("faxExtension")]
    public string? FaxExtension { get; init; }

    /// <summary>
    /// The contact's fax phone country code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("faxCountryCode")]
    public int? FaxCountryCode { get; init; }

    /// <summary>
    /// The contact's fax phone mask format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("faxMaskFormat")]
    public string? FaxMaskFormat { get; init; }

    /// <summary>
    /// The contact's home address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("homeAddress")]
    public ActWebApiModelsAddressActWebApiModelsContactsContactVariantBhwthg? HomeAddress { get; init; }

    /// <summary>
    /// The contact's home phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("homePhone")]
    public string? HomePhone { get; init; }

    /// <summary>
    /// The contact's home phone extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("homeExtension")]
    public string? HomeExtension { get; init; }

    /// <summary>
    /// The contact's home phone country code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("homeCountryCode")]
    public int? HomeCountryCode { get; init; }

    /// <summary>
    /// The contact's home phone mask format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("homeMaskFormat")]
    public string? HomeMaskFormat { get; init; }

    /// <summary>
    /// The contact's alternate phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alternatePhone")]
    public string? AlternatePhone { get; init; }

    /// <summary>
    /// The contact's alternate phone number extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alternateExtension")]
    public string? AlternateExtension { get; init; }

    /// <summary>
    /// The contact's alternate phone country code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alternateCountryCode")]
    public int? AlternateCountryCode { get; init; }

    /// <summary>
    /// The contact's alternate phone mask.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alternateMaskFormat")]
    public string? AlternateMaskFormat { get; init; }

    /// <summary>
    /// The contact's pager phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pagerPhone")]
    public string? PagerPhone { get; init; }

    /// <summary>
    /// The contact's pager phone number extension
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pagerExtension")]
    public string? PagerExtension { get; init; }

    /// <summary>
    /// The contact's pager phone country code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pagerCountryCode")]
    public int? PagerCountryCode { get; init; }

    /// <summary>
    /// The contact's pager phone mask.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pagerMaskFormat")]
    public string? PagerMaskFormat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aemOptOut")]
    public bool? AemOptOut { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aemBounceBack")]
    public bool? AemBounceBack { get; init; }

    /// <summary>
    /// The record manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordManagerID")]
    public string? RecordManagerId { get; init; }

    /// <summary>
    /// Quickbooks external Id to match record with quickbooks contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quickbooksId")]
    public string? QuickbooksId { get; init; }

    /// <summary>
    /// Nylas contact Id to match record with a contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nylasContactId")]
    public string? NylasContactId { get; init; }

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

    public virtual bool Equals(ActWebApiModelsContactsContactActWebApiGroupsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && IdStatus.ValueEquals(other.IdStatus)
            && IsUser.ValueEquals(other.IsUser)
            && Company.ValueEquals(other.Company)
            && Department.ValueEquals(other.Department)
            && CompanyId.ValueEquals(other.CompanyId)
            && ContactType.ValueEquals(other.ContactType)
            && NamePrefix.ValueEquals(other.NamePrefix)
            && FirstName.ValueEquals(other.FirstName)
            && MiddleName.ValueEquals(other.MiddleName)
            && LastName.ValueEquals(other.LastName)
            && NameSuffix.ValueEquals(other.NameSuffix)
            && FullName.ValueEquals(other.FullName)
            && IsFavorite.ValueEquals(other.IsFavorite)
            && IsImported.ValueEquals(other.IsImported)
            && ImportDate.ValueEquals(other.ImportDate)
            && IsPrivate.ValueEquals(other.IsPrivate)
            && Acl.ValueEquals(other.Acl)
            && LastResults.ValueEquals(other.LastResults)
            && LastEmail.ValueEquals(other.LastEmail)
            && LastAttempt.ValueEquals(other.LastAttempt)
            && LastReach.ValueEquals(other.LastReach)
            && LastMeeting.ValueEquals(other.LastMeeting)
            && LastLetterSent.ValueEquals(other.LastLetterSent)
            && MessengerId.ValueEquals(other.MessengerId)
            && ReferredBy.ValueEquals(other.ReferredBy)
            && Salutation.ValueEquals(other.Salutation)
            && JobTitle.ValueEquals(other.JobTitle)
            && AmaScore.ValueEquals(other.AmaScore)
            && EmailAddress.ValueEquals(other.EmailAddress)
            && AltEmailAddress.ValueEquals(other.AltEmailAddress)
            && PersonalEmailAddress.ValueEquals(other.PersonalEmailAddress)
            && Website.ValueEquals(other.Website)
            && Birthday.ValueEquals(other.Birthday)
            && BusinessAddress.ValueEquals(other.BusinessAddress)
            && BusinessPhone.ValueEquals(other.BusinessPhone)
            && BusinessExtension.ValueEquals(other.BusinessExtension)
            && BusinessCountryCode.ValueEquals(other.BusinessCountryCode)
            && BusinessMaskFormat.ValueEquals(other.BusinessMaskFormat)
            && MobilePhone.ValueEquals(other.MobilePhone)
            && MobileExtension.ValueEquals(other.MobileExtension)
            && MobileCountryCode.ValueEquals(other.MobileCountryCode)
            && MobileMaskFormat.ValueEquals(other.MobileMaskFormat)
            && FaxPhone.ValueEquals(other.FaxPhone)
            && FaxExtension.ValueEquals(other.FaxExtension)
            && FaxCountryCode.ValueEquals(other.FaxCountryCode)
            && FaxMaskFormat.ValueEquals(other.FaxMaskFormat)
            && HomeAddress.ValueEquals(other.HomeAddress)
            && HomePhone.ValueEquals(other.HomePhone)
            && HomeExtension.ValueEquals(other.HomeExtension)
            && HomeCountryCode.ValueEquals(other.HomeCountryCode)
            && HomeMaskFormat.ValueEquals(other.HomeMaskFormat)
            && AlternatePhone.ValueEquals(other.AlternatePhone)
            && AlternateExtension.ValueEquals(other.AlternateExtension)
            && AlternateCountryCode.ValueEquals(other.AlternateCountryCode)
            && AlternateMaskFormat.ValueEquals(other.AlternateMaskFormat)
            && PagerPhone.ValueEquals(other.PagerPhone)
            && PagerExtension.ValueEquals(other.PagerExtension)
            && PagerCountryCode.ValueEquals(other.PagerCountryCode)
            && PagerMaskFormat.ValueEquals(other.PagerMaskFormat)
            && AemOptOut.ValueEquals(other.AemOptOut)
            && AemBounceBack.ValueEquals(other.AemBounceBack)
            && RecordManagerId.ValueEquals(other.RecordManagerId)
            && QuickbooksId.ValueEquals(other.QuickbooksId)
            && NylasContactId.ValueEquals(other.NylasContactId)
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
        hash.AddValue(IdStatus);
        hash.AddValue(IsUser);
        hash.AddValue(Company);
        hash.AddValue(Department);
        hash.AddValue(CompanyId);
        hash.AddValue(ContactType);
        hash.AddValue(NamePrefix);
        hash.AddValue(FirstName);
        hash.AddValue(MiddleName);
        hash.AddValue(LastName);
        hash.AddValue(NameSuffix);
        hash.AddValue(FullName);
        hash.AddValue(IsFavorite);
        hash.AddValue(IsImported);
        hash.AddValue(ImportDate);
        hash.AddValue(IsPrivate);
        hash.AddValue(Acl);
        hash.AddValue(LastResults);
        hash.AddValue(LastEmail);
        hash.AddValue(LastAttempt);
        hash.AddValue(LastReach);
        hash.AddValue(LastMeeting);
        hash.AddValue(LastLetterSent);
        hash.AddValue(MessengerId);
        hash.AddValue(ReferredBy);
        hash.AddValue(Salutation);
        hash.AddValue(JobTitle);
        hash.AddValue(AmaScore);
        hash.AddValue(EmailAddress);
        hash.AddValue(AltEmailAddress);
        hash.AddValue(PersonalEmailAddress);
        hash.AddValue(Website);
        hash.AddValue(Birthday);
        hash.AddValue(BusinessAddress);
        hash.AddValue(BusinessPhone);
        hash.AddValue(BusinessExtension);
        hash.AddValue(BusinessCountryCode);
        hash.AddValue(BusinessMaskFormat);
        hash.AddValue(MobilePhone);
        hash.AddValue(MobileExtension);
        hash.AddValue(MobileCountryCode);
        hash.AddValue(MobileMaskFormat);
        hash.AddValue(FaxPhone);
        hash.AddValue(FaxExtension);
        hash.AddValue(FaxCountryCode);
        hash.AddValue(FaxMaskFormat);
        hash.AddValue(HomeAddress);
        hash.AddValue(HomePhone);
        hash.AddValue(HomeExtension);
        hash.AddValue(HomeCountryCode);
        hash.AddValue(HomeMaskFormat);
        hash.AddValue(AlternatePhone);
        hash.AddValue(AlternateExtension);
        hash.AddValue(AlternateCountryCode);
        hash.AddValue(AlternateMaskFormat);
        hash.AddValue(PagerPhone);
        hash.AddValue(PagerExtension);
        hash.AddValue(PagerCountryCode);
        hash.AddValue(PagerMaskFormat);
        hash.AddValue(AemOptOut);
        hash.AddValue(AemBounceBack);
        hash.AddValue(RecordManagerId);
        hash.AddValue(QuickbooksId);
        hash.AddValue(NylasContactId);
        hash.AddValue(CustomFields);
        hash.AddValue(Created);
        hash.AddValue(Edited);
        hash.AddValue(EditedBy);
        hash.AddValue(RecordManager);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
