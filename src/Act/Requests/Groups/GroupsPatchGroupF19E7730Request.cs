using System;
using System.Collections.Generic;
using System.Text.Json;
using Act.Models;

namespace Act.Requests.Groups;

/// <summary>
/// The inputs of the GroupsPatchGroupF19E7730 operation.
/// </summary>
public sealed record GroupsPatchGroupF19E7730Request
{
    /// <summary>
    /// The unique identifier (id) for a given group.
    /// </summary>
    public required string GroupId { get; init; }

    /// <summary>
    /// The unique identifier (id) for a group.
    /// </summary>
    public string? Id { get; init; }

    /// <summary>
    /// The name of the group.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// A brief written respresentation of a group.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Get the total number of contacts within the group.
    ///             Contacts is nullable and hide it if the value is null
    /// </summary>
    public int? Contacts { get; init; }

    /// <summary>
    /// The group's parent entity.
    /// </summary>
    public string? ParentId { get; init; }

    /// <summary>
    /// This readonly property indicates that this group has sub groups.
    /// </summary>
    public bool? HasSubgroups { get; init; }

    /// <summary>
    /// The level this group appears in its hierarchy.
    /// </summary>
    public int? HierarchyLevel { get; init; }

    /// <summary>
    /// Indicates elevated security that only the creator/owner has access to this company.
    /// </summary>
    public bool? IsPrivate { get; init; }

    /// <summary>
    /// Access Levels
    /// </summary>
    public string? Acl { get; init; }

    /// <summary>
    /// This readonly property displays the date that the opportunity was imported into the system.
    /// </summary>
    public DateTimeOffset? ImportDate { get; init; }

    /// <summary>
    /// The group address.
    /// </summary>
    public ActWebApiModelsAddressVariantQsmirv? Address { get; init; }

    /// <summary>
    /// The record manager.
    /// </summary>
    public string? RecordManagerId { get; init; }

    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? CustomFields { get; init; }

    public DateTimeOffset? Created { get; init; }

    public DateTimeOffset? Edited { get; init; }

    public string? EditedBy { get; init; }

    public string? RecordManager { get; init; }
}
