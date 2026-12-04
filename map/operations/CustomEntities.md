<!-- Generated file — do not edit; regenerated with the SDK. -->

# CustomEntities — operations

Accessor: `client.CustomEntities` · Source: `src/Act/Api/CustomEntities.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CustomEntitiesDeleteB426Ab4B

- **Signature**: `CustomEntitiesDeleteB426Ab4B(CustomEntitiesDeleteB426Ab4BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityName`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CustomEntitiesDeleteB426Ab4BError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomEntitiesDeleteB426Ab4BRequest` | `src/Act/Requests/CustomEntities/CustomEntitiesDeleteB426Ab4BRequest.cs` |
| `CustomEntitiesDeleteB426Ab4BError` | `src/Act/Errors/CustomEntitiesDeleteB426Ab4BError.cs` |

### CustomEntitiesGet534E3316

- **Signature**: `CustomEntitiesGet534E3316(CustomEntitiesGet534E3316Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityName`
- **Returns**: `IReadOnlyList<ActWebApiModelsCustomEntity>`
- **Error**: `ApiException<CustomEntitiesGet534E3316Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomEntitiesGet534E3316Request` | `src/Act/Requests/CustomEntities/CustomEntitiesGet534E3316Request.cs` |
| `ActWebApiModelsCustomEntity` | `src/Act/Models/ActWebApiModelsCustomEntity.cs` |
| `CustomEntitiesGet534E3316Error` | `src/Act/Errors/CustomEntitiesGet534E3316Error.cs` |

### CustomEntitiesGetE50407Cc

- **Signature**: `CustomEntitiesGetE50407Cc(CustomEntitiesGetE50407CcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityName`, `Id`
- **Returns**: `ActWebApiModelsCustomEntity`
- **Error**: `ApiException<CustomEntitiesGetE50407CcError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomEntitiesGetE50407CcRequest` | `src/Act/Requests/CustomEntities/CustomEntitiesGetE50407CcRequest.cs` |
| `ActWebApiModelsCustomEntity` | `src/Act/Models/ActWebApiModelsCustomEntity.cs` |
| `CustomEntitiesGetE50407CcError` | `src/Act/Errors/CustomEntitiesGetE50407CcError.cs` |

### CustomEntitiesPost4Be499F1

- **Signature**: `CustomEntitiesPost4Be499F1(CustomEntitiesPost4Be499F1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityName`, `Body`
- **Returns**: `ActWebApiModelsCustomEntity`
- **Error**: `ApiException<CustomEntitiesPost4Be499F1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomEntitiesPost4Be499F1Request` | `src/Act/Requests/CustomEntities/CustomEntitiesPost4Be499F1Request.cs` |
| `ActWebApiModelsCustomEntity` | `src/Act/Models/ActWebApiModelsCustomEntity.cs` |
| `CustomEntitiesPost4Be499F1Error` | `src/Act/Errors/CustomEntitiesPost4Be499F1Error.cs` |

### CustomEntitiesPutE2Ee1D22

- **Signature**: `CustomEntitiesPutE2Ee1D22(CustomEntitiesPutE2Ee1D22Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityName`, `Id`, `Body`
- **Returns**: `ActWebApiModelsCustomEntity`
- **Error**: `ApiException<CustomEntitiesPutE2Ee1D22Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CustomEntitiesPutE2Ee1D22Request` | `src/Act/Requests/CustomEntities/CustomEntitiesPutE2Ee1D22Request.cs` |
| `ActWebApiModelsCustomEntity` | `src/Act/Models/ActWebApiModelsCustomEntity.cs` |
| `CustomEntitiesPutE2Ee1D22Error` | `src/Act/Errors/CustomEntitiesPutE2Ee1D22Error.cs` |

