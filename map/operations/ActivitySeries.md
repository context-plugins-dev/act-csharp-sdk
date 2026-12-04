<!-- Generated file — do not edit; regenerated with the SDK. -->

# ActivitySeries — operations

Accessor: `client.ActivitySeries` · Source: `src/Act/Api/ActivitySeries.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivitySeriesDeleteDeprecatedFbe2Ffcb

- **Signature**: `ActivitySeriesDeleteDeprecatedFbe2Ffcb(ActivitySeriesDeleteDeprecatedFbe2FfcbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ActivitySeriesDeleteDeprecatedFbe2FfcbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivitySeriesDeleteDeprecatedFbe2FfcbRequest` | `src/Act/Requests/ActivitySeries/ActivitySeriesDeleteDeprecatedFbe2FfcbRequest.cs` |
| `ActivitySeriesDeleteDeprecatedFbe2FfcbError` | `src/Act/Errors/ActivitySeriesDeleteDeprecatedFbe2FfcbError.cs` |

### ActivitySeriesGetDeprecated1026Bb09

- **Signature**: `ActivitySeriesGetDeprecated1026Bb09(ActivitySeriesGetDeprecated1026Bb09Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivitySeries`
- **Error**: `ApiException<ActivitySeriesGetDeprecated1026Bb09Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivitySeriesGetDeprecated1026Bb09Request` | `src/Act/Requests/ActivitySeries/ActivitySeriesGetDeprecated1026Bb09Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsActivitiesActivitySeries` | `src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs` |
| `ActivitySeriesGetDeprecated1026Bb09Error` | `src/Act/Errors/ActivitySeriesGetDeprecated1026Bb09Error.cs` |

### ActivitySeriesGetDeprecatedFe2F02D8

- **Signature**: `ActivitySeriesGetDeprecatedFe2F02D8(ActivitySeriesGetDeprecatedFe2F02D8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`, `filterBy` ← `FilterBy`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesActivitySeries>`
- **Error**: `ApiException<ActivitySeriesGetDeprecatedFe2F02D8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivitySeriesGetDeprecatedFe2F02D8Request` | `src/Act/Requests/ActivitySeries/ActivitySeriesGetDeprecatedFe2F02D8Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `FilterBy` | `src/Act/Models/Enums/FilterBy.cs` |
| `ActWebApiModelsActivitiesActivitySeries` | `src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs` |
| `ActivitySeriesGetDeprecatedFe2F02D8Error` | `src/Act/Errors/ActivitySeriesGetDeprecatedFe2F02D8Error.cs` |

### ActivitySeriesPatchDeprecated70F1Ee46

- **Signature**: `ActivitySeriesPatchDeprecated70F1Ee46(ActivitySeriesPatchDeprecated70F1Ee46Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivitySeries`
- **Error**: `ApiException<ActivitySeriesPatchDeprecated70F1Ee46Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivitySeriesPatchDeprecated70F1Ee46Request` | `src/Act/Requests/ActivitySeries/ActivitySeriesPatchDeprecated70F1Ee46Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsActivitiesRecurSpecVariantVdwzqe` | `src/Act/Models/ActWebApiModelsActivitiesRecurSpecVariantVdwzqe.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsActivitiesEmbededActivityContact` | `src/Act/Models/ActWebApiModelsActivitiesEmbededActivityContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsActivitiesActivitySeries` | `src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs` |
| `ActivitySeriesPatchDeprecated70F1Ee46Error` | `src/Act/Errors/ActivitySeriesPatchDeprecated70F1Ee46Error.cs` |

### ActivitySeriesPostDeprecated3028Aef2

- **Signature**: `ActivitySeriesPostDeprecated3028Aef2(ActivitySeriesPostDeprecated3028Aef2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivitySeries`
- **Error**: `ApiException<ActivitySeriesPostDeprecated3028Aef2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivitySeriesPostDeprecated3028Aef2Request` | `src/Act/Requests/ActivitySeries/ActivitySeriesPostDeprecated3028Aef2Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsActivitiesRecurSpecVariantVdwzqe` | `src/Act/Models/ActWebApiModelsActivitiesRecurSpecVariantVdwzqe.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsActivitiesEmbededActivityContact` | `src/Act/Models/ActWebApiModelsActivitiesEmbededActivityContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsActivitiesActivitySeries` | `src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs` |
| `ActivitySeriesPostDeprecated3028Aef2Error` | `src/Act/Errors/ActivitySeriesPostDeprecated3028Aef2Error.cs` |

### ActivitySeriesPutDeprecatedCda0E3Cc

- **Signature**: `ActivitySeriesPutDeprecatedCda0E3Cc(ActivitySeriesPutDeprecatedCda0E3CcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivitySeries`
- **Error**: `ApiException<ActivitySeriesPutDeprecatedCda0E3CcError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivitySeriesPutDeprecatedCda0E3CcRequest` | `src/Act/Requests/ActivitySeries/ActivitySeriesPutDeprecatedCda0E3CcRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsActivitiesRecurSpecVariantVdwzqe` | `src/Act/Models/ActWebApiModelsActivitiesRecurSpecVariantVdwzqe.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsActivitiesEmbededActivityContact` | `src/Act/Models/ActWebApiModelsActivitiesEmbededActivityContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsActivitiesActivitySeries` | `src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs` |
| `ActivitySeriesPutDeprecatedCda0E3CcError` | `src/Act/Errors/ActivitySeriesPutDeprecatedCda0E3CcError.cs` |

