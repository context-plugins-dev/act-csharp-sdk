using System;
using Act.Models;

namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoPutFieldE8Fc57Ab operation.
/// </summary>
public sealed record MetadataInfoPutFieldE8Fc57AbRequest
{
    /// <summary>
    /// The unique identifier (id) for a given field.
    /// </summary>
    public required string IdTemplate { get; init; }

    public required string RecordTypeTemplate { get; init; }

    public string? Id { get; init; }

    public string? Name { get; init; }

    public string? ColumnName { get; init; }

    public string? RecordType { get; init; }

    public string? AliasName { get; init; }

    public string? ColumnType { get; init; }

    public string? DisplayName { get; init; }

    public string? TableName { get; init; }

    public string? Type { get; init; }

    public string? DataType { get; init; }

    public string? VirtualId { get; init; }

    public string? VirtualType { get; init; }

    public string? VirtualObject { get; init; }

    public string? VirtualField { get; init; }

    public int? Length { get; init; }

    public int? MinimumLength { get; init; }

    public int? Precision { get; init; }

    public int? Scale { get; init; }

    public string? MinValue { get; init; }

    public string? MaxValue { get; init; }

    public string? DefaultValue { get; init; }

    public string? FieldFormat { get; init; }

    /// <summary>
    /// Gets the database calculated field expression for the column.
    /// </summary>
    public string? Formula { get; init; }

    /// <summary>
    /// Gets the database calculated field expression for the column.
    /// </summary>
    public string? CalcDisplay { get; init; }

    public bool? IsAllowBlank { get; init; }

    public bool? IsCustom { get; init; }

    public bool? IsDefinedField { get; init; }

    public bool? IsDisplayed { get; init; }

    public bool? IsNullable { get; init; }

    public bool? IsPrimary { get; init; }

    public bool? IsProtected { get; init; }

    /// <summary>
    /// Indicates this field to be readonly
    /// </summary>
    public bool? IsReadOnly { get; init; }

    public bool? IsTracked { get; init; }

    public bool? IsVirtual { get; init; }

    public DateTimeOffset? CreateDate { get; init; }

    public DateTimeOffset? EditDate { get; init; }

    public string? ChangeEvent { get; init; }

    public string? EnterEvent { get; init; }

    public string? LeaveEvent { get; init; }

    public ActWebApiModelsMetaDataSchemaPickListInfo? Picklist { get; init; }
}
