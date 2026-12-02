namespace Act.Requests.TaskTypes;

/// <summary>
/// The inputs of the TaskTypesGetById82B0E217 operation.
/// </summary>
public sealed record TaskTypesGetById82B0E217Request
{
    /// <summary>
    /// The unique identifier (id) for a given task type.
    /// </summary>
    public required int Id { get; init; }
}
