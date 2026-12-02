using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// Gets or sets the feature type of the feature.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeActWebApiUsersApi>))]
public sealed record TypeActWebApiUsersApi : OpenStringEnum<TypeActWebApiUsersApi>
{
    private TypeActWebApiUsersApi(string value) : base(value)
    {
    }

    public static readonly TypeActWebApiUsersApi CreateEdit = new("CreateEdit");

    public static readonly TypeActWebApiUsersApi DeleteMy = new("DeleteMy");

    public static readonly TypeActWebApiUsersApi DeleteOther = new("DeleteOther");

    public static readonly TypeActWebApiUsersApi ManagerOther = new("ManagerOther");

    public static readonly TypeActWebApiUsersApi Other = new("Other");

    public TResult Match<TResult>(Func<TResult> onCreateEdit,
        Func<TResult> onDeleteMy,
        Func<TResult> onDeleteOther,
        Func<TResult> onManagerOther,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateEdit => onCreateEdit(),
            _ when this == DeleteMy => onDeleteMy(),
            _ when this == DeleteOther => onDeleteOther(),
            _ when this == ManagerOther => onManagerOther(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateEdit,
        Action onDeleteMy,
        Action onDeleteOther,
        Action onManagerOther,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == CreateEdit) onCreateEdit();
        else if (this == DeleteMy) onDeleteMy();
        else if (this == DeleteOther) onDeleteOther();
        else if (this == ManagerOther) onManagerOther();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
