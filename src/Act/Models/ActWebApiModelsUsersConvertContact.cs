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
public record ActWebApiModelsUsersConvertContact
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

    public virtual bool Equals(ActWebApiModelsUsersConvertContact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Username.ValueEquals(other.Username)
            && Password.ValueEquals(other.Password)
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
