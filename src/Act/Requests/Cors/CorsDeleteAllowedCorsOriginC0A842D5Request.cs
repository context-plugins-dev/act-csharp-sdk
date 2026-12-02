namespace Act.Requests.Cors;

/// <summary>
/// The inputs of the CorsDeleteAllowedCorsOriginC0A842D5 operation.
/// </summary>
public sealed record CorsDeleteAllowedCorsOriginC0A842D5Request
{
    /// <summary>
    /// The cors domain entry. sample( http://mydomain:8080)
    /// </summary>
    public required string Id { get; init; }
}
