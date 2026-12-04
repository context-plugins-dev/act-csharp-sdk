using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Extensions;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// Create a new user account
/// </summary>
public record ActWebApiModelsUsersNewUser
{
    /// <summary>
    /// A unique login id
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    /// <summary>
    /// The password used to login
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("password")]
    public string? Password { get; init; }

    /// <summary>
    /// Represents the first name of a contact name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// Represents the middle name of a contact name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("middleName")]
    public string? MiddleName { get; init; }

    /// <summary>
    /// Represents the last name of a contact name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// Represents the first name prefix of a contact name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namePrefix")]
    public string? NamePrefix { get; init; }

    /// <summary>
    /// Represents the suffix of a contact name.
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
    /// Represents the salutation of the contact name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("salutation")]
    public string? Salutation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleName")]
    public string? RoleName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusActWebApiUsersApi? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mustChangePassword")]
    public bool? MustChangePassword { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canChangePassword")]
    public bool? CanChangePassword { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("passwordExpires")]
    public bool? PasswordExpires { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("permissions")]
    public IReadOnlyList<ActWebApiModelsUsersPermission>? Permissions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActWebApiModelsUsersNewUser? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Username.ValueEquals(other.Username)
            && Password.ValueEquals(other.Password)
            && FirstName.ValueEquals(other.FirstName)
            && MiddleName.ValueEquals(other.MiddleName)
            && LastName.ValueEquals(other.LastName)
            && NamePrefix.ValueEquals(other.NamePrefix)
            && NameSuffix.ValueEquals(other.NameSuffix)
            && FullName.ValueEquals(other.FullName)
            && Salutation.ValueEquals(other.Salutation)
            && RoleName.ValueEquals(other.RoleName)
            && Status.ValueEquals(other.Status)
            && MustChangePassword.ValueEquals(other.MustChangePassword)
            && CanChangePassword.ValueEquals(other.CanChangePassword)
            && PasswordExpires.ValueEquals(other.PasswordExpires)
            && Permissions.ValueEquals(other.Permissions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Username);
        hash.AddValue(Password);
        hash.AddValue(FirstName);
        hash.AddValue(MiddleName);
        hash.AddValue(LastName);
        hash.AddValue(NamePrefix);
        hash.AddValue(NameSuffix);
        hash.AddValue(FullName);
        hash.AddValue(Salutation);
        hash.AddValue(RoleName);
        hash.AddValue(Status);
        hash.AddValue(MustChangePassword);
        hash.AddValue(CanChangePassword);
        hash.AddValue(PasswordExpires);
        hash.AddValue(Permissions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
