<!-- Generated file — do not edit; regenerated with the SDK. -->

# Groups — operations

Accessor: `client.Groups` · Source: `src/Act/Api/Groups.cs` · 29 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GroupsDeleteAssociatedGroupsFromContactCfef8Edf

- **Signature**: `GroupsDeleteAssociatedGroupsFromContactCfef8Edf(GroupsDeleteAssociatedGroupsFromContactCfef8EdfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GroupsDeleteAssociatedGroupsFromContactCfef8EdfError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsDeleteAssociatedGroupsFromContactCfef8EdfRequest` | `src/Act/Requests/Groups/GroupsDeleteAssociatedGroupsFromContactCfef8EdfRequest.cs` |
| `GroupsDeleteAssociatedGroupsFromContactCfef8EdfError` | `src/Act/Errors/GroupsDeleteAssociatedGroupsFromContactCfef8EdfError.cs` |

### GroupsDeleteAssociatedGroupsFromContactD64A54E1

- **Signature**: `GroupsDeleteAssociatedGroupsFromContactD64A54E1(GroupsDeleteAssociatedGroupsFromContactD64A54E1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `GroupId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GroupsDeleteAssociatedGroupsFromContactD64A54E1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsDeleteAssociatedGroupsFromContactD64A54E1Request` | `src/Act/Requests/Groups/GroupsDeleteAssociatedGroupsFromContactD64A54E1Request.cs` |
| `GroupsDeleteAssociatedGroupsFromContactD64A54E1Error` | `src/Act/Errors/GroupsDeleteAssociatedGroupsFromContactD64A54E1Error.cs` |

### GroupsDeleteAssociatedGroupsFromOpportunity4A000B6E

- **Signature**: `GroupsDeleteAssociatedGroupsFromOpportunity4A000B6E(GroupsDeleteAssociatedGroupsFromOpportunity4A000B6ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GroupsDeleteAssociatedGroupsFromOpportunity4A000B6EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsDeleteAssociatedGroupsFromOpportunity4A000B6ERequest` | `src/Act/Requests/Groups/GroupsDeleteAssociatedGroupsFromOpportunity4A000B6ERequest.cs` |
| `GroupsDeleteAssociatedGroupsFromOpportunity4A000B6EError` | `src/Act/Errors/GroupsDeleteAssociatedGroupsFromOpportunity4A000B6EError.cs` |

### GroupsDeleteAssociatedGroupsFromOpportunity678469A3

- **Signature**: `GroupsDeleteAssociatedGroupsFromOpportunity678469A3(GroupsDeleteAssociatedGroupsFromOpportunity678469A3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`, `GroupId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GroupsDeleteAssociatedGroupsFromOpportunity678469A3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsDeleteAssociatedGroupsFromOpportunity678469A3Request` | `src/Act/Requests/Groups/GroupsDeleteAssociatedGroupsFromOpportunity678469A3Request.cs` |
| `GroupsDeleteAssociatedGroupsFromOpportunity678469A3Error` | `src/Act/Errors/GroupsDeleteAssociatedGroupsFromOpportunity678469A3Error.cs` |

### GroupsDeleteGroup26D17601

- **Signature**: `GroupsDeleteGroup26D17601(GroupsDeleteGroup26D17601Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<GroupsDeleteGroup26D17601Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsDeleteGroup26D17601Request` | `src/Act/Requests/Groups/GroupsDeleteGroup26D17601Request.cs` |
| `GroupsDeleteGroup26D17601Error` | `src/Act/Errors/GroupsDeleteGroup26D17601Error.cs` |

### GroupsGetAssociatedGroupsFromContact584D5498

- **Signature**: `GroupsGetAssociatedGroupsFromContact584D5498(GroupsGetAssociatedGroupsFromContact584D5498Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `IReadOnlyList<ActWebApiModelsGroupsGroup>`
- **Error**: `ApiException<GroupsGetAssociatedGroupsFromContact584D5498Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsGetAssociatedGroupsFromContact584D5498Request` | `src/Act/Requests/Groups/GroupsGetAssociatedGroupsFromContact584D5498Request.cs` |
| `ActWebApiModelsGroupsGroup` | `src/Act/Models/ActWebApiModelsGroupsGroup.cs` |
| `GroupsGetAssociatedGroupsFromContact584D5498Error` | `src/Act/Errors/GroupsGetAssociatedGroupsFromContact584D5498Error.cs` |

### GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3

- **Signature**: `GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3(GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EntityName`, `Id`
- **Returns**: `IReadOnlyList<ActWebApiModelsGroupsGroup>`
- **Error**: `ApiException<GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Request` | `src/Act/Requests/Groups/GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Request.cs` |
| `ActWebApiModelsGroupsGroup` | `src/Act/Models/ActWebApiModelsGroupsGroup.cs` |
| `GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Error` | `src/Act/Errors/GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Error.cs` |

### GroupsGetAssociatedGroupsFromGroup163D567E

- **Signature**: `GroupsGetAssociatedGroupsFromGroup163D567E(GroupsGetAssociatedGroupsFromGroup163D567ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `IReadOnlyList<ActWebApiModelsGroupsGroup>`
- **Error**: `ApiException<GroupsGetAssociatedGroupsFromGroup163D567EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsGetAssociatedGroupsFromGroup163D567ERequest` | `src/Act/Requests/Groups/GroupsGetAssociatedGroupsFromGroup163D567ERequest.cs` |
| `ActWebApiModelsGroupsGroup` | `src/Act/Models/ActWebApiModelsGroupsGroup.cs` |
| `GroupsGetAssociatedGroupsFromGroup163D567EError` | `src/Act/Errors/GroupsGetAssociatedGroupsFromGroup163D567EError.cs` |

### GroupsGetAssociatedGroupsFromOpportunityB7851Ae9

- **Signature**: `GroupsGetAssociatedGroupsFromOpportunityB7851Ae9(GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsGroupsGroup>`
- **Error**: `ApiException<GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Request` | `src/Act/Requests/Groups/GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Request.cs` |
| `ActWebApiModelsGroupsGroup` | `src/Act/Models/ActWebApiModelsGroupsGroup.cs` |
| `GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Error` | `src/Act/Errors/GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Error.cs` |

### GroupsGetDynamicListCriteria02B7B98D

- **Signature**: `GroupsGetDynamicListCriteria02B7B98D(GroupsGetDynamicListCriteria02B7B98DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ListId`
- **Returns**: `IReadOnlyList<ActWebApiModelsListsCriteria>`
- **Error**: `ApiException<GroupsGetDynamicListCriteria02B7B98DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsGetDynamicListCriteria02B7B98DRequest` | `src/Act/Requests/Groups/GroupsGetDynamicListCriteria02B7B98DRequest.cs` |
| `ActWebApiModelsListsCriteria` | `src/Act/Models/ActWebApiModelsListsCriteria.cs` |
| `GroupsGetDynamicListCriteria02B7B98DError` | `src/Act/Errors/GroupsGetDynamicListCriteria02B7B98DError.cs` |

### GroupsGetDynamicListCriteriaMetadata5F31C879

- **Signature**: `GroupsGetDynamicListCriteriaMetadata5F31C879(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsListsDynamicListMetadata>`
- **Error**: `ApiException<GroupsGetDynamicListCriteriaMetadata5F31C879Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsListsDynamicListMetadata` | `src/Act/Models/ActWebApiModelsListsDynamicListMetadata.cs` |
| `GroupsGetDynamicListCriteriaMetadata5F31C879Error` | `src/Act/Errors/GroupsGetDynamicListCriteriaMetadata5F31C879Error.cs` |

### GroupsGetDynamicListCriteriaOperators199Db107

- **Signature**: `GroupsGetDynamicListCriteriaOperators199Db107(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>`
- **Error**: `ApiException<GroupsGetDynamicListCriteriaOperators199Db107Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsGetDynamicListCriteriaOperators199Db107Error` | `src/Act/Errors/GroupsGetDynamicListCriteriaOperators199Db107Error.cs` |

### GroupsGetGroupAccessLevel907B2362

- **Signature**: `GroupsGetGroupAccessLevel907B2362(GroupsGetGroupAccessLevel907B2362Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `ActWebApiModelsContactsAccessLevel`
- **Error**: `ApiException<GroupsGetGroupAccessLevel907B2362Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsGetGroupAccessLevel907B2362Request` | `src/Act/Requests/Groups/GroupsGetGroupAccessLevel907B2362Request.cs` |
| `ActWebApiModelsContactsAccessLevel` | `src/Act/Models/ActWebApiModelsContactsAccessLevel.cs` |
| `GroupsGetGroupAccessLevel907B2362Error` | `src/Act/Errors/GroupsGetGroupAccessLevel907B2362Error.cs` |

### GroupsGetGroups99Bf0A48

- **Signature**: `GroupsGetGroups99Bf0A48(GroupsGetGroups99Bf0A48Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `ActWebApiModelsGroupsGroup`
- **Error**: `ApiException<GroupsGetGroups99Bf0A48Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsGetGroups99Bf0A48Request` | `src/Act/Requests/Groups/GroupsGetGroups99Bf0A48Request.cs` |
| `ActWebApiModelsGroupsGroup` | `src/Act/Models/ActWebApiModelsGroupsGroup.cs` |
| `GroupsGetGroups99Bf0A48Error` | `src/Act/Errors/GroupsGetGroups99Bf0A48Error.cs` |

### GroupsGetGroupsDd9B20F4

- **Signature**: `GroupsGetGroupsDd9B20F4(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsGroupsGroup>`
- **Error**: `ApiException<GroupsGetGroupsDd9B20F4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsGroupsGroup` | `src/Act/Models/ActWebApiModelsGroupsGroup.cs` |
| `GroupsGetGroupsDd9B20F4Error` | `src/Act/Errors/GroupsGetGroupsDd9B20F4Error.cs` |

### GroupsPatchGroupF19E7730

- **Signature**: `GroupsPatchGroupF19E7730(GroupsPatchGroupF19E7730Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `ActWebApiModelsGroupsGroup`
- **Error**: `ApiException<GroupsPatchGroupF19E7730Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPatchGroupF19E7730Request` | `src/Act/Requests/Groups/GroupsPatchGroupF19E7730Request.cs` |
| `ActWebApiModelsAddressVariantQsmirv` | `src/Act/Models/ActWebApiModelsAddressVariantQsmirv.cs` |
| `ActWebApiModelsGroupsGroup` | `src/Act/Models/ActWebApiModelsGroupsGroup.cs` |
| `GroupsPatchGroupF19E7730Error` | `src/Act/Errors/GroupsPatchGroupF19E7730Error.cs` |

### GroupsPostDynamicListCriteriaCompanyPreview192Bfb76

- **Signature**: `GroupsPostDynamicListCriteriaCompanyPreview192Bfb76(GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `includePrivate` ← `IncludePrivate`, `dateFormat` ← `DateFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsCompaniesCompanyActWebApiGroupsApi>`
- **Error**: `ApiException<GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Request` | `src/Act/Requests/Groups/GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Request.cs` |
| `ActWebApiModelsCompaniesCompanyActWebApiGroupsApi` | `src/Act/Models/ActWebApiModelsCompaniesCompanyActWebApiGroupsApi.cs` |
| `GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Error` | `src/Act/Errors/GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Error.cs` |

### GroupsPostDynamicListCriteriaContactPreview04388Db5

- **Signature**: `GroupsPostDynamicListCriteriaContactPreview04388Db5(GroupsPostDynamicListCriteriaContactPreview04388Db5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `includePrivate` ← `IncludePrivate`, `includeUsers` ← `IncludeUsers`, `dateFormat` ← `DateFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>`
- **Error**: `ApiException<GroupsPostDynamicListCriteriaContactPreview04388Db5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPostDynamicListCriteriaContactPreview04388Db5Request` | `src/Act/Requests/Groups/GroupsPostDynamicListCriteriaContactPreview04388Db5Request.cs` |
| `ActWebApiModelsContactsContactActWebApiGroupsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs` |
| `GroupsPostDynamicListCriteriaContactPreview04388Db5Error` | `src/Act/Errors/GroupsPostDynamicListCriteriaContactPreview04388Db5Error.cs` |

### GroupsPostDynamicListCriteriaGroupPreviewC2843Be4

- **Signature**: `GroupsPostDynamicListCriteriaGroupPreviewC2843Be4(GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `includePrivate` ← `IncludePrivate`, `dateFormat` ← `DateFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsGroupsGroup>`
- **Error**: `ApiException<GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Request` | `src/Act/Requests/Groups/GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Request.cs` |
| `ActWebApiModelsGroupsGroup` | `src/Act/Models/ActWebApiModelsGroupsGroup.cs` |
| `GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Error` | `src/Act/Errors/GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Error.cs` |

### GroupsPostDynamicListCriteriaOpportunityPreview29303F6D

- **Signature**: `GroupsPostDynamicListCriteriaOpportunityPreview29303F6D(GroupsPostDynamicListCriteriaOpportunityPreview29303F6DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `includePrivate` ← `IncludePrivate`, `dateFormat` ← `DateFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsOpportunitiesOpportunity>`
- **Error**: `ApiException<GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPostDynamicListCriteriaOpportunityPreview29303F6DRequest` | `src/Act/Requests/Groups/GroupsPostDynamicListCriteriaOpportunityPreview29303F6DRequest.cs` |
| `ActWebApiModelsOpportunitiesOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesOpportunity.cs` |
| `GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError` | `src/Act/Errors/GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError.cs` |

### GroupsPostDynamicListCriteriaPreviewC5992D65

- **Signature**: `GroupsPostDynamicListCriteriaPreviewC5992D65(GroupsPostDynamicListCriteriaPreviewC5992D65Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `includePrivate` ← `IncludePrivate`, `includeUsers` ← `IncludeUsers`, `dateFormat` ← `DateFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>`
- **Error**: `ApiException<GroupsPostDynamicListCriteriaPreviewC5992D65Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPostDynamicListCriteriaPreviewC5992D65Request` | `src/Act/Requests/Groups/GroupsPostDynamicListCriteriaPreviewC5992D65Request.cs` |
| `ActWebApiModelsContactsContactActWebApiGroupsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs` |
| `GroupsPostDynamicListCriteriaPreviewC5992D65Error` | `src/Act/Errors/GroupsPostDynamicListCriteriaPreviewC5992D65Error.cs` |

### GroupsPostGroup22C1Ba27

- **Signature**: `GroupsPostGroup22C1Ba27(GroupsPostGroup22C1Ba27Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsGroupsGroup`
- **Error**: `ApiException<GroupsPostGroup22C1Ba27Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPostGroup22C1Ba27Request` | `src/Act/Requests/Groups/GroupsPostGroup22C1Ba27Request.cs` |
| `ActWebApiModelsAddressVariantQsmirv` | `src/Act/Models/ActWebApiModelsAddressVariantQsmirv.cs` |
| `ActWebApiModelsGroupsGroup` | `src/Act/Models/ActWebApiModelsGroupsGroup.cs` |
| `GroupsPostGroup22C1Ba27Error` | `src/Act/Errors/GroupsPostGroup22C1Ba27Error.cs` |

### GroupsPutAssociatedGroupsToContactA219Addd

- **Signature**: `GroupsPutAssociatedGroupsToContactA219Addd(GroupsPutAssociatedGroupsToContactA219AdddRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>`
- **Error**: `ApiException<GroupsPutAssociatedGroupsToContactA219AdddError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPutAssociatedGroupsToContactA219AdddRequest` | `src/Act/Requests/Groups/GroupsPutAssociatedGroupsToContactA219AdddRequest.cs` |
| `ActWebApiModelsContactsContactActWebApiGroupsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs` |
| `GroupsPutAssociatedGroupsToContactA219AdddError` | `src/Act/Errors/GroupsPutAssociatedGroupsToContactA219AdddError.cs` |

### GroupsPutAssociatedGroupsToContactF74551Da

- **Signature**: `GroupsPutAssociatedGroupsToContactF74551Da(GroupsPutAssociatedGroupsToContactF74551DaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `GroupId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>`
- **Error**: `ApiException<GroupsPutAssociatedGroupsToContactF74551DaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPutAssociatedGroupsToContactF74551DaRequest` | `src/Act/Requests/Groups/GroupsPutAssociatedGroupsToContactF74551DaRequest.cs` |
| `ActWebApiModelsContactsContactActWebApiGroupsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs` |
| `GroupsPutAssociatedGroupsToContactF74551DaError` | `src/Act/Errors/GroupsPutAssociatedGroupsToContactF74551DaError.cs` |

### GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6A

- **Signature**: `GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6A(GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`, `GroupId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>`
- **Error**: `ApiException<GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6ARequest` | `src/Act/Requests/Groups/GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6ARequest.cs` |
| `ActWebApiModelsContactsContactActWebApiGroupsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs` |
| `GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6AError` | `src/Act/Errors/GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6AError.cs` |

### GroupsPutAssociatedGroupsToOpportunity7Bca2Fde

- **Signature**: `GroupsPutAssociatedGroupsToOpportunity7Bca2Fde(GroupsPutAssociatedGroupsToOpportunity7Bca2FdeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Returns**: `IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>`
- **Error**: `ApiException<GroupsPutAssociatedGroupsToOpportunity7Bca2FdeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPutAssociatedGroupsToOpportunity7Bca2FdeRequest` | `src/Act/Requests/Groups/GroupsPutAssociatedGroupsToOpportunity7Bca2FdeRequest.cs` |
| `ActWebApiModelsContactsContactActWebApiGroupsApi` | `src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs` |
| `GroupsPutAssociatedGroupsToOpportunity7Bca2FdeError` | `src/Act/Errors/GroupsPutAssociatedGroupsToOpportunity7Bca2FdeError.cs` |

### GroupsPutDynamicListCriteria1D93Bfeb

- **Signature**: `GroupsPutDynamicListCriteria1D93Bfeb(GroupsPutDynamicListCriteria1D93BfebRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ListId`, `Body`
- **Query params (wire ← C#)**: `dateFormat` ← `DateFormat`
- **Returns**: `IReadOnlyList<ActWebApiModelsListsCriteria>`
- **Error**: `ApiException<GroupsPutDynamicListCriteria1D93BfebError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPutDynamicListCriteria1D93BfebRequest` | `src/Act/Requests/Groups/GroupsPutDynamicListCriteria1D93BfebRequest.cs` |
| `ActWebApiModelsListsCriteria` | `src/Act/Models/ActWebApiModelsListsCriteria.cs` |
| `GroupsPutDynamicListCriteria1D93BfebError` | `src/Act/Errors/GroupsPutDynamicListCriteria1D93BfebError.cs` |

### GroupsPutGroupAccessors2D0Dd7Fe

- **Signature**: `GroupsPutGroupAccessors2D0Dd7Fe(GroupsPutGroupAccessors2D0Dd7FeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `ActWebApiModelsContactsAccessLevel`
- **Error**: `ApiException<GroupsPutGroupAccessors2D0Dd7FeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPutGroupAccessors2D0Dd7FeRequest` | `src/Act/Requests/Groups/GroupsPutGroupAccessors2D0Dd7FeRequest.cs` |
| `TypeEnum` | `src/Act/Models/Enums/TypeEnum.cs` |
| `ActWebApiModelsUsersAccessor` | `src/Act/Models/ActWebApiModelsUsersAccessor.cs` |
| `ActWebApiModelsContactsAccessLevel` | `src/Act/Models/ActWebApiModelsContactsAccessLevel.cs` |
| `GroupsPutGroupAccessors2D0Dd7FeError` | `src/Act/Errors/GroupsPutGroupAccessors2D0Dd7FeError.cs` |

### GroupsPutGroupFeb23D37

- **Signature**: `GroupsPutGroupFeb23D37(GroupsPutGroupFeb23D37Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Returns**: `ActWebApiModelsGroupsGroup`
- **Error**: `ApiException<GroupsPutGroupFeb23D37Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GroupsPutGroupFeb23D37Request` | `src/Act/Requests/Groups/GroupsPutGroupFeb23D37Request.cs` |
| `ActWebApiModelsAddressVariantQsmirv` | `src/Act/Models/ActWebApiModelsAddressVariantQsmirv.cs` |
| `ActWebApiModelsGroupsGroup` | `src/Act/Models/ActWebApiModelsGroupsGroup.cs` |
| `GroupsPutGroupFeb23D37Error` | `src/Act/Errors/GroupsPutGroupFeb23D37Error.cs` |

