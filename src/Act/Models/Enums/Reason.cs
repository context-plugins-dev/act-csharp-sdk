using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// The reason for the lock.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed record Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason General = new("General");

    public static readonly Reason Restore = new("Restore");

    public static readonly Reason SchemaChanges = new("SchemaChanges");

    public TResult Match<TResult>(Func<TResult> onGeneral,
        Func<TResult> onRestore,
        Func<TResult> onSchemaChanges,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == General => onGeneral(),
            _ when this == Restore => onRestore(),
            _ when this == SchemaChanges => onSchemaChanges(),
            _ => otherwise(Value)
        };

    public void Match(Action onGeneral, Action onRestore, Action onSchemaChanges, Action<string> otherwise)
    {
        if (this == General) onGeneral();
        else if (this == Restore) onRestore();
        else if (this == SchemaChanges) onSchemaChanges();
        else otherwise(Value);
    }
}
