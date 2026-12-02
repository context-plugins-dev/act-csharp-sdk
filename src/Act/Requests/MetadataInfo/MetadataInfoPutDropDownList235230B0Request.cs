using System;
using System.Collections.Generic;
using Act.Models;

namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoPutDropDownList235230B0 operation.
/// </summary>
public sealed record MetadataInfoPutDropDownList235230B0Request
{
    /// <summary>
    /// The unique identifier (id) for a given drop-down list.
    /// </summary>
    public required string IdTemplate { get; init; }

    /// <summary>
    /// Gets the unique identifier of the PickList object.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// Gets or sets the name of the PickList.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Gets or sets the name of the PickList.
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// Indicates that the drop-down will allow editing.
    /// </summary>
    public bool? IsEditable { get; init; }

    /// <summary>
    /// Indicates that the drop-down will allow multiple item selection.
    /// </summary>
    public bool? IsAutoInsert { get; init; }

    /// <summary>
    /// Gets or sets the description of the PickList.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the creation date of the PickList object.
    /// </summary>
    public DateTimeOffset? Created { get; init; }

    /// <summary>
    /// Gets the edit date of the PickList object.
    /// </summary>
    public DateTimeOffset? Edited { get; init; }

    /// <summary>
    /// List of drop-down list items that are associated to this drop-down list.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>? Items { get; init; }
}
