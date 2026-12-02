using System;
using System.Collections.Generic;

namespace Act.Requests.MarketingAutomations;

/// <summary>
/// The inputs of the MarketingAutomationsPostEmail60Dbc5D7 operation.
/// </summary>
public sealed record MarketingAutomationsPostEmail60Dbc5D7Request
{
    /// <summary>
    /// The unique identifier (id) for this email.
    /// </summary>
    public required string EmailId { get; init; }

    /// <summary>
    /// The unique identifier (id) for this campaign.
    /// </summary>
    public required string CampaignId { get; init; }

    /// <summary>
    /// The friendly name of the campaign.
    /// </summary>
    public required string CampaignName { get; init; }

    /// <summary>
    /// Unique identifier.
    /// </summary>
    public string? Id { get; init; }

    public IReadOnlyList<string>? Contacts { get; init; }

    public string? ReceiverEmail { get; init; }

    public string? SenderEmail { get; init; }

    public DateTimeOffset? SendDate { get; init; }

    public string? Subject { get; init; }

    public string? Url { get; init; }

    public string? JumpUrl { get; init; }

    public bool? Clicks { get; init; }

    public DateTimeOffset? ClickDate { get; init; }

    public bool? Opens { get; init; }

    public DateTimeOffset? OpenDate { get; init; }

    /// <summary>
    /// When an email message cannot be delivered to an email address
    /// </summary>
    public bool? Bounced { get; init; }

    /// <summary>
    /// Cancel from an electronic mailing list.
    /// </summary>
    public bool? Unsubscribed { get; init; }

    /// <summary>
    /// A statement that a situation is unsatisfactory or unacceptable
    /// </summary>
    public bool? Complained { get; init; }

    public bool? IsPrivate { get; init; }
}
