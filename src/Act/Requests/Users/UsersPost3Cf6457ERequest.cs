using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Users;

/// <summary>
/// The inputs of the UsersPost3Cf6457E operation.
/// </summary>
public sealed record UsersPost3Cf6457ERequest
{
    /// <summary>
    /// The unique identifier (id) for the contact.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// A unique login id
    /// </summary>
    public string? Username { get; init; }

    /// <summary>
    /// The password used to login
    /// </summary>
    public string? Password { get; init; }

    public string? RoleName { get; init; }

    public StatusActWebApiUsersApi? Status { get; init; }

    public bool? MustChangePassword { get; init; }

    public bool? CanChangePassword { get; init; }

    public bool? PasswordExpires { get; init; }

    public IReadOnlyList<ActWebApiModelsUsersPermission>? Permissions { get; init; }
}
