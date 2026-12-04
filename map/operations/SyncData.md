<!-- Generated file — do not edit; regenerated with the SDK. -->

# SyncData — operations

Accessor: `client.SyncData` · Source: `src/Act/Api/SyncData.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### SyncDataPostRefreshEmailIntegarionCache480299E9

- **Signature**: `SyncDataPostRefreshEmailIntegarionCache480299E9(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<SyncDataPostRefreshEmailIntegarionCache480299E9Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SyncDataPostRefreshEmailIntegarionCache480299E9Error` | `src/Act/Errors/SyncDataPostRefreshEmailIntegarionCache480299E9Error.cs` |

### SyncDataPostSearchContactsByBusinessEmail094Fd90D

- **Signature**: `SyncDataPostSearchContactsByBusinessEmail094Fd90D(SyncDataPostSearchContactsByBusinessEmail094Fd90DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyDictionary<string, string>`
- **Error**: `ApiException<SyncDataPostSearchContactsByBusinessEmail094Fd90DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SyncDataPostSearchContactsByBusinessEmail094Fd90DRequest` | `src/Act/Requests/SyncData/SyncDataPostSearchContactsByBusinessEmail094Fd90DRequest.cs` |
| `SyncDataPostSearchContactsByBusinessEmail094Fd90DError` | `src/Act/Errors/SyncDataPostSearchContactsByBusinessEmail094Fd90DError.cs` |

### SyncDataPostSearchSyncedCalendarUidsAc7119F4

- **Signature**: `SyncDataPostSearchSyncedCalendarUidsAc7119F4(SyncDataPostSearchSyncedCalendarUidsAc7119F4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyList<ActWebApiModelsSyncDataActivitySyncInfo>`
- **Error**: `ApiException<SyncDataPostSearchSyncedCalendarUidsAc7119F4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SyncDataPostSearchSyncedCalendarUidsAc7119F4Request` | `src/Act/Requests/SyncData/SyncDataPostSearchSyncedCalendarUidsAc7119F4Request.cs` |
| `ActWebApiModelsSyncDataActivitySyncInfo` | `src/Act/Models/ActWebApiModelsSyncDataActivitySyncInfo.cs` |
| `SyncDataPostSearchSyncedCalendarUidsAc7119F4Error` | `src/Act/Errors/SyncDataPostSearchSyncedCalendarUidsAc7119F4Error.cs` |

### SyncDataPostSearchSyncedExternalId8F2C702D

- **Signature**: `SyncDataPostSearchSyncedExternalId8F2C702D(SyncDataPostSearchSyncedExternalId8F2C702DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyList<string>`
- **Error**: `ApiException<SyncDataPostSearchSyncedExternalId8F2C702DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SyncDataPostSearchSyncedExternalId8F2C702DRequest` | `src/Act/Requests/SyncData/SyncDataPostSearchSyncedExternalId8F2C702DRequest.cs` |
| `SyncDataPostSearchSyncedExternalId8F2C702DError` | `src/Act/Errors/SyncDataPostSearchSyncedExternalId8F2C702DError.cs` |

