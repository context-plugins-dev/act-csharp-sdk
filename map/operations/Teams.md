<!-- Generated file — do not edit; regenerated with the SDK. -->

# Teams — operations

Accessor: `client.Teams` · Source: `src/Act/Api/Teams.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### TeamsDelete271736Ca

- **Signature**: `TeamsDelete271736Ca(TeamsDelete271736CaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TeamsDelete271736CaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamsDelete271736CaRequest` | `src/Act/Requests/Teams/TeamsDelete271736CaRequest.cs` |
| `TeamsDelete271736CaError` | `src/Act/Errors/TeamsDelete271736CaError.cs` |

### TeamsGet0D2F7Cc7

- **Signature**: `TeamsGet0D2F7Cc7(TeamsGet0D2F7Cc7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsTeamsTeam`
- **Error**: `ApiException<TeamsGet0D2F7Cc7Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamsGet0D2F7Cc7Request` | `src/Act/Requests/Teams/TeamsGet0D2F7Cc7Request.cs` |
| `ActWebApiModelsTeamsTeam` | `src/Act/Models/ActWebApiModelsTeamsTeam.cs` |
| `TeamsGet0D2F7Cc7Error` | `src/Act/Errors/TeamsGet0D2F7Cc7Error.cs` |

### TeamsGet97F70E6A

- **Signature**: `TeamsGet97F70E6A(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsTeamsTeam>`
- **Error**: `ApiException<TeamsGet97F70E6AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsTeamsTeam` | `src/Act/Models/ActWebApiModelsTeamsTeam.cs` |
| `TeamsGet97F70E6AError` | `src/Act/Errors/TeamsGet97F70E6AError.cs` |

### TeamsGetTeamRoster7201F6F3

- **Signature**: `TeamsGetTeamRoster7201F6F3(TeamsGetTeamRoster7201F6F3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TeamNameOrId`
- **Returns**: `IReadOnlyList<ActWebApiModelsUsersUserInfo>`
- **Error**: `ApiException<TeamsGetTeamRoster7201F6F3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamsGetTeamRoster7201F6F3Request` | `src/Act/Requests/Teams/TeamsGetTeamRoster7201F6F3Request.cs` |
| `ActWebApiModelsUsersUserInfo` | `src/Act/Models/ActWebApiModelsUsersUserInfo.cs` |
| `TeamsGetTeamRoster7201F6F3Error` | `src/Act/Errors/TeamsGetTeamRoster7201F6F3Error.cs` |

### TeamsPatch90233207

- **Signature**: `TeamsPatch90233207(TeamsPatch90233207Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Returns**: `ActWebApiModelsTeamsTeam`
- **Error**: `ApiException<TeamsPatch90233207Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamsPatch90233207Request` | `src/Act/Requests/Teams/TeamsPatch90233207Request.cs` |
| `ActWebApiModelsUsersUserInfo` | `src/Act/Models/ActWebApiModelsUsersUserInfo.cs` |
| `ActWebApiModelsTeamsTeam` | `src/Act/Models/ActWebApiModelsTeamsTeam.cs` |
| `TeamsPatch90233207Error` | `src/Act/Errors/TeamsPatch90233207Error.cs` |

### TeamsPost80B0D373

- **Signature**: `TeamsPost80B0D373(TeamsPost80B0D373Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsTeamsTeam`
- **Error**: `ApiException<TeamsPost80B0D373Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamsPost80B0D373Request` | `src/Act/Requests/Teams/TeamsPost80B0D373Request.cs` |
| `ActWebApiModelsUsersUserInfo` | `src/Act/Models/ActWebApiModelsUsersUserInfo.cs` |
| `ActWebApiModelsTeamsTeam` | `src/Act/Models/ActWebApiModelsTeamsTeam.cs` |
| `TeamsPost80B0D373Error` | `src/Act/Errors/TeamsPost80B0D373Error.cs` |

### TeamsPutDe1E6972

- **Signature**: `TeamsPutDe1E6972(TeamsPutDe1E6972Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Returns**: `ActWebApiModelsTeamsTeam`
- **Error**: `ApiException<TeamsPutDe1E6972Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TeamsPutDe1E6972Request` | `src/Act/Requests/Teams/TeamsPutDe1E6972Request.cs` |
| `ActWebApiModelsUsersUserInfo` | `src/Act/Models/ActWebApiModelsUsersUserInfo.cs` |
| `ActWebApiModelsTeamsTeam` | `src/Act/Models/ActWebApiModelsTeamsTeam.cs` |
| `TeamsPutDe1E6972Error` | `src/Act/Errors/TeamsPutDe1E6972Error.cs` |

