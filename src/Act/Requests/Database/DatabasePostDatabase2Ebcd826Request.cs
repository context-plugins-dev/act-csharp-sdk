using System.ComponentModel.DataAnnotations;

namespace Act.Requests.Database;

/// <summary>
/// The inputs of the DatabasePostDatabase2Ebcd826 operation.
/// </summary>
public sealed record DatabasePostDatabase2Ebcd826Request
{
    /// <summary>
    /// Database name (no spaces, punctuation, and must begin with a letter)  Maximum length is 32 characters.
    /// </summary>
    [StringLength(32, MinimumLength = 0)]
    public required string DatabaseName { get; init; }

    /// <summary>
    /// The database administrator
    /// </summary>
    public required string Username { get; init; }

    /// <summary>
    /// The database administrator's password.
    /// </summary>
    public required string Password { get; init; }

    /// <summary>
    /// Database will be a shared
    /// </summary>
    public bool? Shared { get; init; }

    /// <summary>
    /// The currency format that will be used (default if not supplied).
    ///             api/multilanguage/currencies -- (DisplayText)
    /// </summary>
    public string? Currency { get; init; }
}
