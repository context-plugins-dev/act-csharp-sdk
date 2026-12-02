namespace Act.Requests.Cors;

/// <summary>
/// The inputs of the CorsPutAllowedCorsOriginFd355C2F operation.
/// </summary>
public sealed record CorsPutAllowedCorsOriginFd355C2FRequest
{
    /// <summary>
    /// The cors domain entry. sample( http://mydomain:8080)
    /// </summary>
    public required string Id { get; init; }
}
