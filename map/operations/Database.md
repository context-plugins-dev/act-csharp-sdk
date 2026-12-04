<!-- Generated file — do not edit; regenerated with the SDK. -->

# Database — operations

Accessor: `client.Database` · Source: `src/Act/Api/Database.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DatabaseDeleteDatabaseBackup13928Ffb

- **Signature**: `DatabaseDeleteDatabaseBackup13928Ffb(DatabaseDeleteDatabaseBackup13928FfbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Filename`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DatabaseDeleteDatabaseBackup13928FfbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabaseDeleteDatabaseBackup13928FfbRequest` | `src/Act/Requests/Database/DatabaseDeleteDatabaseBackup13928FfbRequest.cs` |
| `DatabaseDeleteDatabaseBackup13928FfbError` | `src/Act/Errors/DatabaseDeleteDatabaseBackup13928FfbError.cs` |

### DatabaseDeleteDemoDataE0546Cc6

- **Signature**: `DatabaseDeleteDemoDataE0546Cc6(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DatabaseDeleteDemoDataE0546Cc6Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabaseDeleteDemoDataE0546Cc6Error` | `src/Act/Errors/DatabaseDeleteDemoDataE0546Cc6Error.cs` |

### DatabaseGetDatabaseBackupA1F60887

- **Signature**: `DatabaseGetDatabaseBackupA1F60887(DatabaseGetDatabaseBackupA1F60887Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Filename`
- **Returns**: `ActWebApiModelsDatabaseDatabaseBackupInfo`
- **Error**: `ApiException<DatabaseGetDatabaseBackupA1F60887Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabaseGetDatabaseBackupA1F60887Request` | `src/Act/Requests/Database/DatabaseGetDatabaseBackupA1F60887Request.cs` |
| `ActWebApiModelsDatabaseDatabaseBackupInfo` | `src/Act/Models/ActWebApiModelsDatabaseDatabaseBackupInfo.cs` |
| `DatabaseGetDatabaseBackupA1F60887Error` | `src/Act/Errors/DatabaseGetDatabaseBackupA1F60887Error.cs` |

### DatabaseGetDatabaseBackups202Fe0Bb

- **Signature**: `DatabaseGetDatabaseBackups202Fe0Bb(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsDatabaseDatabaseBackupInfo`
- **Error**: `ApiException<DatabaseGetDatabaseBackups202Fe0BbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsDatabaseDatabaseBackupInfo` | `src/Act/Models/ActWebApiModelsDatabaseDatabaseBackupInfo.cs` |
| `DatabaseGetDatabaseBackups202Fe0BbError` | `src/Act/Errors/DatabaseGetDatabaseBackups202Fe0BbError.cs` |

### DatabaseGetDemoDataStatusD1Cd9D1F

- **Signature**: `DatabaseGetDemoDataStatusD1Cd9D1F(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DatabaseGetDemoDataStatusD1Cd9D1FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabaseGetDemoDataStatusD1Cd9D1FError` | `src/Act/Errors/DatabaseGetDemoDataStatusD1Cd9D1FError.cs` |

### DatabaseGetLock1B68F9F3

- **Signature**: `DatabaseGetLock1B68F9F3(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DatabaseGetLock1B68F9F3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabaseGetLock1B68F9F3Error` | `src/Act/Errors/DatabaseGetLock1B68F9F3Error.cs` |

### DatabaseGetOpenSessionsE10D6976

- **Signature**: `DatabaseGetOpenSessionsE10D6976(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DatabaseGetOpenSessionsE10D6976Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabaseGetOpenSessionsE10D6976Error` | `src/Act/Errors/DatabaseGetOpenSessionsE10D6976Error.cs` |

### DatabasePostDatabase2Ebcd826

- **Signature**: `DatabasePostDatabase2Ebcd826(DatabasePostDatabase2Ebcd826Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `DatabaseName`, `Username`, `Password`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DatabasePostDatabase2Ebcd826Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabasePostDatabase2Ebcd826Request` | `src/Act/Requests/Database/DatabasePostDatabase2Ebcd826Request.cs` |
| `DatabasePostDatabase2Ebcd826Error` | `src/Act/Errors/DatabasePostDatabase2Ebcd826Error.cs` |

### DatabasePostDatabaseBackupC5Ec02Be

- **Signature**: `DatabasePostDatabaseBackupC5Ec02Be(DatabasePostDatabaseBackupC5Ec02BeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsDatabaseDatabaseBackupUser`
- **Error**: `ApiException<DatabasePostDatabaseBackupC5Ec02BeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabasePostDatabaseBackupC5Ec02BeRequest` | `src/Act/Requests/Database/DatabasePostDatabaseBackupC5Ec02BeRequest.cs` |
| `ActWebApiModelsDatabaseDatabaseBackupUser` | `src/Act/Models/ActWebApiModelsDatabaseDatabaseBackupUser.cs` |
| `DatabasePostDatabaseBackupC5Ec02BeError` | `src/Act/Errors/DatabasePostDatabaseBackupC5Ec02BeError.cs` |

### DatabasePostDemoData8Bc3A811

- **Signature**: `DatabasePostDemoData8Bc3A811(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DatabasePostDemoData8Bc3A811Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabasePostDemoData8Bc3A811Error` | `src/Act/Errors/DatabasePostDemoData8Bc3A811Error.cs` |

### DatabasePostLock59B1C239

- **Signature**: `DatabasePostLock59B1C239(DatabasePostLock59B1C239Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsDatabaseLockResult`
- **Error**: `ApiException<DatabasePostLock59B1C239Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabasePostLock59B1C239Request` | `src/Act/Requests/Database/DatabasePostLock59B1C239Request.cs` |
| `Reason` | `src/Act/Models/Enums/Reason.cs` |
| `ActWebApiModelsDatabaseLockResult` | `src/Act/Models/ActWebApiModelsDatabaseLockResult.cs` |
| `DatabasePostLock59B1C239Error` | `src/Act/Errors/DatabasePostLock59B1C239Error.cs` |

### DatabasePostUnlock2Cd3Dc88

- **Signature**: `DatabasePostUnlock2Cd3Dc88(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<DatabasePostUnlock2Cd3Dc88Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DatabasePostUnlock2Cd3Dc88Error` | `src/Act/Errors/DatabasePostUnlock2Cd3Dc88Error.cs` |

### DatabasePutDatabaseBackup7E76A423

- **Signature**: `DatabasePutDatabaseBackup7E76A423(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsDatabaseDatabaseBackupUser`
- **Error**: `ApiException<DatabasePutDatabaseBackup7E76A423Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsDatabaseDatabaseBackupUser` | `src/Act/Models/ActWebApiModelsDatabaseDatabaseBackupUser.cs` |
| `DatabasePutDatabaseBackup7E76A423Error` | `src/Act/Errors/DatabasePutDatabaseBackup7E76A423Error.cs` |

