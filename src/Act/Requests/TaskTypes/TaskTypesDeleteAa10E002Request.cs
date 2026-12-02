namespace Act.Requests.TaskTypes;

/// <summary>
/// The inputs of the TaskTypesDeleteAa10E002 operation.
/// </summary>
public sealed record TaskTypesDeleteAa10E002Request
{
    /// <summary>
    /// The unique identifier (id) for a given custom task type.
    /// </summary>
    public required int Id { get; init; }
}
