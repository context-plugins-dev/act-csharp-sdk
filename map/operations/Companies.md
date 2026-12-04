<!-- Generated file — do not edit; regenerated with the SDK. -->

# Companies — operations

Accessor: `client.Companies` · Source: `src/Act/Api/Companies.cs` · 23 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CompaniesDeleteAssociatedCompaniesFromContactE46F5427

- **Signature**: `CompaniesDeleteAssociatedCompaniesFromContactE46F5427(CompaniesDeleteAssociatedCompaniesFromContactE46F5427Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CompaniesDeleteAssociatedCompaniesFromContactE46F5427Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesDeleteAssociatedCompaniesFromContactE46F5427Request` | `src/Act/Requests/Companies/CompaniesDeleteAssociatedCompaniesFromContactE46F5427Request.cs` |
| `CompaniesDeleteAssociatedCompaniesFromContactE46F5427Error` | `src/Act/Errors/CompaniesDeleteAssociatedCompaniesFromContactE46F5427Error.cs` |

### CompaniesDeleteAssociatedCompaniesFromContactF2Baec23

- **Signature**: `CompaniesDeleteAssociatedCompaniesFromContactF2Baec23(CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `CompanyId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Request` | `src/Act/Requests/Companies/CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Request.cs` |
| `CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Error` | `src/Act/Errors/CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Error.cs` |

### CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037

- **Signature**: `CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037(CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`, `CompanyId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Request` | `src/Act/Requests/Companies/CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Request.cs` |
| `CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Error` | `src/Act/Errors/CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Error.cs` |

### CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000

- **Signature**: `CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000(CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Request` | `src/Act/Requests/Companies/CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Request.cs` |
| `CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Error` | `src/Act/Errors/CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Error.cs` |

### CompaniesDeleteCompanyB5D7C6B0

- **Signature**: `CompaniesDeleteCompanyB5D7C6B0(CompaniesDeleteCompanyB5D7C6B0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<CompaniesDeleteCompanyB5D7C6B0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesDeleteCompanyB5D7C6B0Request` | `src/Act/Requests/Companies/CompaniesDeleteCompanyB5D7C6B0Request.cs` |
| `CompaniesDeleteCompanyB5D7C6B0Error` | `src/Act/Errors/CompaniesDeleteCompanyB5D7C6B0Error.cs` |

### CompaniesGetAssociatedCompaniesByContact87388C7A

- **Signature**: `CompaniesGetAssociatedCompaniesByContact87388C7A(CompaniesGetAssociatedCompaniesByContact87388C7ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `IReadOnlyList<ActWebApiModelsCompaniesCompany>`
- **Error**: `ApiException<CompaniesGetAssociatedCompaniesByContact87388C7AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesGetAssociatedCompaniesByContact87388C7ARequest` | `src/Act/Requests/Companies/CompaniesGetAssociatedCompaniesByContact87388C7ARequest.cs` |
| `ActWebApiModelsCompaniesCompany` | `src/Act/Models/ActWebApiModelsCompaniesCompany.cs` |
| `CompaniesGetAssociatedCompaniesByContact87388C7AError` | `src/Act/Errors/CompaniesGetAssociatedCompaniesByContact87388C7AError.cs` |

### CompaniesGetAssociatedCompaniesFromActivity67Cdae40

- **Signature**: `CompaniesGetAssociatedCompaniesFromActivity67Cdae40(CompaniesGetAssociatedCompaniesFromActivity67Cdae40Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActivityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsCompaniesCompany>`
- **Error**: `ApiException<CompaniesGetAssociatedCompaniesFromActivity67Cdae40Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesGetAssociatedCompaniesFromActivity67Cdae40Request` | `src/Act/Requests/Companies/CompaniesGetAssociatedCompaniesFromActivity67Cdae40Request.cs` |
| `ActWebApiModelsCompaniesCompany` | `src/Act/Models/ActWebApiModelsCompaniesCompany.cs` |
| `CompaniesGetAssociatedCompaniesFromActivity67Cdae40Error` | `src/Act/Errors/CompaniesGetAssociatedCompaniesFromActivity67Cdae40Error.cs` |

### CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475

- **Signature**: `CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475(CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityName`, `Id`
- **Returns**: `IReadOnlyList<ActWebApiModelsCompaniesCompany>`
- **Error**: `ApiException<CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Request` | `src/Act/Requests/Companies/CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Request.cs` |
| `ActWebApiModelsCompaniesCompany` | `src/Act/Models/ActWebApiModelsCompaniesCompany.cs` |
| `CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Error` | `src/Act/Errors/CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Error.cs` |

### CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85

- **Signature**: `CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85(CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsCompaniesCompany>`
- **Error**: `ApiException<CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Request` | `src/Act/Requests/Companies/CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Request.cs` |
| `ActWebApiModelsCompaniesCompany` | `src/Act/Models/ActWebApiModelsCompaniesCompany.cs` |
| `CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Error` | `src/Act/Errors/CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Error.cs` |

### CompaniesGetCompaniesBf3259E6

- **Signature**: `CompaniesGetCompaniesBf3259E6(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsCompaniesCompany>`
- **Error**: `ApiException<CompaniesGetCompaniesBf3259E6Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsCompaniesCompany` | `src/Act/Models/ActWebApiModelsCompaniesCompany.cs` |
| `CompaniesGetCompaniesBf3259E6Error` | `src/Act/Errors/CompaniesGetCompaniesBf3259E6Error.cs` |

### CompaniesGetCompanyAc884Df5

- **Signature**: `CompaniesGetCompanyAc884Df5(CompaniesGetCompanyAc884Df5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Returns**: `ActWebApiModelsCompaniesCompany`
- **Error**: `ApiException<CompaniesGetCompanyAc884Df5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesGetCompanyAc884Df5Request` | `src/Act/Requests/Companies/CompaniesGetCompanyAc884Df5Request.cs` |
| `ActWebApiModelsCompaniesCompany` | `src/Act/Models/ActWebApiModelsCompaniesCompany.cs` |
| `CompaniesGetCompanyAc884Df5Error` | `src/Act/Errors/CompaniesGetCompanyAc884Df5Error.cs` |

### CompaniesGetCompanyAccessLevelBbd21Bbe

- **Signature**: `CompaniesGetCompanyAccessLevelBbd21Bbe(CompaniesGetCompanyAccessLevelBbd21BbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Returns**: `ActWebApiModelsContactsAccessLevel`
- **Error**: `ApiException<CompaniesGetCompanyAccessLevelBbd21BbeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesGetCompanyAccessLevelBbd21BbeRequest` | `src/Act/Requests/Companies/CompaniesGetCompanyAccessLevelBbd21BbeRequest.cs` |
| `ActWebApiModelsContactsAccessLevel` | `src/Act/Models/ActWebApiModelsContactsAccessLevel.cs` |
| `CompaniesGetCompanyAccessLevelBbd21BbeError` | `src/Act/Errors/CompaniesGetCompanyAccessLevelBbd21BbeError.cs` |

### CompaniesGetCompanyDivisionsE369E41D

- **Signature**: `CompaniesGetCompanyDivisionsE369E41D(CompaniesGetCompanyDivisionsE369E41DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Returns**: `IReadOnlyList<ActWebApiModelsCompaniesSubCompany>`
- **Error**: `ApiException<CompaniesGetCompanyDivisionsE369E41DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesGetCompanyDivisionsE369E41DRequest` | `src/Act/Requests/Companies/CompaniesGetCompanyDivisionsE369E41DRequest.cs` |
| `ActWebApiModelsCompaniesSubCompany` | `src/Act/Models/ActWebApiModelsCompaniesSubCompany.cs` |
| `CompaniesGetCompanyDivisionsE369E41DError` | `src/Act/Errors/CompaniesGetCompanyDivisionsE369E41DError.cs` |

### CompaniesGetCompanyWebInfo45513234

- **Signature**: `CompaniesGetCompanyWebInfo45513234(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsUsersWebInfo>`
- **Error**: `ApiException<CompaniesGetCompanyWebInfo45513234Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsUsersWebInfo` | `src/Act/Models/ActWebApiModelsUsersWebInfo.cs` |
| `CompaniesGetCompanyWebInfo45513234Error` | `src/Act/Errors/CompaniesGetCompanyWebInfo45513234Error.cs` |

### CompaniesPatchCompany316D8304

- **Signature**: `CompaniesPatchCompany316D8304(CompaniesPatchCompany316D8304Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Returns**: `ActWebApiModelsCompaniesCompany`
- **Error**: `ApiException<CompaniesPatchCompany316D8304Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesPatchCompany316D8304Request` | `src/Act/Requests/Companies/CompaniesPatchCompany316D8304Request.cs` |
| `ActWebApiModelsAddressVariantSuwimi` | `src/Act/Models/ActWebApiModelsAddressVariantSuwimi.cs` |
| `ActWebApiModelsAddressVariantWxdvxv` | `src/Act/Models/ActWebApiModelsAddressVariantWxdvxv.cs` |
| `ActWebApiModelsAddressVariantUbgfaa` | `src/Act/Models/ActWebApiModelsAddressVariantUbgfaa.cs` |
| `ActWebApiModelsCompaniesCompany` | `src/Act/Models/ActWebApiModelsCompaniesCompany.cs` |
| `CompaniesPatchCompany316D8304Error` | `src/Act/Errors/CompaniesPatchCompany316D8304Error.cs` |

### CompaniesPostCompany6941Acd1

- **Signature**: `CompaniesPostCompany6941Acd1(CompaniesPostCompany6941Acd1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsCompaniesCompany`
- **Error**: `ApiException<CompaniesPostCompany6941Acd1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesPostCompany6941Acd1Request` | `src/Act/Requests/Companies/CompaniesPostCompany6941Acd1Request.cs` |
| `ActWebApiModelsAddressVariantSuwimi` | `src/Act/Models/ActWebApiModelsAddressVariantSuwimi.cs` |
| `ActWebApiModelsAddressVariantWxdvxv` | `src/Act/Models/ActWebApiModelsAddressVariantWxdvxv.cs` |
| `ActWebApiModelsAddressVariantUbgfaa` | `src/Act/Models/ActWebApiModelsAddressVariantUbgfaa.cs` |
| `ActWebApiModelsCompaniesCompany` | `src/Act/Models/ActWebApiModelsCompaniesCompany.cs` |
| `CompaniesPostCompany6941Acd1Error` | `src/Act/Errors/CompaniesPostCompany6941Acd1Error.cs` |

### CompaniesPutAssociatedCompaniesToContact49B35Db0

- **Signature**: `CompaniesPutAssociatedCompaniesToContact49B35Db0(CompaniesPutAssociatedCompaniesToContact49B35Db0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `CompanyId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContact>`
- **Error**: `ApiException<CompaniesPutAssociatedCompaniesToContact49B35Db0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesPutAssociatedCompaniesToContact49B35Db0Request` | `src/Act/Requests/Companies/CompaniesPutAssociatedCompaniesToContact49B35Db0Request.cs` |
| `ActWebApiModelsContactsContact` | `src/Act/Models/ActWebApiModelsContactsContact.cs` |
| `CompaniesPutAssociatedCompaniesToContact49B35Db0Error` | `src/Act/Errors/CompaniesPutAssociatedCompaniesToContact49B35Db0Error.cs` |

### CompaniesPutAssociatedCompaniesToContactB13F22Ef

- **Signature**: `CompaniesPutAssociatedCompaniesToContactB13F22Ef(CompaniesPutAssociatedCompaniesToContactB13F22EfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContact>`
- **Error**: `ApiException<CompaniesPutAssociatedCompaniesToContactB13F22EfError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesPutAssociatedCompaniesToContactB13F22EfRequest` | `src/Act/Requests/Companies/CompaniesPutAssociatedCompaniesToContactB13F22EfRequest.cs` |
| `ActWebApiModelsContactsContact` | `src/Act/Models/ActWebApiModelsContactsContact.cs` |
| `CompaniesPutAssociatedCompaniesToContactB13F22EfError` | `src/Act/Errors/CompaniesPutAssociatedCompaniesToContactB13F22EfError.cs` |

### CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2

- **Signature**: `CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2(CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContact>`
- **Error**: `ApiException<CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Request` | `src/Act/Requests/Companies/CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Request.cs` |
| `ActWebApiModelsContactsContact` | `src/Act/Models/ActWebApiModelsContactsContact.cs` |
| `CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Error` | `src/Act/Errors/CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Error.cs` |

### CompaniesPutAssociatedCompaniesToOpportunityD9F284C2

- **Signature**: `CompaniesPutAssociatedCompaniesToOpportunityD9F284C2(CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`, `CompanyId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContact>`
- **Error**: `ApiException<CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Request` | `src/Act/Requests/Companies/CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Request.cs` |
| `ActWebApiModelsContactsContact` | `src/Act/Models/ActWebApiModelsContactsContact.cs` |
| `CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Error` | `src/Act/Errors/CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Error.cs` |

### CompaniesPutCompanyA1350C65

- **Signature**: `CompaniesPutCompanyA1350C65(CompaniesPutCompanyA1350C65Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Returns**: `ActWebApiModelsCompaniesCompany`
- **Error**: `ApiException<CompaniesPutCompanyA1350C65Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesPutCompanyA1350C65Request` | `src/Act/Requests/Companies/CompaniesPutCompanyA1350C65Request.cs` |
| `ActWebApiModelsAddressVariantSuwimi` | `src/Act/Models/ActWebApiModelsAddressVariantSuwimi.cs` |
| `ActWebApiModelsAddressVariantWxdvxv` | `src/Act/Models/ActWebApiModelsAddressVariantWxdvxv.cs` |
| `ActWebApiModelsAddressVariantUbgfaa` | `src/Act/Models/ActWebApiModelsAddressVariantUbgfaa.cs` |
| `ActWebApiModelsCompaniesCompany` | `src/Act/Models/ActWebApiModelsCompaniesCompany.cs` |
| `CompaniesPutCompanyA1350C65Error` | `src/Act/Errors/CompaniesPutCompanyA1350C65Error.cs` |

### CompaniesPutCompanyAccessorsF48F95Ca

- **Signature**: `CompaniesPutCompanyAccessorsF48F95Ca(CompaniesPutCompanyAccessorsF48F95CaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Returns**: `ActWebApiModelsContactsAccessLevel`
- **Error**: `ApiException<CompaniesPutCompanyAccessorsF48F95CaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesPutCompanyAccessorsF48F95CaRequest` | `src/Act/Requests/Companies/CompaniesPutCompanyAccessorsF48F95CaRequest.cs` |
| `TypeEnum` | `src/Act/Models/Enums/TypeEnum.cs` |
| `ActWebApiModelsUsersAccessor` | `src/Act/Models/ActWebApiModelsUsersAccessor.cs` |
| `ActWebApiModelsContactsAccessLevel` | `src/Act/Models/ActWebApiModelsContactsAccessLevel.cs` |
| `CompaniesPutCompanyAccessorsF48F95CaError` | `src/Act/Errors/CompaniesPutCompanyAccessorsF48F95CaError.cs` |

### CompaniesPutCompanyWebInfo3631Acf6

- **Signature**: `CompaniesPutCompanyWebInfo3631Acf6(CompaniesPutCompanyWebInfo3631Acf6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`, `LinkId`
- **Returns**: `ActWebApiModelsContactsAccessLevel`
- **Error**: `ApiException<CompaniesPutCompanyWebInfo3631Acf6Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompaniesPutCompanyWebInfo3631Acf6Request` | `src/Act/Requests/Companies/CompaniesPutCompanyWebInfo3631Acf6Request.cs` |
| `ActWebApiModelsContactsAccessLevel` | `src/Act/Models/ActWebApiModelsContactsAccessLevel.cs` |
| `CompaniesPutCompanyWebInfo3631Acf6Error` | `src/Act/Errors/CompaniesPutCompanyWebInfo3631Acf6Error.cs` |

