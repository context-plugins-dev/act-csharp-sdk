using System.Collections.Generic;
using System.Text.Json.Serialization;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

/// <summary>
/// Specifying the day of a recurrence.
/// </summary>
public record ActWebApiModelsActivitiesRecurDay
{
    /// <summary>
    /// An integer representation of the day of the week portion of a recurrence pattern.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dayAsInt")]
    public int? DayAsInt { get; init; }

    /// <summary>
    /// Representation of the day of the week portion of a recurrence pattern.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daysOfWeek")]
    public IReadOnlyList<DaysOfWeek>? DaysOfWeek { get; init; }

    /// <summary>
    /// Describing the TypedDay (Day, WeekDay or Weekend Day) for the recurrence pattern when DayType is "Typed".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("typedDay")]
    public TypedDay? TypedDay { get; init; }

    /// <summary>
    /// Describing the day-portion of the recurrence pattern.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dayType")]
    public DayType? DayType { get; init; }

    /// <summary>
    /// Describes recurrence in relative terms for certain recurrence patterns (i.e. First, Third, Last) .
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ordinal")]
    public Ordinal? Ordinal { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
