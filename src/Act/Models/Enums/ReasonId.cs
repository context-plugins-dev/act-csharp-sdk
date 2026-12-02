using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// An identifier for the reason of the lock being applied.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReasonId>))]
public sealed record ReasonId : OpenStringEnum<ReasonId>
{
    private ReasonId(string value) : base(value)
    {
    }

    public static readonly ReasonId General = new("General");

    public static readonly ReasonId Restore = new("Restore");

    public static readonly ReasonId Delete = new("Delete");

    public static readonly ReasonId Repair = new("Repair");

    public static readonly ReasonId SchemaChanges = new("SchemaChanges");

    public static readonly ReasonId TierUpgrade = new("TierUpgrade");

    public static readonly ReasonId SchemaUpdate = new("SchemaUpdate");

    public static readonly ReasonId MoveDatabase = new("MoveDatabase");

    public TResult Match<TResult>(Func<TResult> onGeneral,
        Func<TResult> onRestore,
        Func<TResult> onDelete,
        Func<TResult> onRepair,
        Func<TResult> onSchemaChanges,
        Func<TResult> onTierUpgrade,
        Func<TResult> onSchemaUpdate,
        Func<TResult> onMoveDatabase,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == General => onGeneral(),
            _ when this == Restore => onRestore(),
            _ when this == Delete => onDelete(),
            _ when this == Repair => onRepair(),
            _ when this == SchemaChanges => onSchemaChanges(),
            _ when this == TierUpgrade => onTierUpgrade(),
            _ when this == SchemaUpdate => onSchemaUpdate(),
            _ when this == MoveDatabase => onMoveDatabase(),
            _ => otherwise(Value)
        };

    public void Match(Action onGeneral,
        Action onRestore,
        Action onDelete,
        Action onRepair,
        Action onSchemaChanges,
        Action onTierUpgrade,
        Action onSchemaUpdate,
        Action onMoveDatabase,
        Action<string> otherwise)
    {
        if (this == General) onGeneral();
        else if (this == Restore) onRestore();
        else if (this == Delete) onDelete();
        else if (this == Repair) onRepair();
        else if (this == SchemaChanges) onSchemaChanges();
        else if (this == TierUpgrade) onTierUpgrade();
        else if (this == SchemaUpdate) onSchemaUpdate();
        else if (this == MoveDatabase) onMoveDatabase();
        else otherwise(Value);
    }
}
