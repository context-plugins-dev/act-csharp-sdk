<!-- Generated file — do not edit; regenerated with the SDK. -->

# Cors — operations

Accessor: `client.Cors` · Source: `src/Act/Api/Cors.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CorsDeleteAllowedCorsOriginC0A842D5

- **Signature**: `CorsDeleteAllowedCorsOriginC0A842D5(CorsDeleteAllowedCorsOriginC0A842D5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CorsDeleteAllowedCorsOriginC0A842D5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CorsDeleteAllowedCorsOriginC0A842D5Request` | `src/Act/Requests/Cors/CorsDeleteAllowedCorsOriginC0A842D5Request.cs` |
| `CorsDeleteAllowedCorsOriginC0A842D5Error` | `src/Act/Errors/CorsDeleteAllowedCorsOriginC0A842D5Error.cs` |

### CorsGetAllowedCors656A6Dca

- **Signature**: `CorsGetAllowedCors656A6Dca(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `string`
- **Error**: `ApiException<CorsGetAllowedCors656A6DcaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CorsGetAllowedCors656A6DcaError` | `src/Act/Errors/CorsGetAllowedCors656A6DcaError.cs` |

### CorsGetAllowedCors949584D1

- **Signature**: `CorsGetAllowedCors949584D1(CorsGetAllowedCors949584D1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Error**: `ApiException<CorsGetAllowedCors949584D1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CorsGetAllowedCors949584D1Request` | `src/Act/Requests/Cors/CorsGetAllowedCors949584D1Request.cs` |
| `CorsGetAllowedCors949584D1Error` | `src/Act/Errors/CorsGetAllowedCors949584D1Error.cs` |

### CorsPutAllowedCorsOriginFd355C2F

- **Signature**: `CorsPutAllowedCorsOriginFd355C2F(CorsPutAllowedCorsOriginFd355C2FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `string`
- **Error**: `ApiException<CorsPutAllowedCorsOriginFd355C2FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CorsPutAllowedCorsOriginFd355C2FRequest` | `src/Act/Requests/Cors/CorsPutAllowedCorsOriginFd355C2FRequest.cs` |
| `CorsPutAllowedCorsOriginFd355C2FError` | `src/Act/Errors/CorsPutAllowedCorsOriginFd355C2FError.cs` |

