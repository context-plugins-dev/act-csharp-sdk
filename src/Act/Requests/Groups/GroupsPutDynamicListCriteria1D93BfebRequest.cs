using System.Collections.Generic;
using Act.Models;

namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsPutDynamicListCriteria1D93Bfeb operation.
/// </summary>
public sealed record GroupsPutDynamicListCriteria1D93BfebRequest
{
    /// <summary>
    /// The unique identifier (id) for a given list.
    /// </summary>
    public required string ListId { get; init; }

    /// <summary>
    /// Optional date format string for parsing date criteria values (e.g., "dd/MM/yyyy" or "MM/dd/yyyy"). If not provided, defaults to dd/MM/yyyy.
    /// </summary>
    public string? DateFormat { get; init; }

    /// <summary>
    /// The criteria used to build the dynamic list.
    /// </summary>
    public required IReadOnlyList<ActWebApiModelsListsCriteria> Body { get; init; }
}
