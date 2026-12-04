<!-- Generated file — do not edit; regenerated with the SDK. -->

# TaskTypes — operations

Accessor: `client.TaskTypes` · Source: `src/Act/Api/TaskTypes.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### TaskTypesDeleteAa10E002

- **Signature**: `TaskTypesDeleteAa10E002(TaskTypesDeleteAa10E002Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TaskTypesDeleteAa10E002Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TaskTypesDeleteAa10E002Request` | `src/Act/Requests/TaskTypes/TaskTypesDeleteAa10E002Request.cs` |
| `TaskTypesDeleteAa10E002Error` | `src/Act/Errors/TaskTypesDeleteAa10E002Error.cs` |

### TaskTypesGetById82B0E217

- **Signature**: `TaskTypesGetById82B0E217(TaskTypesGetById82B0E217Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsTaskTypesTaskType`
- **Error**: `ApiException<TaskTypesGetById82B0E217Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TaskTypesGetById82B0E217Request` | `src/Act/Requests/TaskTypes/TaskTypesGetById82B0E217Request.cs` |
| `ActWebApiModelsTaskTypesTaskType` | `src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs` |
| `TaskTypesGetById82B0E217Error` | `src/Act/Errors/TaskTypesGetById82B0E217Error.cs` |

### TaskTypesGetCa70Dd31

- **Signature**: `TaskTypesGetCa70Dd31(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsTaskTypesTaskType>`
- **Error**: `ApiException<TaskTypesGetCa70Dd31Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsTaskTypesTaskType` | `src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs` |
| `TaskTypesGetCa70Dd31Error` | `src/Act/Errors/TaskTypesGetCa70Dd31Error.cs` |

### TaskTypesGetRegardingDropdownList9668D3E9

- **Signature**: `TaskTypesGetRegardingDropdownList9668D3E9(TaskTypesGetRegardingDropdownList9668D3E9Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskTypeId`
- **Returns**: `IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>`
- **Error**: `ApiException<TaskTypesGetRegardingDropdownList9668D3E9Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TaskTypesGetRegardingDropdownList9668D3E9Request` | `src/Act/Requests/TaskTypes/TaskTypesGetRegardingDropdownList9668D3E9Request.cs` |
| `ActWebApiModelsMetaDataPicklistsDropDownPickListItem` | `src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownPickListItem.cs` |
| `TaskTypesGetRegardingDropdownList9668D3E9Error` | `src/Act/Errors/TaskTypesGetRegardingDropdownList9668D3E9Error.cs` |

### TaskTypesPatchC3E0417B

- **Signature**: `TaskTypesPatchC3E0417B(TaskTypesPatchC3E0417BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Returns**: `ActWebApiModelsTaskTypesTaskType`
- **Error**: `ApiException<TaskTypesPatchC3E0417BError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TaskTypesPatchC3E0417BRequest` | `src/Act/Requests/TaskTypes/TaskTypesPatchC3E0417BRequest.cs` |
| `ActWebApiModelsTaskTypesTaskTypesHistoryType` | `src/Act/Models/ActWebApiModelsTaskTypesTaskTypesHistoryType.cs` |
| `ActWebApiModelsPreferencesTaskDefaultPreferences` | `src/Act/Models/ActWebApiModelsPreferencesTaskDefaultPreferences.cs` |
| `ActWebApiModelsTaskTypesTaskType` | `src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs` |
| `TaskTypesPatchC3E0417BError` | `src/Act/Errors/TaskTypesPatchC3E0417BError.cs` |

### TaskTypesPatchUpdateBatchOfActivityTasksDe61Ffcd

- **Signature**: `TaskTypesPatchUpdateBatchOfActivityTasksDe61Ffcd(TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `IReadOnlyList<ActWebApiModelsTaskTypesTaskType>`
- **Error**: `ApiException<TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdRequest` | `src/Act/Requests/TaskTypes/TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdRequest.cs` |
| `ActWebApiModelsTaskTypesTaskType` | `src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs` |
| `TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdError` | `src/Act/Errors/TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdError.cs` |

### TaskTypesPost49D8Fca6

- **Signature**: `TaskTypesPost49D8Fca6(TaskTypesPost49D8Fca6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsTaskTypesTaskType`
- **Error**: `ApiException<TaskTypesPost49D8Fca6Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TaskTypesPost49D8Fca6Request` | `src/Act/Requests/TaskTypes/TaskTypesPost49D8Fca6Request.cs` |
| `ActWebApiModelsTaskTypesTaskTypesHistoryType` | `src/Act/Models/ActWebApiModelsTaskTypesTaskTypesHistoryType.cs` |
| `ActWebApiModelsPreferencesTaskDefaultPreferences` | `src/Act/Models/ActWebApiModelsPreferencesTaskDefaultPreferences.cs` |
| `ActWebApiModelsTaskTypesTaskType` | `src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs` |
| `TaskTypesPost49D8Fca6Error` | `src/Act/Errors/TaskTypesPost49D8Fca6Error.cs` |

### TaskTypesPut85Cd258C

- **Signature**: `TaskTypesPut85Cd258C(TaskTypesPut85Cd258CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Returns**: `ActWebApiModelsTaskTypesTaskType`
- **Error**: `ApiException<TaskTypesPut85Cd258CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TaskTypesPut85Cd258CRequest` | `src/Act/Requests/TaskTypes/TaskTypesPut85Cd258CRequest.cs` |
| `ActWebApiModelsTaskTypesTaskTypesHistoryType` | `src/Act/Models/ActWebApiModelsTaskTypesTaskTypesHistoryType.cs` |
| `ActWebApiModelsPreferencesTaskDefaultPreferences` | `src/Act/Models/ActWebApiModelsPreferencesTaskDefaultPreferences.cs` |
| `ActWebApiModelsTaskTypesTaskType` | `src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs` |
| `TaskTypesPut85Cd258CError` | `src/Act/Errors/TaskTypesPut85Cd258CError.cs` |

