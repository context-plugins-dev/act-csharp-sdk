<!-- Generated file — do not edit; regenerated with the SDK. -->

# SecondaryContacts — operations

Accessor: `client.SecondaryContacts` · Source: `src/Act/Api/SecondaryContacts.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SecondaryContactsDelete33369209

- **Signature**: `SecondaryContactsDelete33369209(SecondaryContactsDelete33369209Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `Id`
- **Returns**: `object`
- **Error**: `ApiException<SecondaryContactsDelete33369209Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SecondaryContactsDelete33369209Request` | `src/Act/Requests/SecondaryContacts/SecondaryContactsDelete33369209Request.cs` |
| `SecondaryContactsDelete33369209Error` | `src/Act/Errors/SecondaryContactsDelete33369209Error.cs` |

### SecondaryContactsGet5Ae7C09D

- **Signature**: `SecondaryContactsGet5Ae7C09D(SecondaryContactsGet5Ae7C09DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `Id`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `ActWebApiModelsContactsContactActWebApiSecondaryContactsApi`
- **Error**: `ApiException<SecondaryContactsGet5Ae7C09DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SecondaryContactsGet5Ae7C09DRequest` | `src/Act/Requests/SecondaryContacts/SecondaryContactsGet5Ae7C09DRequest.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiSecondaryContactsApi.cs` |
| `SecondaryContactsGet5Ae7C09DError` | `src/Act/Errors/SecondaryContactsGet5Ae7C09DError.cs` |

### SecondaryContactsGetCd9Bb980

- **Signature**: `SecondaryContactsGetCd9Bb980(SecondaryContactsGetCd9Bb980Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiSecondaryContactsApi>`
- **Error**: `ApiException<SecondaryContactsGetCd9Bb980Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SecondaryContactsGetCd9Bb980Request` | `src/Act/Requests/SecondaryContacts/SecondaryContactsGetCd9Bb980Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiSecondaryContactsApi.cs` |
| `SecondaryContactsGetCd9Bb980Error` | `src/Act/Errors/SecondaryContactsGetCd9Bb980Error.cs` |

### SecondaryContactsPatch29Cc2E85

- **Signature**: `SecondaryContactsPatch29Cc2E85(SecondaryContactsPatch29Cc2E85Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `IdTemplate`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `ActWebApiModelsContactsContactActWebApiSecondaryContactsApi`
- **Error**: `ApiException<SecondaryContactsPatch29Cc2E85Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SecondaryContactsPatch29Cc2E85Request` | `src/Act/Requests/SecondaryContacts/SecondaryContactsPatch29Cc2E85Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsAddress1ActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsAddress1ActWebApiSecondaryContactsApi.cs` |
| `ActWebApiModelsAddress2ActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsAddress2ActWebApiSecondaryContactsApi.cs` |
| `ActWebApiModelsContactsContactActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiSecondaryContactsApi.cs` |
| `SecondaryContactsPatch29Cc2E85Error` | `src/Act/Errors/SecondaryContactsPatch29Cc2E85Error.cs` |

### SecondaryContactsPostC7Cbe102

- **Signature**: `SecondaryContactsPostC7Cbe102(SecondaryContactsPostC7Cbe102Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `ActWebApiModelsContactsContactActWebApiSecondaryContactsApi`
- **Error**: `ApiException<SecondaryContactsPostC7Cbe102Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SecondaryContactsPostC7Cbe102Request` | `src/Act/Requests/SecondaryContacts/SecondaryContactsPostC7Cbe102Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsAddress1ActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsAddress1ActWebApiSecondaryContactsApi.cs` |
| `ActWebApiModelsAddress2ActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsAddress2ActWebApiSecondaryContactsApi.cs` |
| `ActWebApiModelsContactsContactActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiSecondaryContactsApi.cs` |
| `SecondaryContactsPostC7Cbe102Error` | `src/Act/Errors/SecondaryContactsPostC7Cbe102Error.cs` |

### SecondaryContactsPut5975Aaf3

- **Signature**: `SecondaryContactsPut5975Aaf3(SecondaryContactsPut5975Aaf3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `IdTemplate`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `ActWebApiModelsContactsContactActWebApiSecondaryContactsApi`
- **Error**: `ApiException<SecondaryContactsPut5975Aaf3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SecondaryContactsPut5975Aaf3Request` | `src/Act/Requests/SecondaryContacts/SecondaryContactsPut5975Aaf3Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsAddress1ActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsAddress1ActWebApiSecondaryContactsApi.cs` |
| `ActWebApiModelsAddress2ActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsAddress2ActWebApiSecondaryContactsApi.cs` |
| `ActWebApiModelsContactsContactActWebApiSecondaryContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiSecondaryContactsApi.cs` |
| `SecondaryContactsPut5975Aaf3Error` | `src/Act/Errors/SecondaryContactsPut5975Aaf3Error.cs` |

### SecondaryContactsPutPromoteBaf24408

- **Signature**: `SecondaryContactsPutPromoteBaf24408(SecondaryContactsPutPromoteBaf24408Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `Id`
- **Returns**: `object`
- **Error**: `ApiException<SecondaryContactsPutPromoteBaf24408Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SecondaryContactsPutPromoteBaf24408Request` | `src/Act/Requests/SecondaryContacts/SecondaryContactsPutPromoteBaf24408Request.cs` |
| `SecondaryContactsPutPromoteBaf24408Error` | `src/Act/Errors/SecondaryContactsPutPromoteBaf24408Error.cs` |

