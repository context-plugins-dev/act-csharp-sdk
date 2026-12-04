<!-- Generated file — do not edit; regenerated with the SDK. -->

# MetadataInfo — operations

Accessor: `client.MetadataInfo` · Source: `src/Act/Api/MetadataInfo.cs` · 22 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MetadataInfoDeleteDropDownList796D9B2D

- **Signature**: `MetadataInfoDeleteDropDownList796D9B2D(MetadataInfoDeleteDropDownList796D9B2DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<MetadataInfoDeleteDropDownList796D9B2DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoDeleteDropDownList796D9B2DRequest` | `src/Act/Requests/MetadataInfo/MetadataInfoDeleteDropDownList796D9B2DRequest.cs` |
| `MetadataInfoDeleteDropDownList796D9B2DError` | `src/Act/Errors/MetadataInfoDeleteDropDownList796D9B2DError.cs` |

### MetadataInfoDeleteField96Acdbd0

- **Signature**: `MetadataInfoDeleteField96Acdbd0(MetadataInfoDeleteField96Acdbd0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordType`, `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<MetadataInfoDeleteField96Acdbd0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoDeleteField96Acdbd0Request` | `src/Act/Requests/MetadataInfo/MetadataInfoDeleteField96Acdbd0Request.cs` |
| `MetadataInfoDeleteField96Acdbd0Error` | `src/Act/Errors/MetadataInfoDeleteField96Acdbd0Error.cs` |

### MetadataInfoDeleteTable98A5268E

- **Signature**: `MetadataInfoDeleteTable98A5268E(MetadataInfoDeleteTable98A5268ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordType`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<MetadataInfoDeleteTable98A5268EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoDeleteTable98A5268ERequest` | `src/Act/Requests/MetadataInfo/MetadataInfoDeleteTable98A5268ERequest.cs` |
| `MetadataInfoDeleteTable98A5268EError` | `src/Act/Errors/MetadataInfoDeleteTable98A5268EError.cs` |

### MetadataInfoGetAllowedDataTypesC0Bd5F64

- **Signature**: `MetadataInfoGetAllowedDataTypesC0Bd5F64(MetadataInfoGetAllowedDataTypesC0Bd5F64Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `recordType` ← `RecordType`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataTypeCodesEnumTypes>`
- **Error**: `ApiException<MetadataInfoGetAllowedDataTypesC0Bd5F64Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetAllowedDataTypesC0Bd5F64Request` | `src/Act/Requests/MetadataInfo/MetadataInfoGetAllowedDataTypesC0Bd5F64Request.cs` |
| `ActWebApiModelsMetaDataTypeCodesEnumTypes` | `src/Act/Models/ActWebApiModelsMetaDataTypeCodesEnumTypes.cs` |
| `MetadataInfoGetAllowedDataTypesC0Bd5F64Error` | `src/Act/Errors/MetadataInfoGetAllowedDataTypesC0Bd5F64Error.cs` |

### MetadataInfoGetCacheRefresh2B36A257

- **Signature**: `MetadataInfoGetCacheRefresh2B36A257(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<MetadataInfoGetCacheRefresh2B36A257Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetCacheRefresh2B36A257Error` | `src/Act/Errors/MetadataInfoGetCacheRefresh2B36A257Error.cs` |

### MetadataInfoGetDropDownListE02B587D

- **Signature**: `MetadataInfoGetDropDownListE02B587D(MetadataInfoGetDropDownListE02B587DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsMetaDataPicklistsDropDownList`
- **Error**: `ApiException<MetadataInfoGetDropDownListE02B587DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetDropDownListE02B587DRequest` | `src/Act/Requests/MetadataInfo/MetadataInfoGetDropDownListE02B587DRequest.cs` |
| `ActWebApiModelsMetaDataPicklistsDropDownList` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownList.cs` |
| `MetadataInfoGetDropDownListE02B587DError` | `src/Act/Errors/MetadataInfoGetDropDownListE02B587DError.cs` |

### MetadataInfoGetDropDownLists1C3E17D1

- **Signature**: `MetadataInfoGetDropDownLists1C3E17D1(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownList>`
- **Error**: `ApiException<MetadataInfoGetDropDownLists1C3E17D1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsMetaDataPicklistsDropDownList` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownList.cs` |
| `MetadataInfoGetDropDownLists1C3E17D1Error` | `src/Act/Errors/MetadataInfoGetDropDownLists1C3E17D1Error.cs` |

### MetadataInfoGetDropDownPickListItemC1E8E2A4

- **Signature**: `MetadataInfoGetDropDownPickListItemC1E8E2A4(MetadataInfoGetDropDownPickListItemC1E8E2A4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `List`, `Item`
- **Returns**: `ActWebApiModelsMetaDataPicklistsDropDownPickListItem`
- **Error**: `ApiException<MetadataInfoGetDropDownPickListItemC1E8E2A4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetDropDownPickListItemC1E8E2A4Request` | `src/Act/Requests/MetadataInfo/MetadataInfoGetDropDownPickListItemC1E8E2A4Request.cs` |
| `ActWebApiModelsMetaDataPicklistsDropDownPickListItem` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownPickListItem.cs` |
| `MetadataInfoGetDropDownPickListItemC1E8E2A4Error` | `src/Act/Errors/MetadataInfoGetDropDownPickListItemC1E8E2A4Error.cs` |

### MetadataInfoGetDropDownPickListItems452A074F

- **Signature**: `MetadataInfoGetDropDownPickListItems452A074F(MetadataInfoGetDropDownPickListItems452A074FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `List`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>`
- **Error**: `ApiException<MetadataInfoGetDropDownPickListItems452A074FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetDropDownPickListItems452A074FRequest` | `src/Act/Requests/MetadataInfo/MetadataInfoGetDropDownPickListItems452A074FRequest.cs` |
| `ActWebApiModelsMetaDataPicklistsDropDownPickListItem` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownPickListItem.cs` |
| `MetadataInfoGetDropDownPickListItems452A074FError` | `src/Act/Errors/MetadataInfoGetDropDownPickListItems452A074FError.cs` |

### MetadataInfoGetEntities76Edef77

- **Signature**: `MetadataInfoGetEntities76Edef77(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataSchemaColumn>`
- **Error**: `ApiException<MetadataInfoGetEntities76Edef77Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsMetaDataSchemaColumn` | `src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs` |
| `MetadataInfoGetEntities76Edef77Error` | `src/Act/Errors/MetadataInfoGetEntities76Edef77Error.cs` |

### MetadataInfoGetField43A47Ef1

- **Signature**: `MetadataInfoGetField43A47Ef1(MetadataInfoGetField43A47Ef1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordType`, `Id`
- **Returns**: `ActWebApiModelsMetaDataSchemaColumn`
- **Error**: `ApiException<MetadataInfoGetField43A47Ef1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetField43A47Ef1Request` | `src/Act/Requests/MetadataInfo/MetadataInfoGetField43A47Ef1Request.cs` |
| `ActWebApiModelsMetaDataSchemaColumn` | `src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs` |
| `MetadataInfoGetField43A47Ef1Error` | `src/Act/Errors/MetadataInfoGetField43A47Ef1Error.cs` |

### MetadataInfoGetField76332063

- **Signature**: `MetadataInfoGetField76332063(MetadataInfoGetField76332063Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `showAll` ← `ShowAll`
- **Returns**: `ActWebApiModelsMetaDataSchemaColumn`
- **Error**: `ApiException<MetadataInfoGetField76332063Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetField76332063Request` | `src/Act/Requests/MetadataInfo/MetadataInfoGetField76332063Request.cs` |
| `ActWebApiModelsMetaDataSchemaColumn` | `src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs` |
| `MetadataInfoGetField76332063Error` | `src/Act/Errors/MetadataInfoGetField76332063Error.cs` |

### MetadataInfoGetField92E2951A

- **Signature**: `MetadataInfoGetField92E2951A(MetadataInfoGetField92E2951ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsMetaDataSchemaColumn`
- **Error**: `ApiException<MetadataInfoGetField92E2951AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetField92E2951ARequest` | `src/Act/Requests/MetadataInfo/MetadataInfoGetField92E2951ARequest.cs` |
| `ActWebApiModelsMetaDataSchemaColumn` | `src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs` |
| `MetadataInfoGetField92E2951AError` | `src/Act/Errors/MetadataInfoGetField92E2951AError.cs` |

### MetadataInfoGetFields387Ca408

- **Signature**: `MetadataInfoGetFields387Ca408(MetadataInfoGetFields387Ca408Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordType`
- **Query params (wire ← C#)**: `showAll` ← `ShowAll`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataSchemaColumn>`
- **Error**: `ApiException<MetadataInfoGetFields387Ca408Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetFields387Ca408Request` | `src/Act/Requests/MetadataInfo/MetadataInfoGetFields387Ca408Request.cs` |
| `ActWebApiModelsMetaDataSchemaColumn` | `src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs` |
| `MetadataInfoGetFields387Ca408Error` | `src/Act/Errors/MetadataInfoGetFields387Ca408Error.cs` |

### MetadataInfoGetPicklist0Eaac225

- **Signature**: `MetadataInfoGetPicklist0Eaac225(MetadataInfoGetPicklist0Eaac225Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `RecordType`
- **Query params (wire ← C#)**: `showAll` ← `ShowAll`
- **Returns**: `ActWebApiModelsMetaDataPicklistsPickList`
- **Error**: `ApiException<MetadataInfoGetPicklist0Eaac225Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetPicklist0Eaac225Request` | `src/Act/Requests/MetadataInfo/MetadataInfoGetPicklist0Eaac225Request.cs` |
| `ActWebApiModelsMetaDataPicklistsPickList` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsPickList.cs` |
| `MetadataInfoGetPicklist0Eaac225Error` | `src/Act/Errors/MetadataInfoGetPicklist0Eaac225Error.cs` |

### MetadataInfoGetPicklists8295Bdc6

- **Signature**: `MetadataInfoGetPicklists8295Bdc6(MetadataInfoGetPicklists8295Bdc6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordType`
- **Query params (wire ← C#)**: `showAll` ← `ShowAll`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataPicklistsPickList>`
- **Error**: `ApiException<MetadataInfoGetPicklists8295Bdc6Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoGetPicklists8295Bdc6Request` | `src/Act/Requests/MetadataInfo/MetadataInfoGetPicklists8295Bdc6Request.cs` |
| `ActWebApiModelsMetaDataPicklistsPickList` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsPickList.cs` |
| `MetadataInfoGetPicklists8295Bdc6Error` | `src/Act/Errors/MetadataInfoGetPicklists8295Bdc6Error.cs` |

### MetadataInfoPostCacheRefreshD813A0E2

- **Signature**: `MetadataInfoPostCacheRefreshD813A0E2(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `void` (Task)
- **Error**: `ApiException<MetadataInfoPostCacheRefreshD813A0E2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoPostCacheRefreshD813A0E2Error` | `src/Act/Errors/MetadataInfoPostCacheRefreshD813A0E2Error.cs` |

### MetadataInfoPostDropDownList15B36751

- **Signature**: `MetadataInfoPostDropDownList15B36751(MetadataInfoPostDropDownList15B36751Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `Type`
- **Returns**: `ActWebApiModelsMetaDataPicklistsDropDownList`
- **Error**: `ApiException<MetadataInfoPostDropDownList15B36751Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoPostDropDownList15B36751Request` | `src/Act/Requests/MetadataInfo/MetadataInfoPostDropDownList15B36751Request.cs` |
| `TypeActWebApiMetadataInfoApi` | `src/Act/Models/Enums/TypeActWebApiMetadataInfoApi.cs` |
| `ActWebApiModelsMetaDataPicklistsDropDownPickListItem` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownPickListItem.cs` |
| `ActWebApiModelsMetaDataPicklistsDropDownList` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownList.cs` |
| `MetadataInfoPostDropDownList15B36751Error` | `src/Act/Errors/MetadataInfoPostDropDownList15B36751Error.cs` |

### MetadataInfoPostFieldAd1Fa9C5

- **Signature**: `MetadataInfoPostFieldAd1Fa9C5(MetadataInfoPostFieldAd1Fa9C5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordType`, `Name`, `Type`
- **Returns**: `ActWebApiModelsMetaDataSchemaNewColumn`
- **Error**: `ApiException<MetadataInfoPostFieldAd1Fa9C5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoPostFieldAd1Fa9C5Request` | `src/Act/Requests/MetadataInfo/MetadataInfoPostFieldAd1Fa9C5Request.cs` |
| `TypeYesNo` | `src/Act/Models/Enums/TypeYesNo.cs` |
| `ActWebApiModelsMetaDataSchemaAssignPicklistVariantAtrbdf` | `src/Act/Models/ActWebApiModelsMetaDataSchemaAssignPicklistVariantAtrbdf.cs` |
| `ActWebApiModelsMetaDataSchemaFieldBehaviorVariantQglvkw` | `src/Act/Models/ActWebApiModelsMetaDataSchemaFieldBehaviorVariantQglvkw.cs` |
| `ActWebApiModelsMetaDataSchemaNewColumn` | `src/Act/Models/ActWebApiModelsMetaDataSchemaNewColumn.cs` |
| `MetadataInfoPostFieldAd1Fa9C5Error` | `src/Act/Errors/MetadataInfoPostFieldAd1Fa9C5Error.cs` |

### MetadataInfoPostTable6Abdbd3A

- **Signature**: `MetadataInfoPostTable6Abdbd3A(MetadataInfoPostTable6Abdbd3ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`, `DisplayName`
- **Returns**: `ActWebApiModelsMetaDataSchemaEntity`
- **Error**: `ApiException<MetadataInfoPostTable6Abdbd3AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoPostTable6Abdbd3ARequest` | `src/Act/Requests/MetadataInfo/MetadataInfoPostTable6Abdbd3ARequest.cs` |
| `ActWebApiModelsMetaDataSchemaEntity` | `src/Act/Models/ActWebApiModelsMetaDataSchemaEntity.cs` |
| `MetadataInfoPostTable6Abdbd3AError` | `src/Act/Errors/MetadataInfoPostTable6Abdbd3AError.cs` |

### MetadataInfoPutDropDownList235230B0

- **Signature**: `MetadataInfoPutDropDownList235230B0(MetadataInfoPutDropDownList235230B0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Returns**: `ActWebApiModelsMetaDataPicklistsDropDownList`
- **Error**: `ApiException<MetadataInfoPutDropDownList235230B0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoPutDropDownList235230B0Request` | `src/Act/Requests/MetadataInfo/MetadataInfoPutDropDownList235230B0Request.cs` |
| `ActWebApiModelsMetaDataPicklistsDropDownPickListItem` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownPickListItem.cs` |
| `ActWebApiModelsMetaDataPicklistsDropDownList` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownList.cs` |
| `MetadataInfoPutDropDownList235230B0Error` | `src/Act/Errors/MetadataInfoPutDropDownList235230B0Error.cs` |

### MetadataInfoPutFieldE8Fc57Ab

- **Signature**: `MetadataInfoPutFieldE8Fc57Ab(MetadataInfoPutFieldE8Fc57AbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`, `RecordTypeTemplate`
- **Returns**: `ActWebApiModelsMetaDataSchemaColumn`
- **Error**: `ApiException<MetadataInfoPutFieldE8Fc57AbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MetadataInfoPutFieldE8Fc57AbRequest` | `src/Act/Requests/MetadataInfo/MetadataInfoPutFieldE8Fc57AbRequest.cs` |
| `ActWebApiModelsMetaDataSchemaPickListInfo` | `src/Act/Models/ActWebApiModelsMetaDataSchemaPickListInfo.cs` |
| `ActWebApiModelsMetaDataSchemaColumn` | `src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs` |
| `MetadataInfoPutFieldE8Fc57AbError` | `src/Act/Errors/MetadataInfoPutFieldE8Fc57AbError.cs` |

