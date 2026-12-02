using Act.Models.Enums;

namespace Act.Requests.Database;

/// <summary>
/// The inputs of the DatabasePostLock59B1C239 operation.
/// </summary>
public sealed record DatabasePostLock59B1C239Request
{
    /// <summary>
    /// A brief description for the database lock.
    /// </summary>
    public string? Comments { get; init; }

    /// <summary>
    /// The number of minutes to delay before a lock is placed on the database.
    /// </summary>
    public int? DelayUntilLock { get; init; }

    /// <summary>
    /// The reason for the lock.
    /// </summary>
    public Reason? Reason { get; init; }
}
