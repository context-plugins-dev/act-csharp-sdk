using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Act.Requests.MetadataInfo;

/// <summary>
/// The inputs of the MetadataInfoPostTable6Abdbd3A operation.
/// </summary>
public sealed record MetadataInfoPostTable6Abdbd3ARequest
{
    /// <summary>
    /// The technical name of the custom table. Becomes the physical table CUST_&amp;lt;NAME&amp;gt; and primary key &amp;lt;NAME&amp;gt;ID
    ///             (normalized to upper case). Letters, digits, and underscores only; must begin with a letter or underscore.
    ///             Maximum 27 characters (the framework prepends a 5-character "CUST_" prefix).
    /// </summary>
    [StringLength(27, MinimumLength = 0)]
    [RegularExpression("^[A-Za-z_][A-Za-z0-9_]*$")]
    public required string Name { get; init; }

    /// <summary>
    /// The user-facing display name of the custom table (the APC tab label). Stored verbatim. Maximum 32 characters.
    /// </summary>
    [StringLength(32, MinimumLength = 0)]
    [RegularExpression("^.*\\S.*$")]
    public required string DisplayName { get; init; }

    /// <summary>
    /// An optional description of the custom table. Maximum 128 characters.
    /// </summary>
    [StringLength(128, MinimumLength = 0)]
    public string? Description { get; init; }

    /// <summary>
    /// Indicates whether the custom table is visible in the Define Fields UI.
    /// </summary>
    public bool? IsDefineField { get; init; }

    /// <summary>
    /// Optional parent entities to link this custom table to: Contacts, Groups, Companies, Opportunities.
    ///             When empty, a standalone top-level custom table is created; otherwise a sub-entity is created with a
    ///             many-to-many junction table to each named parent.
    /// </summary>
    public IReadOnlyList<string>? ParentEntities { get; init; }
}
