using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// AMA Emails
/// </summary>
public record ActWebApiModelsMarketingAutomationMarketingAutomationEmail
{
    /// <summary>
    /// Unique identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The unique identifier (id) for this email.
    /// </summary>
    [JsonPropertyName("emailId")]
    public required string EmailId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier (id) for this campaign.
    /// </summary>
    [JsonPropertyName("campaignId")]
    public required string CampaignId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The friendly name of the campaign.
    /// </summary>
    [JsonPropertyName("campaignName")]
    public required string CampaignName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contacts")]
    public IReadOnlyList<string>? Contacts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("receiverEmail")]
    public string? ReceiverEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("senderEmail")]
    public string? SenderEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sendDate")]
    public DateTimeOffset? SendDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subject")]
    public string? Subject { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jumpUrl")]
    public string? JumpUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clicks")]
    public bool? Clicks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clickDate")]
    public DateTimeOffset? ClickDate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opens")]
    public bool? Opens { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("openDate")]
    public DateTimeOffset? OpenDate { get; init; }

    /// <summary>
    /// When an email message cannot be delivered to an email address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bounced")]
    public bool? Bounced { get; init; }

    /// <summary>
    /// Cancel from an electronic mailing list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unsubscribed")]
    public bool? Unsubscribed { get; init; }

    /// <summary>
    /// A statement that a situation is unsatisfactory or unacceptable
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("complained")]
    public bool? Complained { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrivate")]
    public bool? IsPrivate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsMarketingAutomationMarketingAutomationEmail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && EmailId.ValueEquals(other.EmailId)
            && CampaignId.ValueEquals(other.CampaignId)
            && CampaignName.ValueEquals(other.CampaignName)
            && Contacts.ValueEquals(other.Contacts)
            && ReceiverEmail.ValueEquals(other.ReceiverEmail)
            && SenderEmail.ValueEquals(other.SenderEmail)
            && SendDate.ValueEquals(other.SendDate)
            && Subject.ValueEquals(other.Subject)
            && Url.ValueEquals(other.Url)
            && JumpUrl.ValueEquals(other.JumpUrl)
            && Clicks.ValueEquals(other.Clicks)
            && ClickDate.ValueEquals(other.ClickDate)
            && Opens.ValueEquals(other.Opens)
            && OpenDate.ValueEquals(other.OpenDate)
            && Bounced.ValueEquals(other.Bounced)
            && Unsubscribed.ValueEquals(other.Unsubscribed)
            && Complained.ValueEquals(other.Complained)
            && IsPrivate.ValueEquals(other.IsPrivate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(EmailId);
        hash.AddValue(CampaignId);
        hash.AddValue(CampaignName);
        hash.AddValue(Contacts);
        hash.AddValue(ReceiverEmail);
        hash.AddValue(SenderEmail);
        hash.AddValue(SendDate);
        hash.AddValue(Subject);
        hash.AddValue(Url);
        hash.AddValue(JumpUrl);
        hash.AddValue(Clicks);
        hash.AddValue(ClickDate);
        hash.AddValue(Opens);
        hash.AddValue(OpenDate);
        hash.AddValue(Bounced);
        hash.AddValue(Unsubscribed);
        hash.AddValue(Complained);
        hash.AddValue(IsPrivate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
