using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Import;

/// <summary>
/// The inputs of the ImportPostImportFf1F73F5 operation.
/// </summary>
public sealed record ImportPostImportFf1F73F5Request
{
    public IReadOnlyList<ActWebApiModelsImportResolvedMapping>? Mappings { get; init; }

    public bool? HasHeaders { get; init; }

    public string? ContentType { get; init; }

    public EntityType? EntityType { get; init; }

    public string? TempFilePath { get; init; }
}
