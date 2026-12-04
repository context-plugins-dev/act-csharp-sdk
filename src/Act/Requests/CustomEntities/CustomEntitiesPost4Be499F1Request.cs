using System.Collections.Generic;
using System.Text.Json;

namespace Act.Requests.CustomEntities;

/// <summary>
/// The inputs of the CustomEntitiesPost4Be499F1 operation.
/// </summary>
public sealed record CustomEntitiesPost4Be499F1Request
{
    /// <summary>
    /// The name of the custom entity.
    /// </summary>
    public required string EntityName { get; init; }

    /// <summary>
    /// The company definition.
    /// </summary>
    public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>> Body { get; init; }
}
