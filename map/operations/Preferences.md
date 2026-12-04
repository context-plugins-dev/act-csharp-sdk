<!-- Generated file — do not edit; regenerated with the SDK. -->

# Preferences — operations

Accessor: `client.Preferences` · Source: `src/Act/Api/Preferences.cs` · 12 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PreferencesDeletePreferencesDac20Ccd

- **Signature**: `PreferencesDeletePreferencesDac20Ccd(PreferencesDeletePreferencesDac20CcdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<PreferencesDeletePreferencesDac20CcdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreferencesDeletePreferencesDac20CcdRequest` | `src/Act/Requests/Preferences/PreferencesDeletePreferencesDac20CcdRequest.cs` |
| `PreferencesDeletePreferencesDac20CcdError` | `src/Act/Errors/PreferencesDeletePreferencesDac20CcdError.cs` |

### PreferencesGetColorPaletteCd5A7Dac

- **Signature**: `PreferencesGetColorPaletteCd5A7Dac(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsPreferencesCalendarColorPalette>`
- **Error**: `ApiException<PreferencesGetColorPaletteCd5A7DacError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsPreferencesCalendarColorPalette` | `src/Act/Models/ActWebApiModelsPreferencesCalendarColorPalette.cs` |
| `PreferencesGetColorPaletteCd5A7DacError` | `src/Act/Errors/PreferencesGetColorPaletteCd5A7DacError.cs` |

### PreferencesGetContactSalutationPreferences2C8E9C92

- **Signature**: `PreferencesGetContactSalutationPreferences2C8E9C92(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsPreferencesSalutationNamePreferences`
- **Error**: `ApiException<PreferencesGetContactSalutationPreferences2C8E9C92Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsPreferencesSalutationNamePreferences` | `src/Act/Models/ActWebApiModelsPreferencesSalutationNamePreferences.cs` |
| `PreferencesGetContactSalutationPreferences2C8E9C92Error` | `src/Act/Errors/PreferencesGetContactSalutationPreferences2C8E9C92Error.cs` |

### PreferencesGetContactsDuplicatesSettings35C0Db85

- **Signature**: `PreferencesGetContactsDuplicatesSettings35C0Db85(PreferencesGetContactsDuplicatesSettings35C0Db85Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordType`
- **Returns**: `ActWebApiModelsPreferencesDuplicatesPreferences`
- **Error**: `ApiException<PreferencesGetContactsDuplicatesSettings35C0Db85Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreferencesGetContactsDuplicatesSettings35C0Db85Request` | `src/Act/Requests/Preferences/PreferencesGetContactsDuplicatesSettings35C0Db85Request.cs` |
| `RecordTypeActWebApiPreferencesApi` | `src/Act/Models/Enums/RecordTypeActWebApiPreferencesApi.cs` |
| `ActWebApiModelsPreferencesDuplicatesPreferences` | `src/Act/Models/ActWebApiModelsPreferencesDuplicatesPreferences.cs` |
| `PreferencesGetContactsDuplicatesSettings35C0Db85Error` | `src/Act/Errors/PreferencesGetContactsDuplicatesSettings35C0Db85Error.cs` |

### PreferencesGetDuplicateFieldsD08C6E56

- **Signature**: `PreferencesGetDuplicateFieldsD08C6E56(PreferencesGetDuplicateFieldsD08C6E56Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordType`
- **Returns**: `IReadOnlyList<ActWebApiModelsPreferencesDuplicatesField>`
- **Error**: `ApiException<PreferencesGetDuplicateFieldsD08C6E56Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreferencesGetDuplicateFieldsD08C6E56Request` | `src/Act/Requests/Preferences/PreferencesGetDuplicateFieldsD08C6E56Request.cs` |
| `RecordTypeActWebApiPreferencesApi` | `src/Act/Models/Enums/RecordTypeActWebApiPreferencesApi.cs` |
| `ActWebApiModelsPreferencesDuplicatesField` | `src/Act/Models/ActWebApiModelsPreferencesDuplicatesField.cs` |
| `PreferencesGetDuplicateFieldsD08C6E56Error` | `src/Act/Errors/PreferencesGetDuplicateFieldsD08C6E56Error.cs` |

### PreferencesGetPreferences1Be4A240

- **Signature**: `PreferencesGetPreferences1Be4A240(PreferencesGetPreferences1Be4A240Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `search` ← `Search`
- **Returns**: `ActWebApiModelsUsersPreference`
- **Error**: `ApiException<PreferencesGetPreferences1Be4A240Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreferencesGetPreferences1Be4A240Request` | `src/Act/Requests/Preferences/PreferencesGetPreferences1Be4A240Request.cs` |
| `ActWebApiModelsUsersPreference` | `src/Act/Models/ActWebApiModelsUsersPreference.cs` |
| `PreferencesGetPreferences1Be4A240Error` | `src/Act/Errors/PreferencesGetPreferences1Be4A240Error.cs` |

### PreferencesGetTasksPreferences0D5D4992

- **Signature**: `PreferencesGetTasksPreferences0D5D4992(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsPreferencesTaskPreferences`
- **Error**: `ApiException<PreferencesGetTasksPreferences0D5D4992Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsPreferencesTaskPreferences` | `src/Act/Models/ActWebApiModelsPreferencesTaskPreferences.cs` |
| `PreferencesGetTasksPreferences0D5D4992Error` | `src/Act/Errors/PreferencesGetTasksPreferences0D5D4992Error.cs` |

### PreferencesPostPreferencesAc8Ae5E2

- **Signature**: `PreferencesPostPreferencesAc8Ae5E2(PreferencesPostPreferencesAc8Ae5E2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsUsersPreference`
- **Error**: `ApiException<PreferencesPostPreferencesAc8Ae5E2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreferencesPostPreferencesAc8Ae5E2Request` | `src/Act/Requests/Preferences/PreferencesPostPreferencesAc8Ae5E2Request.cs` |
| `ActWebApiModelsUsersPreference` | `src/Act/Models/ActWebApiModelsUsersPreference.cs` |
| `PreferencesPostPreferencesAc8Ae5E2Error` | `src/Act/Errors/PreferencesPostPreferencesAc8Ae5E2Error.cs` |

### PreferencesPutContactSalutationPreferences610E1A3F

- **Signature**: `PreferencesPutContactSalutationPreferences610E1A3F(PreferencesPutContactSalutationPreferences610E1A3FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsPreferencesSalutationNamePreferences`
- **Error**: `ApiException<PreferencesPutContactSalutationPreferences610E1A3FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreferencesPutContactSalutationPreferences610E1A3FRequest` | `src/Act/Requests/Preferences/PreferencesPutContactSalutationPreferences610E1A3FRequest.cs` |
| `ActWebApiModelsPreferencesNameAffixSetting` | `src/Act/Models/ActWebApiModelsPreferencesNameAffixSetting.cs` |
| `ActWebApiModelsPreferencesSalutationSetting` | `src/Act/Models/ActWebApiModelsPreferencesSalutationSetting.cs` |
| `ActWebApiModelsPreferencesSalutationNamePreferences` | `src/Act/Models/ActWebApiModelsPreferencesSalutationNamePreferences.cs` |
| `PreferencesPutContactSalutationPreferences610E1A3FError` | `src/Act/Errors/PreferencesPutContactSalutationPreferences610E1A3FError.cs` |

### PreferencesPutContactsDuplicatesSettings331Ae30F

- **Signature**: `PreferencesPutContactsDuplicatesSettings331Ae30F(PreferencesPutContactsDuplicatesSettings331Ae30FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecordType`
- **Returns**: `ActWebApiModelsPreferencesDuplicatesPreferences`
- **Error**: `ApiException<PreferencesPutContactsDuplicatesSettings331Ae30FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreferencesPutContactsDuplicatesSettings331Ae30FRequest` | `src/Act/Requests/Preferences/PreferencesPutContactsDuplicatesSettings331Ae30FRequest.cs` |
| `RecordTypeActWebApiPreferencesApi` | `src/Act/Models/Enums/RecordTypeActWebApiPreferencesApi.cs` |
| `ActWebApiModelsPreferencesDuplicatesPreferences` | `src/Act/Models/ActWebApiModelsPreferencesDuplicatesPreferences.cs` |
| `PreferencesPutContactsDuplicatesSettings331Ae30FError` | `src/Act/Errors/PreferencesPutContactsDuplicatesSettings331Ae30FError.cs` |

### PreferencesPutPreferences6Dbb04E0

- **Signature**: `PreferencesPutPreferences6Dbb04E0(PreferencesPutPreferences6Dbb04E0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Returns**: `ActWebApiModelsUsersPreference`
- **Error**: `ApiException<PreferencesPutPreferences6Dbb04E0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreferencesPutPreferences6Dbb04E0Request` | `src/Act/Requests/Preferences/PreferencesPutPreferences6Dbb04E0Request.cs` |
| `ActWebApiModelsUsersPreference` | `src/Act/Models/ActWebApiModelsUsersPreference.cs` |
| `PreferencesPutPreferences6Dbb04E0Error` | `src/Act/Errors/PreferencesPutPreferences6Dbb04E0Error.cs` |

### PreferencesPutTasksPreferences33Bb4F54

- **Signature**: `PreferencesPutTasksPreferences33Bb4F54(PreferencesPutTasksPreferences33Bb4F54Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsPreferencesTaskPreferences`
- **Error**: `ApiException<PreferencesPutTasksPreferences33Bb4F54Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PreferencesPutTasksPreferences33Bb4F54Request` | `src/Act/Requests/Preferences/PreferencesPutTasksPreferences33Bb4F54Request.cs` |
| `ClearingTasks` | `src/Act/Models/Enums/ClearingTasks.cs` |
| `ActWebApiModelsPreferencesTaskPreferences` | `src/Act/Models/ActWebApiModelsPreferencesTaskPreferences.cs` |
| `PreferencesPutTasksPreferences33Bb4F54Error` | `src/Act/Errors/PreferencesPutTasksPreferences33Bb4F54Error.cs` |

