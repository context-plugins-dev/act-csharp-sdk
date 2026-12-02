using Act.Models.Enums;

namespace Act.Requests.Tasks;

/// <summary>
/// The inputs of the TasksGetAssociatedTasksFromCompanyEb48D54F operation.
/// </summary>
public sealed record TasksGetAssociatedTasksFromCompanyEb48D54FRequest
{
    /// <summary>
    /// The unique identifier (id) for a given company that is associated with a task.
    /// </summary>
    public required string CompanyId { get; init; }

    /// <summary>
    /// Filtering based on associations: 0 = All associations, 1 = Company associations, 2 = Company contact associations.
    /// </summary>
    public ShowFor? ShowFor { get; init; }

    /// <summary>
    /// Specifics different formats that the API can convert the details ((RichText (Default), PlainText, and HyperText).
    /// </summary>
    public Format? Format { get; init; }
}
