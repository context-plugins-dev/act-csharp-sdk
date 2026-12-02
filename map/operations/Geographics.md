<!-- Generated file — do not edit; regenerated with the SDK. -->

# Geographics — operations

Accessor: `client.Geographics` · Source: `src/Act/Api/Geographics.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GeographicsDeletePhoneMask6E1968Fc

- **Signature**: `GeographicsDeletePhoneMask6E1968Fc(GeographicsDeletePhoneMask6E1968FcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GeographicsDeletePhoneMask6E1968FcError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GeographicsDeletePhoneMask6E1968FcRequest` | `src/Act/Requests/Geographics/GeographicsDeletePhoneMask6E1968FcRequest.cs` |
| `GeographicsDeletePhoneMask6E1968FcError` | `src/Act/Errors/GeographicsDeletePhoneMask6E1968FcError.cs` |

### GeographicsGetContactGeolocations88Fa78Ba

- **Signature**: `GeographicsGetContactGeolocations88Fa78Ba(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsGeographicsContactCountByLocation>`
- **Error**: `ApiException<GeographicsGetContactGeolocations88Fa78BaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsGeographicsContactCountByLocation` | `src/Act/Models/ActWebApiModelsGeographicsContactCountByLocation.cs` |
| `GeographicsGetContactGeolocations88Fa78BaError` | `src/Act/Errors/GeographicsGetContactGeolocations88Fa78BaError.cs` |

### GeographicsGetCountries36346831

- **Signature**: `GeographicsGetCountries36346831(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsGeographicsCountry>`
- **Error**: `ApiException<GeographicsGetCountries36346831Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsGeographicsCountry` | `src/Act/Models/ActWebApiModelsGeographicsCountry.cs` |
| `GeographicsGetCountries36346831Error` | `src/Act/Errors/GeographicsGetCountries36346831Error.cs` |

### GeographicsGetPhoneFormatsDf3Dde31

- **Signature**: `GeographicsGetPhoneFormatsDf3Dde31(GeographicsGetPhoneFormatsDf3Dde31Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `refresh` ← `Refresh`
- **Returns**: `IReadOnlyList<ActWebApiModelsGeographicsMask>`
- **Error**: `ApiException<GeographicsGetPhoneFormatsDf3Dde31Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GeographicsGetPhoneFormatsDf3Dde31Request` | `src/Act/Requests/Geographics/GeographicsGetPhoneFormatsDf3Dde31Request.cs` |
| `ActWebApiModelsGeographicsMask` | `src/Act/Models/ActWebApiModelsGeographicsMask.cs` |
| `GeographicsGetPhoneFormatsDf3Dde31Error` | `src/Act/Errors/GeographicsGetPhoneFormatsDf3Dde31Error.cs` |

### GeographicsPutDefaultPhoneMaskB645F864

- **Signature**: `GeographicsPutDefaultPhoneMaskB645F864(GeographicsPutDefaultPhoneMaskB645F864Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsGeographicsMask`
- **Error**: `ApiException<GeographicsPutDefaultPhoneMaskB645F864Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GeographicsPutDefaultPhoneMaskB645F864Request` | `src/Act/Requests/Geographics/GeographicsPutDefaultPhoneMaskB645F864Request.cs` |
| `ActWebApiModelsGeographicsMask` | `src/Act/Models/ActWebApiModelsGeographicsMask.cs` |
| `GeographicsPutDefaultPhoneMaskB645F864Error` | `src/Act/Errors/GeographicsPutDefaultPhoneMaskB645F864Error.cs` |

