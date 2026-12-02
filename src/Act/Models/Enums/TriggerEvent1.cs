using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// The action that will trigger the webhook.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TriggerEvent1>))]
public sealed record TriggerEvent1 : OpenStringEnum<TriggerEvent1>
{
    private TriggerEvent1(string value) : base(value)
    {
    }

    public static readonly TriggerEvent1 Alarms = new("Alarms");

    public static readonly TriggerEvent1 Created = new("Created");

    public static readonly TriggerEvent1 Updated = new("Updated");

    public TResult Match<TResult>(Func<TResult> onAlarms,
        Func<TResult> onCreated,
        Func<TResult> onUpdated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Alarms => onAlarms(),
            _ when this == Created => onCreated(),
            _ when this == Updated => onUpdated(),
            _ => otherwise(Value)
        };

    public void Match(Action onAlarms, Action onCreated, Action onUpdated, Action<string> otherwise)
    {
        if (this == Alarms) onAlarms();
        else if (this == Created) onCreated();
        else if (this == Updated) onUpdated();
        else otherwise(Value);
    }
}
