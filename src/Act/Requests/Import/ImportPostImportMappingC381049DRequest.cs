using System.Collections.Generic;
using Act.Models.Enums;

namespace Act.Requests.Import;

/// <summary>
/// The inputs of the ImportPostImportMappingC381049D operation.
/// </summary>
public sealed record ImportPostImportMappingC381049DRequest
{
    /// <summary>
    /// Type of entity (Contact, Company ectc.).
    /// </summary>
    public required EntityType EntityType { get; init; }

    /// <summary>
    /// Array of headers to map with fields
    /// </summary>
    public IReadOnlyList<string>? Headers { get; init; }
}
