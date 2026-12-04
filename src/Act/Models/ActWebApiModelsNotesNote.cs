using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

public record ActWebApiModelsNotesNote
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordManager")]
    public string? RecordManager { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordManagerID")]
    public string? RecordManagerId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createUserID")]
    public string? CreateUserId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrivate")]
    public bool? IsPrivate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("noteText")]
    public string? NoteText { get; init; }

    /// <summary>
    /// The type of note.
    ///             POST: optional — defaults to 100 (General) if omitted.
    ///             PATCH: optional — existing value preserved if omitted.
    ///             PUT: required — omitting returns 400.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("noteTypeID")]
    public int? NoteTypeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayDate")]
    public DateTimeOffset? DisplayDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edited")]
    public DateTimeOffset? Edited { get; init; }

    /// <summary>
    /// List of companies that are associated to this note entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companies")]
    public IReadOnlyList<ActWebApiModelsCompaniesEmbeddedCompany>? Companies { get; init; }

    /// <summary>
    /// List of companies that are associated to this note entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contacts")]
    public IReadOnlyList<ActWebApiModelsContactsEmbeddedContact>? Contacts { get; init; }

    /// <summary>
    /// List a groups that are associated to this note entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groups")]
    public IReadOnlyList<ActWebApiModelsGroupsEmbeddedGroup>? Groups { get; init; }

    /// <summary>
    /// List a opportunities that are associated to this note entity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opportunities")]
    public IReadOnlyList<ActWebApiModelsOpportunitiesEmbeddedOpportunity>? Opportunities { get; init; }

    /// <summary>
    /// Gets the attachment referenced by this note.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachment")]
    public ActWebApiModelsAttachmentsAttachmentVariantEvjgva? Attachment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsNotesNote? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && RecordManager.ValueEquals(other.RecordManager)
            && RecordManagerId.ValueEquals(other.RecordManagerId)
            && CreateUserId.ValueEquals(other.CreateUserId)
            && IsPrivate.ValueEquals(other.IsPrivate)
            && NoteText.ValueEquals(other.NoteText)
            && NoteTypeId.ValueEquals(other.NoteTypeId)
            && DisplayDate.ValueEquals(other.DisplayDate)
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
        hash.AddValue(RecordManager);
        hash.AddValue(RecordManagerId);
        hash.AddValue(CreateUserId);
        hash.AddValue(IsPrivate);
        hash.AddValue(NoteText);
        hash.AddValue(NoteTypeId);
        hash.AddValue(DisplayDate);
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
