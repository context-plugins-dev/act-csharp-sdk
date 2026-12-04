<!-- Generated file — do not edit; regenerated with the SDK. -->

# Documents — operations

Accessor: `client.Documents` · Source: `src/Act/Api/Documents.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DocumentsDelete279427F5

- **Signature**: `DocumentsDelete279427F5(DocumentsDelete279427F5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DocumentsDelete279427F5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 423, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentsDelete279427F5Request` | `src/Act/Requests/Documents/DocumentsDelete279427F5Request.cs` |
| `DocumentsDelete279427F5Error` | `src/Act/Errors/DocumentsDelete279427F5Error.cs` |

### DocumentsGet7Bf30D0C

- **Signature**: `DocumentsGet7Bf30D0C(DocumentsGet7Bf30D0CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsHistoriesHistory`
- **Error**: `ApiException<DocumentsGet7Bf30D0CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentsGet7Bf30D0CRequest` | `src/Act/Requests/Documents/DocumentsGet7Bf30D0CRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `DocumentsGet7Bf30D0CError` | `src/Act/Errors/DocumentsGet7Bf30D0CError.cs` |

### DocumentsGetB0F423Df

- **Signature**: `DocumentsGetB0F423Df(DocumentsGetB0F423DfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<DocumentsGetB0F423DfError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentsGetB0F423DfRequest` | `src/Act/Requests/Documents/DocumentsGetB0F423DfRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `DocumentsGetB0F423DfError` | `src/Act/Errors/DocumentsGetB0F423DfError.cs` |

### DocumentsGetByCompanyC720909D

- **Signature**: `DocumentsGetByCompanyC720909D(DocumentsGetByCompanyC720909DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `showFor` ← `ShowFor`, `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<DocumentsGetByCompanyC720909DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentsGetByCompanyC720909DRequest` | `src/Act/Requests/Documents/DocumentsGetByCompanyC720909DRequest.cs` |
| `ShowFor` | `src/Act/Models/Enums/ShowFor.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `DocumentsGetByCompanyC720909DError` | `src/Act/Errors/DocumentsGetByCompanyC720909DError.cs` |

### DocumentsGetByContact82B4A666

- **Signature**: `DocumentsGetByContact82B4A666(DocumentsGetByContact82B4A666Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<DocumentsGetByContact82B4A666Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentsGetByContact82B4A666Request` | `src/Act/Requests/Documents/DocumentsGetByContact82B4A666Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `DocumentsGetByContact82B4A666Error` | `src/Act/Errors/DocumentsGetByContact82B4A666Error.cs` |

### DocumentsGetByGroupEe07Fd6E

- **Signature**: `DocumentsGetByGroupEe07Fd6E(DocumentsGetByGroupEe07Fd6ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `showFor` ← `ShowFor`, `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<DocumentsGetByGroupEe07Fd6EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentsGetByGroupEe07Fd6ERequest` | `src/Act/Requests/Documents/DocumentsGetByGroupEe07Fd6ERequest.cs` |
| `ShowForDocumentsGetByGroupEe07Fd6E` | `src/Act/Models/Enums/ShowForDocumentsGetByGroupEe07Fd6E.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `DocumentsGetByGroupEe07Fd6EError` | `src/Act/Errors/DocumentsGetByGroupEe07Fd6EError.cs` |

### DocumentsGetByOpportunityFcf404D8

- **Signature**: `DocumentsGetByOpportunityFcf404D8(DocumentsGetByOpportunityFcf404D8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsHistoriesHistory>`
- **Error**: `ApiException<DocumentsGetByOpportunityFcf404D8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentsGetByOpportunityFcf404D8Request` | `src/Act/Requests/Documents/DocumentsGetByOpportunityFcf404D8Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `DocumentsGetByOpportunityFcf404D8Error` | `src/Act/Errors/DocumentsGetByOpportunityFcf404D8Error.cs` |

### DocumentsPostEff22Da1

- **Signature**: `DocumentsPostEff22Da1(DocumentsPostEff22Da1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsHistoriesHistory`
- **Error**: `ApiException<DocumentsPostEff22Da1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentsPostEff22Da1Request` | `src/Act/Requests/Documents/DocumentsPostEff22Da1Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistoryType` | `src/Act/Models/ActWebApiModelsHistoriesHistoryType.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantCzfkdr` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantCzfkdr.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `DocumentsPostEff22Da1Error` | `src/Act/Errors/DocumentsPostEff22Da1Error.cs` |

### DocumentsPut33A1Cd5B

- **Signature**: `DocumentsPut33A1Cd5B(DocumentsPut33A1Cd5BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsHistoriesHistory`
- **Error**: `ApiException<DocumentsPut33A1Cd5BError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DocumentsPut33A1Cd5BRequest` | `src/Act/Requests/Documents/DocumentsPut33A1Cd5BRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsHistoriesHistoryType` | `src/Act/Models/ActWebApiModelsHistoriesHistoryType.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantCzfkdr` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantCzfkdr.cs` |
| `ActWebApiModelsHistoriesHistory` | `src/Act/Models/ActWebApiModelsHistoriesHistory.cs` |
| `DocumentsPut33A1Cd5BError` | `src/Act/Errors/DocumentsPut33A1Cd5BError.cs` |

