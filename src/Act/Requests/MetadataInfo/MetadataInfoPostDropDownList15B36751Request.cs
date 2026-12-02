using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoPostDropDownList15B36751 operation.
/// </summary>
public sealed record MetadataInfoPostDropDownList15B36751Request
{
    /// <summary>
    /// Gets or sets the name of the PickList.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The picklist data type.
    /// </summary>
    public required TypeActWebApiMetadataInfoApi Type { get; init; }

    /// <summary>
    /// Gets or sets the description of the PickList.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Defines if the picklist is editable.
    /// </summary>
    public bool? IsEditable { get; init; }

    /// <summary>
    /// Defines if the picklist can create new items.
    /// </summary>
    public bool? IsAutoInsert { get; init; }

    /// <summary>
    /// Picklist Items
    /// </summary>
    public IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>? Items { get; init; }
}
