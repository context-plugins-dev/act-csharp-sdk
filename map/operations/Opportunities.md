<!-- Generated file — do not edit; regenerated with the SDK. -->

# Opportunities — operations

Accessor: `client.Opportunities` · Source: `src/Act/Api/Opportunities.cs` · 45 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2

- **Signature**: `OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2(OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Request` | `src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Request.cs` |
| `OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Error` | `src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Error.cs` |

### OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28F

- **Signature**: `OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28F(OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`, `OpportunityId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FRequest` | `src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FRequest.cs` |
| `OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FError` | `src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FError.cs` |

### OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219C

- **Signature**: `OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219C(OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `OpportunityId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CRequest` | `src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CRequest.cs` |
| `OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError` | `src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError.cs` |

### OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205

- **Signature**: `OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205(OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Request` | `src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Request.cs` |
| `OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Error` | `src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Error.cs` |

### OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409

- **Signature**: `OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409(OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Request` | `src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Request.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Error` | `src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Error.cs` |

### OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315Ea

- **Signature**: `OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315Ea(OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`, `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaRequest` | `src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaRequest.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaError` | `src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaError.cs` |

### OpportunitiesDeleteOpportunityC205C3A0

- **Signature**: `OpportunitiesDeleteOpportunityC205C3A0(OpportunitiesDeleteOpportunityC205C3A0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OpportunitiesDeleteOpportunityC205C3A0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesDeleteOpportunityC205C3A0Request` | `src/Act/Requests/Opportunities/OpportunitiesDeleteOpportunityC205C3A0Request.cs` |
| `OpportunitiesDeleteOpportunityC205C3A0Error` | `src/Act/Errors/OpportunitiesDeleteOpportunityC205C3A0Error.cs` |

### OpportunitiesDeleteOpportunityProcess97684F2C

- **Signature**: `OpportunitiesDeleteOpportunityProcess97684F2C(OpportunitiesDeleteOpportunityProcess97684F2CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProcessId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OpportunitiesDeleteOpportunityProcess97684F2CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesDeleteOpportunityProcess97684F2CRequest` | `src/Act/Requests/Opportunities/OpportunitiesDeleteOpportunityProcess97684F2CRequest.cs` |
| `OpportunitiesDeleteOpportunityProcess97684F2CError` | `src/Act/Errors/OpportunitiesDeleteOpportunityProcess97684F2CError.cs` |

### OpportunitiesDeleteOpportunityProduct82B0765D

- **Signature**: `OpportunitiesDeleteOpportunityProduct82B0765D(OpportunitiesDeleteOpportunityProduct82B0765DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`, `ProductId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OpportunitiesDeleteOpportunityProduct82B0765DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesDeleteOpportunityProduct82B0765DRequest` | `src/Act/Requests/Opportunities/OpportunitiesDeleteOpportunityProduct82B0765DRequest.cs` |
| `OpportunitiesDeleteOpportunityProduct82B0765DError` | `src/Act/Errors/OpportunitiesDeleteOpportunityProduct82B0765DError.cs` |

### OpportunitiesDeleteOpportunityStageFbc359Ae

- **Signature**: `OpportunitiesDeleteOpportunityStageFbc359Ae(OpportunitiesDeleteOpportunityStageFbc359AeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StageId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<OpportunitiesDeleteOpportunityStageFbc359AeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesDeleteOpportunityStageFbc359AeRequest` | `src/Act/Requests/Opportunities/OpportunitiesDeleteOpportunityStageFbc359AeRequest.cs` |
| `OpportunitiesDeleteOpportunityStageFbc359AeError` | `src/Act/Errors/OpportunitiesDeleteOpportunityStageFbc359AeError.cs` |

### OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4Cf

- **Signature**: `OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4Cf(OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfRequest` | `src/Act/Requests/Opportunities/OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfRequest.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfError` | `src/Act/Errors/OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfError.cs` |

### OpportunitiesGetAssociatedOpportunitiesFromContactDfc33Eae

- **Signature**: `OpportunitiesGetAssociatedOpportunitiesFromContactDfc33Eae(OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeRequest` | `src/Act/Requests/Opportunities/OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeRequest.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeError` | `src/Act/Errors/OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeError.cs` |

### OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5

- **Signature**: `OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5(OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityName`, `Id`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Request` | `src/Act/Requests/Opportunities/OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Request.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Error` | `src/Act/Errors/OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Error.cs` |

### OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8

- **Signature**: `OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8(OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Request` | `src/Act/Requests/Opportunities/OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Request.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Error` | `src/Act/Errors/OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Error.cs` |

### OpportunitiesGetLookupBee648B9

- **Signature**: `OpportunitiesGetLookupBee648B9(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<RawError>` — **Case B**

### OpportunitiesGetOpportunitiesDc941A41

- **Signature**: `OpportunitiesGetOpportunitiesDc941A41(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesGetOpportunitiesDc941A41Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetOpportunitiesDc941A41Error` | `src/Act/Errors/OpportunitiesGetOpportunitiesDc941A41Error.cs` |

### OpportunitiesGetOpportunityAccessLevel8D67555D

- **Signature**: `OpportunitiesGetOpportunityAccessLevel8D67555D(OpportunitiesGetOpportunityAccessLevel8D67555DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `ActWebApiModelsContactsAccessLevel`
- **Error**: `ApiException<OpportunitiesGetOpportunityAccessLevel8D67555DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetOpportunityAccessLevel8D67555DRequest` | `src/Act/Requests/Opportunities/OpportunitiesGetOpportunityAccessLevel8D67555DRequest.cs` |
| `ActWebApiModelsContactsAccessLevel` | `src/Act/Models/ActWebApiModelsContactsAccessLevel.cs` |
| `OpportunitiesGetOpportunityAccessLevel8D67555DError` | `src/Act/Errors/OpportunitiesGetOpportunityAccessLevel8D67555DError.cs` |

### OpportunitiesGetOpportunityE0756909

- **Signature**: `OpportunitiesGetOpportunityE0756909(OpportunitiesGetOpportunityE0756909Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesGetOpportunityE0756909Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetOpportunityE0756909Request` | `src/Act/Requests/Opportunities/OpportunitiesGetOpportunityE0756909Request.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetOpportunityE0756909Error` | `src/Act/Errors/OpportunitiesGetOpportunityE0756909Error.cs` |

### OpportunitiesGetOpportunityListCda0Cd53

- **Signature**: `OpportunitiesGetOpportunityListCda0Cd53(OpportunitiesGetOpportunityListCda0Cd53Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Ids`
- **Query params (wire ← C#)**: `ids` ← `Ids`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesGetOpportunityListCda0Cd53Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetOpportunityListCda0Cd53Request` | `src/Act/Requests/Opportunities/OpportunitiesGetOpportunityListCda0Cd53Request.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetOpportunityListCda0Cd53Error` | `src/Act/Errors/OpportunitiesGetOpportunityListCda0Cd53Error.cs` |

### OpportunitiesGetOpportunityProcessD2Caf9Ee

- **Signature**: `OpportunitiesGetOpportunityProcessD2Caf9Ee(OpportunitiesGetOpportunityProcessD2Caf9EeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProcessId`
- **Returns**: `ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesGetOpportunityProcessD2Caf9EeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetOpportunityProcessD2Caf9EeRequest` | `src/Act/Requests/Opportunities/OpportunitiesGetOpportunityProcessD2Caf9EeRequest.cs` |
| `ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetOpportunityProcessD2Caf9EeError` | `src/Act/Errors/OpportunitiesGetOpportunityProcessD2Caf9EeError.cs` |

### OpportunitiesGetOpportunityProcesses5865E751

- **Signature**: `OpportunitiesGetOpportunityProcesses5865E751(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesGetOpportunityProcesses5865E751Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetOpportunityProcesses5865E751Error` | `src/Act/Errors/OpportunitiesGetOpportunityProcesses5865E751Error.cs` |

### OpportunitiesGetOpportunityProductB07Eb976

- **Signature**: `OpportunitiesGetOpportunityProductB07Eb976(OpportunitiesGetOpportunityProductB07Eb976Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`, `ProductId`
- **Returns**: `ActWebApiModelsOpportunitiesOpportunityProduct`
- **Error**: `ApiException<OpportunitiesGetOpportunityProductB07Eb976Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetOpportunityProductB07Eb976Request` | `src/Act/Requests/Opportunities/OpportunitiesGetOpportunityProductB07Eb976Request.cs` |
| `ActWebApiModelsOpportunitiesOpportunityProduct` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityProduct.cs` |
| `OpportunitiesGetOpportunityProductB07Eb976Error` | `src/Act/Errors/OpportunitiesGetOpportunityProductB07Eb976Error.cs` |

### OpportunitiesGetOpportunityProducts8E133Cee

- **Signature**: `OpportunitiesGetOpportunityProducts8E133Cee(OpportunitiesGetOpportunityProducts8E133CeeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityProduct>`
- **Error**: `ApiException<OpportunitiesGetOpportunityProducts8E133CeeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetOpportunityProducts8E133CeeRequest` | `src/Act/Requests/Opportunities/OpportunitiesGetOpportunityProducts8E133CeeRequest.cs` |
| `ActWebApiModelsOpportunitiesOpportunityProduct` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityProduct.cs` |
| `OpportunitiesGetOpportunityProducts8E133CeeError` | `src/Act/Errors/OpportunitiesGetOpportunityProducts8E133CeeError.cs` |

### OpportunitiesGetOpportunityStageAcc53B3A

- **Signature**: `OpportunitiesGetOpportunityStageAcc53B3A(OpportunitiesGetOpportunityStageAcc53B3ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StageId`
- **Returns**: `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesGetOpportunityStageAcc53B3AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetOpportunityStageAcc53B3ARequest` | `src/Act/Requests/Opportunities/OpportunitiesGetOpportunityStageAcc53B3ARequest.cs` |
| `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetOpportunityStageAcc53B3AError` | `src/Act/Errors/OpportunitiesGetOpportunityStageAcc53B3AError.cs` |

### OpportunitiesGetOpportunityStages6D9C2133

- **Signature**: `OpportunitiesGetOpportunityStages6D9C2133(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesGetOpportunityStages6D9C2133Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetOpportunityStages6D9C2133Error` | `src/Act/Errors/OpportunitiesGetOpportunityStages6D9C2133Error.cs` |

### OpportunitiesGetOpportunityStagesByProcessB86A73Fe

- **Signature**: `OpportunitiesGetOpportunityStagesByProcessB86A73Fe(OpportunitiesGetOpportunityStagesByProcessB86A73FeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProcessId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesGetOpportunityStagesByProcessB86A73FeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesGetOpportunityStagesByProcessB86A73FeRequest` | `src/Act/Requests/Opportunities/OpportunitiesGetOpportunityStagesByProcessB86A73FeRequest.cs` |
| `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs` |
| `OpportunitiesGetOpportunityStagesByProcessB86A73FeError` | `src/Act/Errors/OpportunitiesGetOpportunityStagesByProcessB86A73FeError.cs` |

### OpportunitiesPatchOpportunity254E3997

- **Signature**: `OpportunitiesPatchOpportunity254E3997(OpportunitiesPatchOpportunity254E3997Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesPatchOpportunity254E3997Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPatchOpportunity254E3997Request` | `src/Act/Requests/Opportunities/OpportunitiesPatchOpportunity254E3997Request.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesStageVariantVthvwc` | `src/Act/Models/ActWebApiModelsOpportunitiesStageVariantVthvwc.cs` |
| `StatusOpen` | `src/Act/Models/Enums/StatusOpen.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPatchOpportunity254E3997Error` | `src/Act/Errors/OpportunitiesPatchOpportunity254E3997Error.cs` |

### OpportunitiesPatchOpportunityProcess06A5Ec19

- **Signature**: `OpportunitiesPatchOpportunityProcess06A5Ec19(OpportunitiesPatchOpportunityProcess06A5Ec19Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProcessId`
- **Returns**: `ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesPatchOpportunityProcess06A5Ec19Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPatchOpportunityProcess06A5Ec19Request` | `src/Act/Requests/Opportunities/OpportunitiesPatchOpportunityProcess06A5Ec19Request.cs` |
| `StatusActWebApiGroupsApi` | `src/Act/Models/Enums/StatusActWebApiGroupsApi.cs` |
| `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs` |
| `ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPatchOpportunityProcess06A5Ec19Error` | `src/Act/Errors/OpportunitiesPatchOpportunityProcess06A5Ec19Error.cs` |

### OpportunitiesPatchOpportunityProduct647E55Bb

- **Signature**: `OpportunitiesPatchOpportunityProduct647E55Bb(OpportunitiesPatchOpportunityProduct647E55BbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityIdTemplate`, `ProductIdTemplate`
- **Returns**: `ActWebApiModelsOpportunitiesOpportunityProduct`
- **Error**: `ApiException<OpportunitiesPatchOpportunityProduct647E55BbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPatchOpportunityProduct647E55BbRequest` | `src/Act/Requests/Opportunities/OpportunitiesPatchOpportunityProduct647E55BbRequest.cs` |
| `ActWebApiModelsOpportunitiesOpportunityProduct` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityProduct.cs` |
| `OpportunitiesPatchOpportunityProduct647E55BbError` | `src/Act/Errors/OpportunitiesPatchOpportunityProduct647E55BbError.cs` |

### OpportunitiesPatchOpportunityStage33Fd1F55

- **Signature**: `OpportunitiesPatchOpportunityStage33Fd1F55(OpportunitiesPatchOpportunityStage33Fd1F55Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StageId`
- **Returns**: `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesPatchOpportunityStage33Fd1F55Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPatchOpportunityStage33Fd1F55Request` | `src/Act/Requests/Opportunities/OpportunitiesPatchOpportunityStage33Fd1F55Request.cs` |
| `ActWebApiModelsOpportunitiesProcessVariantAziqqt` | `src/Act/Models/ActWebApiModelsOpportunitiesProcessVariantAziqqt.cs` |
| `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPatchOpportunityStage33Fd1F55Error` | `src/Act/Errors/OpportunitiesPatchOpportunityStage33Fd1F55Error.cs` |

### OpportunitiesPostOpportunityA5Efcd6E

- **Signature**: `OpportunitiesPostOpportunityA5Efcd6E(OpportunitiesPostOpportunityA5Efcd6ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesPostOpportunityA5Efcd6EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPostOpportunityA5Efcd6ERequest` | `src/Act/Requests/Opportunities/OpportunitiesPostOpportunityA5Efcd6ERequest.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesStageVariantVthvwc` | `src/Act/Models/ActWebApiModelsOpportunitiesStageVariantVthvwc.cs` |
| `StatusOpen` | `src/Act/Models/Enums/StatusOpen.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPostOpportunityA5Efcd6EError` | `src/Act/Errors/OpportunitiesPostOpportunityA5Efcd6EError.cs` |

### OpportunitiesPostOpportunityProcess4F592A0C

- **Signature**: `OpportunitiesPostOpportunityProcess4F592A0C(OpportunitiesPostOpportunityProcess4F592A0CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsOpportunitiesProcessRequest`
- **Error**: `ApiException<OpportunitiesPostOpportunityProcess4F592A0CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPostOpportunityProcess4F592A0CRequest` | `src/Act/Requests/Opportunities/OpportunitiesPostOpportunityProcess4F592A0CRequest.cs` |
| `StatusVariantHzilgy` | `src/Act/Models/Enums/StatusVariantHzilgy.cs` |
| `ActWebApiModelsOpportunitiesStageInfo` | `src/Act/Models/ActWebApiModelsOpportunitiesStageInfo.cs` |
| `ActWebApiModelsOpportunitiesProcessRequest` | `src/Act/Models/ActWebApiModelsOpportunitiesProcessRequest.cs` |
| `OpportunitiesPostOpportunityProcess4F592A0CError` | `src/Act/Errors/OpportunitiesPostOpportunityProcess4F592A0CError.cs` |

### OpportunitiesPostOpportunityProduct128Dc173

- **Signature**: `OpportunitiesPostOpportunityProduct128Dc173(OpportunitiesPostOpportunityProduct128Dc173Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityIdTemplate`
- **Returns**: `ActWebApiModelsOpportunitiesOpportunityProduct`
- **Error**: `ApiException<OpportunitiesPostOpportunityProduct128Dc173Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPostOpportunityProduct128Dc173Request` | `src/Act/Requests/Opportunities/OpportunitiesPostOpportunityProduct128Dc173Request.cs` |
| `ActWebApiModelsOpportunitiesOpportunityProduct` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityProduct.cs` |
| `OpportunitiesPostOpportunityProduct128Dc173Error` | `src/Act/Errors/OpportunitiesPostOpportunityProduct128Dc173Error.cs` |

### OpportunitiesPostOpportunityStageB14F6438

- **Signature**: `OpportunitiesPostOpportunityStageB14F6438(OpportunitiesPostOpportunityStageB14F6438Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProcessId`
- **Returns**: `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesPostOpportunityStageB14F6438Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPostOpportunityStageB14F6438Request` | `src/Act/Requests/Opportunities/OpportunitiesPostOpportunityStageB14F6438Request.cs` |
| `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPostOpportunityStageB14F6438Error` | `src/Act/Errors/OpportunitiesPostOpportunityStageB14F6438Error.cs` |

### OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979

- **Signature**: `OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979(OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Request` | `src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Error` | `src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Error.cs` |

### OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2

- **Signature**: `OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2(OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`, `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Request` | `src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Request.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Error` | `src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Error.cs` |

### OpportunitiesPutAssociatedOpportunitiesToContact11F1253C

- **Signature**: `OpportunitiesPutAssociatedOpportunitiesToContact11F1253C(OpportunitiesPutAssociatedOpportunitiesToContact11F1253CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesPutAssociatedOpportunitiesToContact11F1253CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutAssociatedOpportunitiesToContact11F1253CRequest` | `src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToContact11F1253CRequest.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPutAssociatedOpportunitiesToContact11F1253CError` | `src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToContact11F1253CError.cs` |

### OpportunitiesPutAssociatedOpportunitiesToContactA692E128

- **Signature**: `OpportunitiesPutAssociatedOpportunitiesToContactA692E128(OpportunitiesPutAssociatedOpportunitiesToContactA692E128Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesPutAssociatedOpportunitiesToContactA692E128Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutAssociatedOpportunitiesToContactA692E128Request` | `src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToContactA692E128Request.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPutAssociatedOpportunitiesToContactA692E128Error` | `src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToContactA692E128Error.cs` |

### OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015

- **Signature**: `OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015(OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Query params (wire ← C#)**: `phoneFormat` ← `PhoneFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Request` | `src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Request.cs` |
| `PhoneFormat` | `src/Act/Models/Enums/PhoneFormat.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Error` | `src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Error.cs` |

### OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251D

- **Signature**: `OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251D(OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`, `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>`
- **Error**: `ApiException<OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DRequest` | `src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DRequest.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DError` | `src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DError.cs` |

### OpportunitiesPutOpportunityA7A0Ec30

- **Signature**: `OpportunitiesPutOpportunityA7A0Ec30(OpportunitiesPutOpportunityA7A0Ec30Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesPutOpportunityA7A0Ec30Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutOpportunityA7A0Ec30Request` | `src/Act/Requests/Opportunities/OpportunitiesPutOpportunityA7A0Ec30Request.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesStageVariantVthvwc` | `src/Act/Models/ActWebApiModelsOpportunitiesStageVariantVthvwc.cs` |
| `StatusOpen` | `src/Act/Models/Enums/StatusOpen.cs` |
| `ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPutOpportunityA7A0Ec30Error` | `src/Act/Errors/OpportunitiesPutOpportunityA7A0Ec30Error.cs` |

### OpportunitiesPutOpportunityAccessors9206D7E6

- **Signature**: `OpportunitiesPutOpportunityAccessors9206D7E6(OpportunitiesPutOpportunityAccessors9206D7E6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `ActWebApiModelsContactsAccessLevel`
- **Error**: `ApiException<OpportunitiesPutOpportunityAccessors9206D7E6Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutOpportunityAccessors9206D7E6Request` | `src/Act/Requests/Opportunities/OpportunitiesPutOpportunityAccessors9206D7E6Request.cs` |
| `TypeEnum` | `src/Act/Models/Enums/TypeEnum.cs` |
| `ActWebApiModelsUsersAccessor` | `src/Act/Models/ActWebApiModelsUsersAccessor.cs` |
| `ActWebApiModelsContactsAccessLevel` | `src/Act/Models/ActWebApiModelsContactsAccessLevel.cs` |
| `OpportunitiesPutOpportunityAccessors9206D7E6Error` | `src/Act/Errors/OpportunitiesPutOpportunityAccessors9206D7E6Error.cs` |

### OpportunitiesPutOpportunityProcess2391Cbff

- **Signature**: `OpportunitiesPutOpportunityProcess2391Cbff(OpportunitiesPutOpportunityProcess2391CbffRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProcessId`
- **Returns**: `ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesPutOpportunityProcess2391CbffError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutOpportunityProcess2391CbffRequest` | `src/Act/Requests/Opportunities/OpportunitiesPutOpportunityProcess2391CbffRequest.cs` |
| `StatusActWebApiGroupsApi` | `src/Act/Models/Enums/StatusActWebApiGroupsApi.cs` |
| `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs` |
| `ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPutOpportunityProcess2391CbffError` | `src/Act/Errors/OpportunitiesPutOpportunityProcess2391CbffError.cs` |

### OpportunitiesPutOpportunityProduct9E7Ea7C6

- **Signature**: `OpportunitiesPutOpportunityProduct9E7Ea7C6(OpportunitiesPutOpportunityProduct9E7Ea7C6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityIdTemplate`, `ProductIdTemplate`
- **Returns**: `ActWebApiModelsOpportunitiesOpportunityProduct`
- **Error**: `ApiException<OpportunitiesPutOpportunityProduct9E7Ea7C6Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutOpportunityProduct9E7Ea7C6Request` | `src/Act/Requests/Opportunities/OpportunitiesPutOpportunityProduct9E7Ea7C6Request.cs` |
| `ActWebApiModelsOpportunitiesOpportunityProduct` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunityProduct.cs` |
| `OpportunitiesPutOpportunityProduct9E7Ea7C6Error` | `src/Act/Errors/OpportunitiesPutOpportunityProduct9E7Ea7C6Error.cs` |

### OpportunitiesPutOpportunityStageC1A3196D

- **Signature**: `OpportunitiesPutOpportunityStageC1A3196D(OpportunitiesPutOpportunityStageC1A3196DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `StageId`
- **Returns**: `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi`
- **Error**: `ApiException<OpportunitiesPutOpportunityStageC1A3196DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OpportunitiesPutOpportunityStageC1A3196DRequest` | `src/Act/Requests/Opportunities/OpportunitiesPutOpportunityStageC1A3196DRequest.cs` |
| `ActWebApiModelsOpportunitiesProcessVariantAziqqt` | `src/Act/Models/ActWebApiModelsOpportunitiesProcessVariantAziqqt.cs` |
| `ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi` | `src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs` |
| `OpportunitiesPutOpportunityStageC1A3196DError` | `src/Act/Errors/OpportunitiesPutOpportunityStageC1A3196DError.cs` |

