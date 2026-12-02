<!-- Generated file — do not edit; regenerated with the SDK. -->

# HistoryTypes — operations

Accessor: `client.HistoryTypes` · Source: `src/Act/Api/HistoryTypes.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### HistoryTypesGetDeprecatedHistoryTypeByName3232927F

- **Signature**: `HistoryTypesGetDeprecatedHistoryTypeByName3232927F(HistoryTypesGetDeprecatedHistoryTypeByName3232927FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataTypeCodesActivityType>`
- **Error**: `ApiException<HistoryTypesGetDeprecatedHistoryTypeByName3232927FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryTypesGetDeprecatedHistoryTypeByName3232927FRequest` | `src/Act/Requests/HistoryTypes/HistoryTypesGetDeprecatedHistoryTypeByName3232927FRequest.cs` |
| `ActWebApiModelsMetaDataTypeCodesActivityType` | `src/Act/Models/ActWebApiModelsMetaDataTypeCodesActivityType.cs` |
| `HistoryTypesGetDeprecatedHistoryTypeByName3232927FError` | `src/Act/Errors/HistoryTypesGetDeprecatedHistoryTypeByName3232927FError.cs` |

### HistoryTypesGetDeprecatedHistoryTypes76F493Ab

- **Signature**: `HistoryTypesGetDeprecatedHistoryTypes76F493Ab(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>`
- **Error**: `ApiException<HistoryTypesGetDeprecatedHistoryTypes76F493AbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsMetaDataTypeCodesHistoryType` | `src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs` |
| `HistoryTypesGetDeprecatedHistoryTypes76F493AbError` | `src/Act/Errors/HistoryTypesGetDeprecatedHistoryTypes76F493AbError.cs` |

### HistoryTypesGetHistoryTypeById4E0Af16E

- **Signature**: `HistoryTypesGetHistoryTypeById4E0Af16E(HistoryTypesGetHistoryTypeById4E0Af16ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsMetaDataTypeCodesHistoryType`
- **Error**: `ApiException<HistoryTypesGetHistoryTypeById4E0Af16EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryTypesGetHistoryTypeById4E0Af16ERequest` | `src/Act/Requests/HistoryTypes/HistoryTypesGetHistoryTypeById4E0Af16ERequest.cs` |
| `ActWebApiModelsMetaDataTypeCodesHistoryType` | `src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs` |
| `HistoryTypesGetHistoryTypeById4E0Af16EError` | `src/Act/Errors/HistoryTypesGetHistoryTypeById4E0Af16EError.cs` |

### HistoryTypesGetHistoryTypes2691B741

- **Signature**: `HistoryTypesGetHistoryTypes2691B741(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>`
- **Error**: `ApiException<HistoryTypesGetHistoryTypes2691B741Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsMetaDataTypeCodesHistoryType` | `src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs` |
| `HistoryTypesGetHistoryTypes2691B741Error` | `src/Act/Errors/HistoryTypesGetHistoryTypes2691B741Error.cs` |

### HistoryTypesGetHistoryTypesByTaskTypeIdC004Badf

- **Signature**: `HistoryTypesGetHistoryTypesByTaskTypeIdC004Badf(HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>`
- **Error**: `ApiException<HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfRequest` | `src/Act/Requests/HistoryTypes/HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfRequest.cs` |
| `ActWebApiModelsMetaDataTypeCodesHistoryType` | `src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs` |
| `HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfError` | `src/Act/Errors/HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfError.cs` |

