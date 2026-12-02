<!-- Generated file — do not edit; regenerated with the SDK. -->

# DocumentTypes — operations

Accessor: `client.DocumentTypes` · Source: `src/Act/Api/DocumentTypes.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DocumentTypesGetHistoryTypesByDocumentType82E4F41A

- **Signature**: `DocumentTypesGetHistoryTypesByDocumentType82E4F41A(DocumentTypesGetHistoryTypesByDocumentType82E4F41ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `ActWebApiModelsMetaDataTypeCodesHistoryType`
- **Error**: `ApiException<DocumentTypesGetHistoryTypesByDocumentType82E4F41AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentTypesGetHistoryTypesByDocumentType82E4F41ARequest` | `src/Act/Requests/DocumentTypes/DocumentTypesGetHistoryTypesByDocumentType82E4F41ARequest.cs` |
| `ActWebApiModelsMetaDataTypeCodesHistoryType` | `src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs` |
| `DocumentTypesGetHistoryTypesByDocumentType82E4F41AError` | `src/Act/Errors/DocumentTypesGetHistoryTypesByDocumentType82E4F41AError.cs` |

### DocumentTypesGetHistoryTypesByDocumentTypes9824C3Ca

- **Signature**: `DocumentTypesGetHistoryTypesByDocumentTypes9824C3Ca(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>`
- **Error**: `ApiException<DocumentTypesGetHistoryTypesByDocumentTypes9824C3CaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsMetaDataTypeCodesHistoryType` | `src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs` |
| `DocumentTypesGetHistoryTypesByDocumentTypes9824C3CaError` | `src/Act/Errors/DocumentTypesGetHistoryTypesByDocumentTypes9824C3CaError.cs` |

### DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724

- **Signature**: `DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724(DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataTypeCodesActivityType>`
- **Error**: `ApiException<DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Request` | `src/Act/Requests/DocumentTypes/DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Request.cs` |
| `ActWebApiModelsMetaDataTypeCodesActivityType` | `src/Act/Models/ActWebApiModelsMetaDataTypeCodesActivityType.cs` |
| `DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Error` | `src/Act/Errors/DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Error.cs` |

### DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4

- **Signature**: `DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>`
- **Error**: `ApiException<DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsMetaDataTypeCodesHistoryType` | `src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs` |
| `DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4Error` | `src/Act/Errors/DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4Error.cs` |

