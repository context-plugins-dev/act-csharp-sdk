<!-- Generated file — do not edit; regenerated with the SDK. -->

# History — operations

Accessor: `client.History` · Source: `src/Act/Api/History.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### HistoryDeleteBd3B55A2

- **Signature**: `HistoryDeleteBd3B55A2(HistoryDeleteBd3B55A2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<HistoryDeleteBd3B55A2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryDeleteBd3B55A2Request` | `src/Act/Requests/History/HistoryDeleteBd3B55A2Request.cs` |
| `HistoryDeleteBd3B55A2Error` | `src/Act/Errors/HistoryDeleteBd3B55A2Error.cs` |

### HistoryDeleteContact20F52D44

- **Signature**: `HistoryDeleteContact20F52D44(HistoryDeleteContact20F52D44Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<HistoryDeleteContact20F52D44Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryDeleteContact20F52D44Request` | `src/Act/Requests/History/HistoryDeleteContact20F52D44Request.cs` |
| `HistoryDeleteContact20F52D44Error` | `src/Act/Errors/HistoryDeleteContact20F52D44Error.cs` |

### HistoryGetByActivity18775420

- **Signature**: `HistoryGetByActivity18775420(HistoryGetByActivity18775420Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<HistoryGetByActivity18775420Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryGetByActivity18775420Request` | `src/Act/Requests/History/HistoryGetByActivity18775420Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryGetByActivity18775420Error` | `src/Act/Errors/HistoryGetByActivity18775420Error.cs` |

### HistoryGetByCompanyD8603D38

- **Signature**: `HistoryGetByCompanyD8603D38(HistoryGetByCompanyD8603D38Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `showFor` ← `ShowFor`, `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<HistoryGetByCompanyD8603D38Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryGetByCompanyD8603D38Request` | `src/Act/Requests/History/HistoryGetByCompanyD8603D38Request.cs` |
| `ShowFor` | `src/Act/Models/Enums/ShowFor.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryGetByCompanyD8603D38Error` | `src/Act/Errors/HistoryGetByCompanyD8603D38Error.cs` |

### HistoryGetByContact6664D670

- **Signature**: `HistoryGetByContact6664D670(HistoryGetByContact6664D670Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<HistoryGetByContact6664D670Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryGetByContact6664D670Request` | `src/Act/Requests/History/HistoryGetByContact6664D670Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryGetByContact6664D670Error` | `src/Act/Errors/HistoryGetByContact6664D670Error.cs` |

### HistoryGetByGroupB093613F

- **Signature**: `HistoryGetByGroupB093613F(HistoryGetByGroupB093613FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `showFor` ← `ShowFor`, `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<HistoryGetByGroupB093613FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryGetByGroupB093613FRequest` | `src/Act/Requests/History/HistoryGetByGroupB093613FRequest.cs` |
| `ShowForHistoryGetByGroupB093613F` | `src/Act/Models/Enums/ShowForHistoryGetByGroupB093613F.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryGetByGroupB093613FError` | `src/Act/Errors/HistoryGetByGroupB093613FError.cs` |

### HistoryGetByOpportunityBc00064D

- **Signature**: `HistoryGetByOpportunityBc00064D(HistoryGetByOpportunityBc00064DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<HistoryGetByOpportunityBc00064DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryGetByOpportunityBc00064DRequest` | `src/Act/Requests/History/HistoryGetByOpportunityBc00064DRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryGetByOpportunityBc00064DError` | `src/Act/Errors/HistoryGetByOpportunityBc00064DError.cs` |

### HistoryGetE89Efec9

- **Signature**: `HistoryGetE89Efec9(HistoryGetE89Efec9Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsHistoriesHistory`
- **Error**: `ApiException<HistoryGetE89Efec9Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryGetE89Efec9Request` | `src/Act/Requests/History/HistoryGetE89Efec9Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryGetE89Efec9Error` | `src/Act/Errors/HistoryGetE89Efec9Error.cs` |

### HistoryGetF9Fa0741

- **Signature**: `HistoryGetF9Fa0741(HistoryGetF9Fa0741Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<HistoryGetF9Fa0741Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryGetF9Fa0741Request` | `src/Act/Requests/History/HistoryGetF9Fa0741Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryGetF9Fa0741Error` | `src/Act/Errors/HistoryGetF9Fa0741Error.cs` |

### HistoryPatchB2B2Dd81

- **Signature**: `HistoryPatchB2B2Dd81(HistoryPatchB2B2Dd81Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsHistoriesHistory`
- **Error**: `ApiException<HistoryPatchB2B2Dd81Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryPatchB2B2Dd81Request` | `src/Act/Requests/History/HistoryPatchB2B2Dd81Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistoryType` | `src/Act/Models/ActWebApiModelsHistoriesHistoryType.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantCzfkdr` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantCzfkdr.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryPatchB2B2Dd81Error` | `src/Act/Errors/HistoryPatchB2B2Dd81Error.cs` |

### HistoryPostE2B6Cabd

- **Signature**: `HistoryPostE2B6Cabd(HistoryPostE2B6CabdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsHistoriesHistory`
- **Error**: `ApiException<HistoryPostE2B6CabdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryPostE2B6CabdRequest` | `src/Act/Requests/History/HistoryPostE2B6CabdRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistoryType` | `src/Act/Models/ActWebApiModelsHistoriesHistoryType.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantCzfkdr` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantCzfkdr.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryPostE2B6CabdError` | `src/Act/Errors/HistoryPostE2B6CabdError.cs` |

### HistoryPut5Ef99B3D

- **Signature**: `HistoryPut5Ef99B3D(HistoryPut5Ef99B3DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsHistoriesHistory`
- **Error**: `ApiException<HistoryPut5Ef99B3DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryPut5Ef99B3DRequest` | `src/Act/Requests/History/HistoryPut5Ef99B3DRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistoryType` | `src/Act/Models/ActWebApiModelsHistoriesHistoryType.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantCzfkdr` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantCzfkdr.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryPut5Ef99B3DError` | `src/Act/Errors/HistoryPut5Ef99B3DError.cs` |

### HistoryPutContactInHistory59F6F097

- **Signature**: `HistoryPutContactInHistory59F6F097(HistoryPutContactInHistory59F6F097Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ContactId`
- **Returns**: `ActWebApiModelsHistoriesHistory`
- **Error**: `ApiException<HistoryPutContactInHistory59F6F097Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `HistoryPutContactInHistory59F6F097Request` | `src/Act/Requests/History/HistoryPutContactInHistory59F6F097Request.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `HistoryPutContactInHistory59F6F097Error` | `src/Act/Errors/HistoryPutContactInHistory59F6F097Error.cs` |

