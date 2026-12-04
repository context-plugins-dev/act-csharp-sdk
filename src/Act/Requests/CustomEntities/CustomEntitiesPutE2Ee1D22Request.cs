using System.Collections.Generic;
using System.Text.Json;

namespace Act.Requests.CustomEntities;

/// <summary>
/// The inputs of the CustomEntitiesPutE2Ee1D22 operation.
/// </summary>
public sealed record CustomEntitiesPutE2Ee1D22Request
{
    /// <summary>
    /// The name of the custom entity.
    /// </summary>
    public required string EntityName { get; init; }

    /// <summary>
    /// The unique identifier (id) for a given custom entity.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The company definition.
    /// </summary>
    public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>> Body { get; init; }
}
