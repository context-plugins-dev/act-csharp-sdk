using System;
using System.Text.Json.Serialization;
using Act.Core.Enum;

namespace Act.Models.Enums;

/// <summary>
/// WebhookRequest action on the monitored table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TriggerEvent>))]
public sealed record TriggerEvent : OpenStringEnum<TriggerEvent>
{
    private TriggerEvent(string value) : base(value)
    {
    }

    public static readonly TriggerEvent Alarms = new("Alarms");

    public static readonly TriggerEvent Created = new("Created");

    public static readonly TriggerEvent Updated = new("Updated");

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
