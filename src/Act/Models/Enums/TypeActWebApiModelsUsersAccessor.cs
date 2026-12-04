using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// The type of accessor (User = 1 or Team = 2)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeActWebApiModelsUsersAccessor>))]
public sealed class TypeActWebApiModelsUsersAccessor : OpenStringEnum<TypeActWebApiModelsUsersAccessor>
{
    private TypeActWebApiModelsUsersAccessor(string value) : base(value)
    {
    }

    public static readonly TypeActWebApiModelsUsersAccessor Unknown = new("Unknown");

    public static readonly TypeActWebApiModelsUsersAccessor User = new("User");

    public static readonly TypeActWebApiModelsUsersAccessor Team = new("Team");

    public static readonly TypeActWebApiModelsUsersAccessor Resource = new("Resource");

    public TResult Match<TResult>(Func<TResult> onUnknown,
        Func<TResult> onUser,
        Func<TResult> onTeam,
        Func<TResult> onResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Unknown => onUnknown(),
            _ when this == User => onUser(),
            _ when this == Team => onTeam(),
            _ when this == Resource => onResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnknown, Action onUser, Action onTeam, Action onResource, Action<string> otherwise)
    {
        if (this == Unknown) onUnknown();
        else if (this == User) onUser();
        else if (this == Team) onTeam();
        else if (this == Resource) onResource();
        else otherwise(Value);
    }
}
