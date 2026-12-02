<!-- Generated file — do not edit; regenerated with the SDK. -->

# SystemApi — operations

Accessor: `client.SystemApi` · Source: `src/Act/Api/SystemApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SystemGetMultilanguageCurrencies56F2B4Ed

- **Signature**: `SystemGetMultilanguageCurrencies56F2B4Ed(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsDatabaseCurrency>`
- **Error**: `ApiException<SystemGetMultilanguageCurrencies56F2B4EdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsDatabaseCurrency` | `src/Act/Models/ActWebApiModelsDatabaseCurrency.cs` |
| `SystemGetMultilanguageCurrencies56F2B4EdError` | `src/Act/Errors/SystemGetMultilanguageCurrencies56F2B4EdError.cs` |

### SystemGetMultilanguageCurrency403C990D

- **Signature**: `SystemGetMultilanguageCurrency403C990D(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsDatabaseCurrency`
- **Error**: `ApiException<SystemGetMultilanguageCurrency403C990DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsDatabaseCurrency` | `src/Act/Models/ActWebApiModelsDatabaseCurrency.cs` |
| `SystemGetMultilanguageCurrency403C990DError` | `src/Act/Errors/SystemGetMultilanguageCurrency403C990DError.cs` |

### SystemGetMultilanguageCurrencyDeprecatedF1F71F04

- **Signature**: `SystemGetMultilanguageCurrencyDeprecatedF1F71F04(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsDatabaseCurrency`
- **Error**: `ApiException<SystemGetMultilanguageCurrencyDeprecatedF1F71F04Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsDatabaseCurrency` | `src/Act/Models/ActWebApiModelsDatabaseCurrency.cs` |
| `SystemGetMultilanguageCurrencyDeprecatedF1F71F04Error` | `src/Act/Errors/SystemGetMultilanguageCurrencyDeprecatedF1F71F04Error.cs` |

### SystemGetSerialNumberD9Ef7725

- **Signature**: `SystemGetSerialNumberD9Ef7725(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsUtilitiesLicenseInfo`
- **Error**: `ApiException<SystemGetSerialNumberD9Ef7725Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsUtilitiesLicenseInfo` | `src/Act/Models/ActWebApiModelsUtilitiesLicenseInfo.cs` |
| `SystemGetSerialNumberD9Ef7725Error` | `src/Act/Errors/SystemGetSerialNumberD9Ef7725Error.cs` |

### SystemGetVersion2833248C

- **Signature**: `SystemGetVersion2833248C(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsUtilitiesSystemInfo`
- **Error**: `ApiException<SystemGetVersion2833248CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsUtilitiesSystemInfo` | `src/Act/Models/ActWebApiModelsUtilitiesSystemInfo.cs` |
| `SystemGetVersion2833248CError` | `src/Act/Errors/SystemGetVersion2833248CError.cs` |

