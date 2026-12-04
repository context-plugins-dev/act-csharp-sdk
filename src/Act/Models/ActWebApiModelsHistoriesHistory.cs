using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

public record ActWebApiModelsHistoriesHistory
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordManagerID")]
    public string? RecordManagerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordManager")]
    public string? RecordManager { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createUserID")]
    public string? CreateUserId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createUserName")]
    public string? CreateUserName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("editUserID")]
    public string? EditUserId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("editUserName")]
    public string? EditUserName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactEmail")]
    public string? ContactEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactPhone")]
    public string? ContactPhone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactPhoneExt")]
    public string? ContactPhoneExt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contactCompany")]
    public string? ContactCompany { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrivate")]
    public bool? IsPrivate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("details")]
    public string? Details { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regarding")]
    public string? Regarding { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration")]
    public string? Duration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outlookID")]
    public string? OutlookId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("historyTypeID")]
    public int? HistoryTypeId { get; init; }

    /// <summary>
    /// This class provides information about the history event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("historyType")]
    public ActWebApiModelsHistoriesHistoryType? HistoryType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edited")]
    public DateTimeOffset? Edited { get; init; }

    /// <summary>
    /// List of companies that are associated to this history entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companies")]
    public IReadOnlyList<ActWebApiModelsCompaniesEmbeddedCompany>? Companies { get; init; }

    /// <summary>
    /// List of contacts that are associated to this history entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contacts")]
    public IReadOnlyList<ActWebApiModelsContactsEmbeddedContact>? Contacts { get; init; }

    /// <summary>
    /// List a groups that are associated to this history entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<ActWebApiModelsGroupsEmbeddedGroup>? Groups { get; init; }

    /// <summary>
    /// List a opportunities that are associated to this history entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opportunities")]
    public IReadOnlyList<ActWebApiModelsOpportunitiesEmbeddedOpportunity>? Opportunities { get; init; }

    /// <summary>
    /// Gets the attachment referenced by this history item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachment")]
    public ActWebApiModelsAttachmentsAttachmentVariantCzfkdr? Attachment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsHistoriesHistory? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && RecordManagerId.ValueEquals(other.RecordManagerId)
            && RecordManager.ValueEquals(other.RecordManager)
            && CreateUserId.ValueEquals(other.CreateUserId)
            && CreateUserName.ValueEquals(other.CreateUserName)
            && EditUserId.ValueEquals(other.EditUserId)
            && EditUserName.ValueEquals(other.EditUserName)
            && ContactEmail.ValueEquals(other.ContactEmail)
            && ContactPhone.ValueEquals(other.ContactPhone)
            && ContactPhoneExt.ValueEquals(other.ContactPhoneExt)
            && ContactCompany.ValueEquals(other.ContactCompany)
            && IsPrivate.ValueEquals(other.IsPrivate)
            && Details.ValueEquals(other.Details)
            && Regarding.ValueEquals(other.Regarding)
            && Duration.ValueEquals(other.Duration)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && OutlookId.ValueEquals(other.OutlookId)
            && HistoryTypeId.ValueEquals(other.HistoryTypeId)
            && HistoryType.ValueEquals(other.HistoryType)
            && Created.ValueEquals(other.Created)
            && Edited.ValueEquals(other.Edited)
            && Companies.ValueEquals(other.Companies)
            && Contacts.ValueEquals(other.Contacts)
            && Groups.ValueEquals(other.Groups)
            && Opportunities.ValueEquals(other.Opportunities)
            && Attachment.ValueEquals(other.Attachment)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(RecordManagerId);
        hash.AddValue(RecordManager);
        hash.AddValue(CreateUserId);
        hash.AddValue(CreateUserName);
        hash.AddValue(EditUserId);
        hash.AddValue(EditUserName);
        hash.AddValue(ContactEmail);
        hash.AddValue(ContactPhone);
        hash.AddValue(ContactPhoneExt);
        hash.AddValue(ContactCompany);
        hash.AddValue(IsPrivate);
        hash.AddValue(Details);
        hash.AddValue(Regarding);
        hash.AddValue(Duration);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(OutlookId);
        hash.AddValue(HistoryTypeId);
        hash.AddValue(HistoryType);
        hash.AddValue(Created);
        hash.AddValue(Edited);
        hash.AddValue(Companies);
        hash.AddValue(Contacts);
        hash.AddValue(Groups);
        hash.AddValue(Opportunities);
        hash.AddValue(Attachment);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
