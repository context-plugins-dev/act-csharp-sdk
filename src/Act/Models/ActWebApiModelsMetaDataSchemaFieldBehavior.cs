using System.Text.Json.Serialization;
using Act.Core.Models;
using Act.Models.Enums;

namespace Act.Models;

public record ActWebApiModelsMetaDataSchemaFieldBehavior
{
    /// <summary>
    /// The datatype of the fields being used in the calculated field (Currency, Decimal, Number).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldType")]
    public FieldType? FieldType { get; init; }

    /// <summary>
    /// Comma delimited list of the entity column names being used in the  formula.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public string? Fields { get; init; }

    /// <summary>
    /// Specify formats or rules for entering data in the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formula")]
    public string? Formula { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
