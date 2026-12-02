using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersPost0F04839D operation.
/// </summary>
public sealed record UsersPost0F04839DRequest
{
    /// <summary>
    /// A unique login id
    /// </summary>
    public string? Username { get; init; }

    /// <summary>
    /// The password used to login
    /// </summary>
    public string? Password { get; init; }

    /// <summary>
    /// Represents the first name of a contact name.
    /// </summary>
    public string? FirstName { get; init; }

    /// <summary>
    /// Represents the middle name of a contact name.
    /// </summary>
    public string? MiddleName { get; init; }

    /// <summary>
    /// Represents the last name of a contact name.
    /// </summary>
    public string? LastName { get; init; }

    /// <summary>
    /// Represents the first name prefix of a contact name.
    /// </summary>
    public string? NamePrefix { get; init; }

    /// <summary>
    /// Represents the suffix of a contact name.
    /// </summary>
    public string? NameSuffix { get; init; }

    /// <summary>
    /// The first name, any middle names, and surname of a contact.  This may also include name prefixes and sufixes that are defined within Act!
    /// </summary>
    public string? FullName { get; init; }

    /// <summary>
    /// Represents the salutation of the contact name
    /// </summary>
    public string? Salutation { get; init; }

    public string? RoleName { get; init; }

    public StatusActWebApiUsersApi? Status { get; init; }

    public bool? MustChangePassword { get; init; }

    public bool? CanChangePassword { get; init; }

    public bool? PasswordExpires { get; init; }

    public IReadOnlyList<ActWebApiModelsUsersPermission>? Permissions { get; init; }
}
