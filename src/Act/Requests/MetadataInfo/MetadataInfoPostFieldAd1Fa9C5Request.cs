using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoPostFieldAd1Fa9C5 operation.
/// </summary>
public sealed record MetadataInfoPostFieldAd1Fa9C5Request
{
    /// <summary>
    /// Specifies the core mutable record types within the ACT! application (Company, Contact, Group, Opportunity, Product or any custom entity name).
    /// </summary>
    public required string RecordType { get; init; }

    /// <summary>
    /// The database column alias or display name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The Act! field data type.
    /// </summary>
    public required TypeYesNo Type { get; init; }

    /// <summary>
    /// The size of the data type
    /// </summary>
    public int? Length { get; init; }

    /// <summary>
    /// Precision is the number of digits in a number
    /// </summary>
    public int? Precision { get; init; }

    /// <summary>
    /// Scale is the number of digits to the right of the decimal point in a number
    /// </summary>
    public int? Scale { get; init; }

    /// <summary>
    /// The default value of the field if nothing is provided.
    /// </summary>
    public string? DefaultValue { get; init; }

    /// <summary>
    /// Defines a specific format for this field.
    /// </summary>
    public string? FieldFormat { get; init; }

    /// <summary>
    /// Primary fields are copied when duplicating the record.
    /// </summary>
    public bool? IsPrimary { get; init; }

    /// <summary>
    /// Indicates that this field will be a required field or not
    /// </summary>
    public bool? IsAllowBlank { get; init; }

    /// <summary>
    /// Indicates that this field will track changes
    /// </summary>
    public bool? IsTracked { get; init; }

    /// <summary>
    /// Sets up a change event trigger.
    /// </summary>
    public string? ChangeEvent { get; init; }

    /// <summary>
    /// Sets up a change event trigger.
    /// </summary>
    public string? EnterEvent { get; init; }

    /// <summary>
    /// Sets up a change event trigger.
    /// </summary>
    public string? LeaveEvent { get; init; }

    /// <summary>
    /// Provides a drop-down list of the items avaiable for this column
    /// </summary>
    public ActWebApiModelsMetaDataSchemaAssignPicklistVariantAtrbdf? Picklist { get; init; }

    /// <summary>
    /// Calculated Field
    /// </summary>
    public ActWebApiModelsMetaDataSchemaFieldBehaviorVariantQglvkw? Calculated { get; init; }
}
