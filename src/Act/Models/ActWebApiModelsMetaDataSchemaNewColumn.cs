using System;
using System.Text.Json.Serialization;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

public record ActWebApiModelsMetaDataSchemaNewColumn
{
    /// <summary>
    /// The database column alias or display name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Act! field data type.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeYesNo Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size of the data type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("length")]
    public int? Length { get; init; }

    /// <summary>
    /// Precision is the number of digits in a number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("precision")]
    public int? Precision { get; init; }

    /// <summary>
    /// Scale is the number of digits to the right of the decimal point in a number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scale")]
    public int? Scale { get; init; }

    /// <summary>
    /// The default value of the field if nothing is provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultValue")]
    public string? DefaultValue { get; init; }

    /// <summary>
    /// Defines a specific format for this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldFormat")]
    public string? FieldFormat { get; init; }

    /// <summary>
    /// Primary fields are copied when duplicating the record.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrimary")]
    public bool? IsPrimary { get; init; }

    /// <summary>
    /// Indicates that this field will be a required field or not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isAllowBlank")]
    public bool? IsAllowBlank { get; init; }

    /// <summary>
    /// Indicates that this field will track changes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isTracked")]
    public bool? IsTracked { get; init; }

    /// <summary>
    /// Sets up a change event trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("changeEvent")]
    public string? ChangeEvent { get; init; }

    /// <summary>
    /// Sets up a change event trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enterEvent")]
    public string? EnterEvent { get; init; }

    /// <summary>
    /// Sets up a change event trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("leaveEvent")]
    public string? LeaveEvent { get; init; }

    /// <summary>
    /// Provides a drop-down list of the items avaiable for this column
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("picklist")]
    public ActWebApiModelsMetaDataSchemaAssignPicklistVariantAtrbdf? Picklist { get; init; }

    /// <summary>
    /// Calculated Field
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("calculated")]
    public ActWebApiModelsMetaDataSchemaFieldBehaviorVariantQglvkw? Calculated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
