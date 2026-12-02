using System.Collections.Generic;
using Act.Models;
using Act.Models.Enums;

namespace Act.Requests.Companies;

/// <summary>
/// The inputs of the CompaniesPutCompanyAccessorsF48F95Ca operation.
/// </summary>
public sealed record CompaniesPutCompanyAccessorsF48F95CaRequest
{
    /// <summary>
    /// The unique identifier (id) for a given company.
    /// </summary>
    public required string CompanyId { get; init; }

    /// <summary>
    /// Defines the entity's access level.
    /// </summary>
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// The accessors that have been selected for limited access.
    /// </summary>
    public IReadOnlyList<ActWebApiModelsUsersAccessor>? Accessors { get; init; }
}
