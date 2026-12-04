<!-- Generated file — do not edit; regenerated with the SDK. -->

# Contacts — operations

Accessor: `client.Contacts` · Source: `src/Act/Api/Contacts.cs` · 33 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ContactsDeleteAssociatedContactsFromCompany01636144

- **Signature**: `ContactsDeleteAssociatedContactsFromCompany01636144(ContactsDeleteAssociatedContactsFromCompany01636144Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ContactsDeleteAssociatedContactsFromCompany01636144Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsDeleteAssociatedContactsFromCompany01636144Request` | `src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromCompany01636144Request.cs` |
| `ContactsDeleteAssociatedContactsFromCompany01636144Error` | `src/Act/Errors/ContactsDeleteAssociatedContactsFromCompany01636144Error.cs` |

### ContactsDeleteAssociatedContactsFromCompanyBf82Bc0F

- **Signature**: `ContactsDeleteAssociatedContactsFromCompanyBf82Bc0F(ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FRequest` | `src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FRequest.cs` |
| `ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FError` | `src/Act/Errors/ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FError.cs` |

### ContactsDeleteAssociatedContactsFromGroup62F8F0Fa

- **Signature**: `ContactsDeleteAssociatedContactsFromGroup62F8F0Fa(ContactsDeleteAssociatedContactsFromGroup62F8F0FaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ContactsDeleteAssociatedContactsFromGroup62F8F0FaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsDeleteAssociatedContactsFromGroup62F8F0FaRequest` | `src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromGroup62F8F0FaRequest.cs` |
| `ContactsDeleteAssociatedContactsFromGroup62F8F0FaError` | `src/Act/Errors/ContactsDeleteAssociatedContactsFromGroup62F8F0FaError.cs` |

### ContactsDeleteAssociatedContactsFromGroupAcb6D180

- **Signature**: `ContactsDeleteAssociatedContactsFromGroupAcb6D180(ContactsDeleteAssociatedContactsFromGroupAcb6D180Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ContactsDeleteAssociatedContactsFromGroupAcb6D180Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsDeleteAssociatedContactsFromGroupAcb6D180Request` | `src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromGroupAcb6D180Request.cs` |
| `ContactsDeleteAssociatedContactsFromGroupAcb6D180Error` | `src/Act/Errors/ContactsDeleteAssociatedContactsFromGroupAcb6D180Error.cs` |

### ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2

- **Signature**: `ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2(ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Request` | `src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Request.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Error` | `src/Act/Errors/ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Error.cs` |

### ContactsDeleteAssociatedContactsFromOpportunity474A1A27

- **Signature**: `ContactsDeleteAssociatedContactsFromOpportunity474A1A27(ContactsDeleteAssociatedContactsFromOpportunity474A1A27Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`, `ContactId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsDeleteAssociatedContactsFromOpportunity474A1A27Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsDeleteAssociatedContactsFromOpportunity474A1A27Request` | `src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromOpportunity474A1A27Request.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsDeleteAssociatedContactsFromOpportunity474A1A27Error` | `src/Act/Errors/ContactsDeleteAssociatedContactsFromOpportunity474A1A27Error.cs` |

### ContactsDeleteContact59870332

- **Signature**: `ContactsDeleteContact59870332(ContactsDeleteContact59870332Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ContactsDeleteContact59870332Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsDeleteContact59870332Request` | `src/Act/Requests/Contacts/ContactsDeleteContact59870332Request.cs` |
| `ContactsDeleteContact59870332Error` | `src/Act/Errors/ContactsDeleteContact59870332Error.cs` |

### ContactsGetAssociatedContactsFromCompany34A1C438

- **Signature**: `ContactsGetAssociatedContactsFromCompany34A1C438(ContactsGetAssociatedContactsFromCompany34A1C438Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsGetAssociatedContactsFromCompany34A1C438Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetAssociatedContactsFromCompany34A1C438Request` | `src/Act/Requests/Contacts/ContactsGetAssociatedContactsFromCompany34A1C438Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsGetAssociatedContactsFromCompany34A1C438Error` | `src/Act/Errors/ContactsGetAssociatedContactsFromCompany34A1C438Error.cs` |

### ContactsGetAssociatedContactsFromCustomEntity6197F6E7

- **Signature**: `ContactsGetAssociatedContactsFromCustomEntity6197F6E7(ContactsGetAssociatedContactsFromCustomEntity6197F6E7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityName`, `Id`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsGetAssociatedContactsFromCustomEntity6197F6E7Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetAssociatedContactsFromCustomEntity6197F6E7Request` | `src/Act/Requests/Contacts/ContactsGetAssociatedContactsFromCustomEntity6197F6E7Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsGetAssociatedContactsFromCustomEntity6197F6E7Error` | `src/Act/Errors/ContactsGetAssociatedContactsFromCustomEntity6197F6E7Error.cs` |

### ContactsGetAssociatedContactsFromGroup8Fb71684

- **Signature**: `ContactsGetAssociatedContactsFromGroup8Fb71684(ContactsGetAssociatedContactsFromGroup8Fb71684Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsGetAssociatedContactsFromGroup8Fb71684Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetAssociatedContactsFromGroup8Fb71684Request` | `src/Act/Requests/Contacts/ContactsGetAssociatedContactsFromGroup8Fb71684Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsGetAssociatedContactsFromGroup8Fb71684Error` | `src/Act/Errors/ContactsGetAssociatedContactsFromGroup8Fb71684Error.cs` |

### ContactsGetAssociatedContactsFromOpportunity25342Ca2

- **Signature**: `ContactsGetAssociatedContactsFromOpportunity25342Ca2(ContactsGetAssociatedContactsFromOpportunity25342Ca2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsGetAssociatedContactsFromOpportunity25342Ca2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetAssociatedContactsFromOpportunity25342Ca2Request` | `src/Act/Requests/Contacts/ContactsGetAssociatedContactsFromOpportunity25342Ca2Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsGetAssociatedContactsFromOpportunity25342Ca2Error` | `src/Act/Errors/ContactsGetAssociatedContactsFromOpportunity25342Ca2Error.cs` |

### ContactsGetContactAccessLevel1Fd81Cbe

- **Signature**: `ContactsGetContactAccessLevel1Fd81Cbe(ContactsGetContactAccessLevel1Fd81CbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `ActWebApiModelsContactsAccessLevel`
- **Error**: `ApiException<ContactsGetContactAccessLevel1Fd81CbeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetContactAccessLevel1Fd81CbeRequest` | `src/Act/Requests/Contacts/ContactsGetContactAccessLevel1Fd81CbeRequest.cs` |
| `ActWebApiModelsContactsAccessLevel` | `src/Act/Models/ActWebApiModelsContactsAccessLevel.cs` |
| `ContactsGetContactAccessLevel1Fd81CbeError` | `src/Act/Errors/ContactsGetContactAccessLevel1Fd81CbeError.cs` |

### ContactsGetContactE09Eb702

- **Signature**: `ContactsGetContactE09Eb702(ContactsGetContactE09Eb702Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `ActWebApiModelsContactsContactActWebApiContactsApi`
- **Error**: `ApiException<ContactsGetContactE09Eb702Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetContactE09Eb702Request` | `src/Act/Requests/Contacts/ContactsGetContactE09Eb702Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsGetContactE09Eb702Error` | `src/Act/Errors/ContactsGetContactE09Eb702Error.cs` |

### ContactsGetContactWebInfo52862Aa8

- **Signature**: `ContactsGetContactWebInfo52862Aa8(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsUsersWebInfo>`
- **Error**: `ApiException<ContactsGetContactWebInfo52862Aa8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsUsersWebInfo` | `src/Act/Models/ActWebApiModelsUsersWebInfo.cs` |
| `ContactsGetContactWebInfo52862Aa8Error` | `src/Act/Errors/ContactsGetContactWebInfo52862Aa8Error.cs` |

### ContactsGetContacts70C5959A

- **Signature**: `ContactsGetContacts70C5959A(ContactsGetContacts70C5959ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsGetContacts70C5959AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetContacts70C5959ARequest` | `src/Act/Requests/Contacts/ContactsGetContacts70C5959ARequest.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsGetContacts70C5959AError` | `src/Act/Errors/ContactsGetContacts70C5959AError.cs` |

### ContactsGetContactsByGroupArray1477F23B

- **Signature**: `ContactsGetContactsByGroupArray1477F23B(ContactsGetContactsByGroupArray1477F23BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `ids` ← `Ids`, `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsGetContactsByGroupArray1477F23BError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetContactsByGroupArray1477F23BRequest` | `src/Act/Requests/Contacts/ContactsGetContactsByGroupArray1477F23BRequest.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsGetContactsByGroupArray1477F23BError` | `src/Act/Errors/ContactsGetContactsByGroupArray1477F23BError.cs` |

### ContactsGetContactsByIds55F074Bd

- **Signature**: `ContactsGetContactsByIds55F074Bd(ContactsGetContactsByIds55F074BdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ids`
- **Query params (wire ← C#)**: `ids` ← `Ids`, `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsGetContactsByIds55F074BdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetContactsByIds55F074BdRequest` | `src/Act/Requests/Contacts/ContactsGetContactsByIds55F074BdRequest.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsGetContactsByIds55F074BdError` | `src/Act/Errors/ContactsGetContactsByIds55F074BdError.cs` |

### ContactsGetContactsNearby79C9A6E2

- **Signature**: `ContactsGetContactsNearby79C9A6E2(ContactsGetContactsNearby79C9A6E2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Latitude`, `Longitude`, `Radius`
- **Query params (wire ← C#)**: `latitude` ← `Latitude`, `longitude` ← `Longitude`, `radius` ← `Radius`, `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsGetContactsNearby79C9A6E2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetContactsNearby79C9A6E2Request` | `src/Act/Requests/Contacts/ContactsGetContactsNearby79C9A6E2Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsGetContactsNearby79C9A6E2Error` | `src/Act/Errors/ContactsGetContactsNearby79C9A6E2Error.cs` |

### ContactsGetMyRecordA9Bca3Eb

- **Signature**: `ContactsGetMyRecordA9Bca3Eb(ContactsGetMyRecordA9Bca3EbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `ActWebApiModelsContactsContactActWebApiContactsApi`
- **Error**: `ApiException<ContactsGetMyRecordA9Bca3EbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsGetMyRecordA9Bca3EbRequest` | `src/Act/Requests/Contacts/ContactsGetMyRecordA9Bca3EbRequest.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsGetMyRecordA9Bca3EbError` | `src/Act/Errors/ContactsGetMyRecordA9Bca3EbError.cs` |

### ContactsPatchContact7296Ff7D

- **Signature**: `ContactsPatchContact7296Ff7D(ContactsPatchContact7296Ff7DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `ActWebApiModelsContactsContactActWebApiContactsApi`
- **Error**: `ApiException<ContactsPatchContact7296Ff7DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPatchContact7296Ff7DRequest` | `src/Act/Requests/Contacts/ContactsPatchContact7296Ff7DRequest.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsAddressVariantHnjfvw` | `src/Act/Models/ActWebApiModelsAddressVariantHnjfvw.cs` |
| `ActWebApiModelsAddressVariantBhwthg` | `src/Act/Models/ActWebApiModelsAddressVariantBhwthg.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPatchContact7296Ff7DError` | `src/Act/Errors/ContactsPatchContact7296Ff7DError.cs` |

### ContactsPostContact03914590

- **Signature**: `ContactsPostContact03914590(ContactsPostContact03914590Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `ActWebApiModelsContactsContactActWebApiContactsApi`
- **Error**: `ApiException<ContactsPostContact03914590Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPostContact03914590Request` | `src/Act/Requests/Contacts/ContactsPostContact03914590Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsAddressVariantHnjfvw` | `src/Act/Models/ActWebApiModelsAddressVariantHnjfvw.cs` |
| `ActWebApiModelsAddressVariantBhwthg` | `src/Act/Models/ActWebApiModelsAddressVariantBhwthg.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPostContact03914590Error` | `src/Act/Errors/ContactsPostContact03914590Error.cs` |

### ContactsPutAssociatedContactsToCompany621Af2E3

- **Signature**: `ContactsPutAssociatedContactsToCompany621Af2E3(ContactsPutAssociatedContactsToCompany621Af2E3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`, `ContactId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsPutAssociatedContactsToCompany621Af2E3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutAssociatedContactsToCompany621Af2E3Request` | `src/Act/Requests/Contacts/ContactsPutAssociatedContactsToCompany621Af2E3Request.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPutAssociatedContactsToCompany621Af2E3Error` | `src/Act/Errors/ContactsPutAssociatedContactsToCompany621Af2E3Error.cs` |

### ContactsPutAssociatedContactsToCompanyAff2F533

- **Signature**: `ContactsPutAssociatedContactsToCompanyAff2F533(ContactsPutAssociatedContactsToCompanyAff2F533Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsPutAssociatedContactsToCompanyAff2F533Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutAssociatedContactsToCompanyAff2F533Request` | `src/Act/Requests/Contacts/ContactsPutAssociatedContactsToCompanyAff2F533Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPutAssociatedContactsToCompanyAff2F533Error` | `src/Act/Errors/ContactsPutAssociatedContactsToCompanyAff2F533Error.cs` |

### ContactsPutAssociatedContactsToGroup4264268C

- **Signature**: `ContactsPutAssociatedContactsToGroup4264268C(ContactsPutAssociatedContactsToGroup4264268CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsPutAssociatedContactsToGroup4264268CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutAssociatedContactsToGroup4264268CRequest` | `src/Act/Requests/Contacts/ContactsPutAssociatedContactsToGroup4264268CRequest.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPutAssociatedContactsToGroup4264268CError` | `src/Act/Errors/ContactsPutAssociatedContactsToGroup4264268CError.cs` |

### ContactsPutAssociatedContactsToGroupF1Ca97F7

- **Signature**: `ContactsPutAssociatedContactsToGroupF1Ca97F7(ContactsPutAssociatedContactsToGroupF1Ca97F7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`, `ContactId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsPutAssociatedContactsToGroupF1Ca97F7Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutAssociatedContactsToGroupF1Ca97F7Request` | `src/Act/Requests/Contacts/ContactsPutAssociatedContactsToGroupF1Ca97F7Request.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPutAssociatedContactsToGroupF1Ca97F7Error` | `src/Act/Errors/ContactsPutAssociatedContactsToGroupF1Ca97F7Error.cs` |

### ContactsPutAssociatedContactsToOpportunity098F6405

- **Signature**: `ContactsPutAssociatedContactsToOpportunity098F6405(ContactsPutAssociatedContactsToOpportunity098F6405Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`, `ContactId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsPutAssociatedContactsToOpportunity098F6405Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutAssociatedContactsToOpportunity098F6405Request` | `src/Act/Requests/Contacts/ContactsPutAssociatedContactsToOpportunity098F6405Request.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPutAssociatedContactsToOpportunity098F6405Error` | `src/Act/Errors/ContactsPutAssociatedContactsToOpportunity098F6405Error.cs` |

### ContactsPutAssociatedContactsToOpportunityC1B26508

- **Signature**: `ContactsPutAssociatedContactsToOpportunityC1B26508(ContactsPutAssociatedContactsToOpportunityC1B26508Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsPutAssociatedContactsToOpportunityC1B26508Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutAssociatedContactsToOpportunityC1B26508Request` | `src/Act/Requests/Contacts/ContactsPutAssociatedContactsToOpportunityC1B26508Request.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPutAssociatedContactsToOpportunityC1B26508Error` | `src/Act/Errors/ContactsPutAssociatedContactsToOpportunityC1B26508Error.cs` |

### ContactsPutContact9B5285C5

- **Signature**: `ContactsPutContact9B5285C5(ContactsPutContact9B5285C5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `ActWebApiModelsContactsContactActWebApiContactsApi`
- **Error**: `ApiException<ContactsPutContact9B5285C5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutContact9B5285C5Request` | `src/Act/Requests/Contacts/ContactsPutContact9B5285C5Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsAddressVariantHnjfvw` | `src/Act/Models/ActWebApiModelsAddressVariantHnjfvw.cs` |
| `ActWebApiModelsAddressVariantBhwthg` | `src/Act/Models/ActWebApiModelsAddressVariantBhwthg.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPutContact9B5285C5Error` | `src/Act/Errors/ContactsPutContact9B5285C5Error.cs` |

### ContactsPutContactAccessors626023E8

- **Signature**: `ContactsPutContactAccessors626023E8(ContactsPutContactAccessors626023E8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `ActWebApiModelsContactsAccessLevel`
- **Error**: `ApiException<ContactsPutContactAccessors626023E8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutContactAccessors626023E8Request` | `src/Act/Requests/Contacts/ContactsPutContactAccessors626023E8Request.cs` |
| `TypeEnum` | `src/Act/Models/Enums/TypeEnum.cs` |
| `ActWebApiModelsUsersAccessor` | `src/Act/Models/ActWebApiModelsUsersAccessor.cs` |
| `ActWebApiModelsContactsAccessLevel` | `src/Act/Models/ActWebApiModelsContactsAccessLevel.cs` |
| `ContactsPutContactAccessors626023E8Error` | `src/Act/Errors/ContactsPutContactAccessors626023E8Error.cs` |

### ContactsPutDuplicateContacts5Bfa5E9A

- **Signature**: `ContactsPutDuplicateContacts5Bfa5E9A(ContactsPutDuplicateContacts5Bfa5E9ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `primaryFields` ← `PrimaryFields`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsPutDuplicateContacts5Bfa5E9AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutDuplicateContacts5Bfa5E9ARequest` | `src/Act/Requests/Contacts/ContactsPutDuplicateContacts5Bfa5E9ARequest.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPutDuplicateContacts5Bfa5E9AError` | `src/Act/Errors/ContactsPutDuplicateContacts5Bfa5E9AError.cs` |

### ContactsPutDuplicateContactsA9B3D92A

- **Signature**: `ContactsPutDuplicateContactsA9B3D92A(ContactsPutDuplicateContactsA9B3D92ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Query params (wire ← C#)**: `primaryFields` ← `PrimaryFields`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>`
- **Error**: `ApiException<ContactsPutDuplicateContactsA9B3D92AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutDuplicateContactsA9B3D92ARequest` | `src/Act/Requests/Contacts/ContactsPutDuplicateContactsA9B3D92ARequest.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPutDuplicateContactsA9B3D92AError` | `src/Act/Errors/ContactsPutDuplicateContactsA9B3D92AError.cs` |

### ContactsPutHotLeadSubscription2249F5F4

- **Signature**: `ContactsPutHotLeadSubscription2249F5F4(ContactsPutHotLeadSubscription2249F5F4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Query params (wire ← C#)**: `active` ← `Active`
- **Returns**: `ActWebApiModelsContactsContactActWebApiContactsApi`
- **Error**: `ApiException<ContactsPutHotLeadSubscription2249F5F4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutHotLeadSubscription2249F5F4Request` | `src/Act/Requests/Contacts/ContactsPutHotLeadSubscription2249F5F4Request.cs` |
| `ActWebApiModelsContactsContactActWebApiContactsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs` |
| `ContactsPutHotLeadSubscription2249F5F4Error` | `src/Act/Errors/ContactsPutHotLeadSubscription2249F5F4Error.cs` |

### ContactsPutWebInfo802Ba403

- **Signature**: `ContactsPutWebInfo802Ba403(ContactsPutWebInfo802Ba403Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`, `LinkId`
- **Returns**: `ActWebApiModelsContactsAccessLevel`
- **Error**: `ApiException<ContactsPutWebInfo802Ba403Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ContactsPutWebInfo802Ba403Request` | `src/Act/Requests/Contacts/ContactsPutWebInfo802Ba403Request.cs` |
| `ActWebApiModelsContactsAccessLevel` | `src/Act/Models/ActWebApiModelsContactsAccessLevel.cs` |
| `ContactsPutWebInfo802Ba403Error` | `src/Act/Errors/ContactsPutWebInfo802Ba403Error.cs` |

