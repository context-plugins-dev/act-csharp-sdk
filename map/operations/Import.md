<!-- Generated file — do not edit; regenerated with the SDK. -->

# Import — operations

Accessor: `client.Import` · Source: `src/Act/Api/Import.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ImportGetImportResult0Bf82A0A

- **Signature**: `ImportGetImportResult0Bf82A0A(ImportGetImportResult0Bf82A0ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsImportImportResult`
- **Error**: `ApiException<ImportGetImportResult0Bf82A0AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportGetImportResult0Bf82A0ARequest` | `src/Act/Requests/Import/ImportGetImportResult0Bf82A0ARequest.cs` |
| `ActWebApiModelsImportImportResult` | `src/Act/Models/ActWebApiModelsImportImportResult.cs` |
| `ImportGetImportResult0Bf82A0AError` | `src/Act/Errors/ImportGetImportResult0Bf82A0AError.cs` |

### ImportPostImportFf1F73F5

- **Signature**: `ImportPostImportFf1F73F5(ImportPostImportFf1F73F5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsImportGenerateImport`
- **Error**: `ApiException<ImportPostImportFf1F73F5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportPostImportFf1F73F5Request` | `src/Act/Requests/Import/ImportPostImportFf1F73F5Request.cs` |
| `ActWebApiModelsImportResolvedMapping` | `src/Act/Models/ActWebApiModelsImportResolvedMapping.cs` |
| `EntityType` | `src/Act/Models/Enums/EntityType.cs` |
| `ActWebApiModelsImportGenerateImport` | `src/Act/Models/ActWebApiModelsImportGenerateImport.cs` |
| `ImportPostImportFf1F73F5Error` | `src/Act/Errors/ImportPostImportFf1F73F5Error.cs` |

### ImportPostImportMappingC381049D

- **Signature**: `ImportPostImportMappingC381049D(ImportPostImportMappingC381049DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityType`
- **Returns**: `ActWebApiModelsImportMappingData`
- **Error**: `ApiException<ImportPostImportMappingC381049DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportPostImportMappingC381049DRequest` | `src/Act/Requests/Import/ImportPostImportMappingC381049DRequest.cs` |
| `EntityType` | `src/Act/Models/Enums/EntityType.cs` |
| `ActWebApiModelsImportMappingData` | `src/Act/Models/ActWebApiModelsImportMappingData.cs` |
| `ImportPostImportMappingC381049DError` | `src/Act/Errors/ImportPostImportMappingC381049DError.cs` |

### ImportPostStartImport39Edcfd5

- **Signature**: `ImportPostStartImport39Edcfd5(ImportPostStartImport39Edcfd5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ImportPostStartImport39Edcfd5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ImportPostStartImport39Edcfd5Request` | `src/Act/Requests/Import/ImportPostStartImport39Edcfd5Request.cs` |
| `ImportPostStartImport39Edcfd5Error` | `src/Act/Errors/ImportPostStartImport39Edcfd5Error.cs` |

