using System;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// Gets the attachment referenced by this history item.
/// </summary>
public record ActWebApiModelsAttachmentsAttachmentVariantCzfkdr
{
    /// <summary>
    /// Gets presentation name of the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; init; }

    /// <summary>
    /// Gets the extension of the Attachment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileExtension")]
    public string? FileExtension { get; init; }

    /// <summary>
    /// Gets a string representing the directory's full path.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileName")]
    public string? FileName { get; init; }

    /// <summary>
    /// Gets the size (bytes) of the attachments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileSize")]
    public long? FileSize { get; init; }

    /// <summary>
    /// Gets the displayable text representation of the attachment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileSizeDisplay")]
    public string? FileSizeDisplay { get; init; }

    /// <summary>
    /// Gets the registered system file type name of the attachment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileType")]
    public string? FileType { get; init; }

    /// <summary>
    /// Gets the last modified date of the attachment
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastModified")]
    public DateTimeOffset? LastModified { get; init; }

    /// <summary>
    /// Indicates whether the attachment is bound for the personal suppplemental files or the workgroup supplemental files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("personal")]
    public bool? Personal { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
