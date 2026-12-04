using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Act.Core.Models;

namespace Act.Models;

/// <summary>
/// The database name must begin with a letter, consists only of letters, numbers, and underscore characters.
/// </summary>
public record ActWebApiModelsDatabaseNewDatabaseRequest
{
    /// <summary>
    /// Database name (no spaces, punctuation, and must begin with a letter)  Maximum length is 32 characters.
    /// </summary>
    [JsonPropertyName("databaseName")]
    [StringLength(32, MinimumLength = 0)]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The database administrator
    /// </summary>
    [JsonPropertyName("username")]
    public required string Username
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The database administrator's password.
    /// </summary>
    [JsonPropertyName("password")]
    public required string Password
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Database will be a shared
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shared")]
    public bool? Shared { get; init; }

    /// <summary>
    /// The currency format that will be used (default if not supplied).
    ///             api/multilanguage/currencies -- (DisplayText)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
