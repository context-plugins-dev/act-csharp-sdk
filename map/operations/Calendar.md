<!-- Generated file — do not edit; regenerated with the SDK. -->

# Calendar — operations

Accessor: `client.Calendar` · Source: `src/Act/Api/Calendar.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CalendarGet4342D274

- **Signature**: `CalendarGet4342D274(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsCalendarSchedule`
- **Error**: `ApiException<CalendarGet4342D274Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsCalendarSchedule` | `src/Act/Models/ActWebApiModelsCalendarSchedule.cs` |
| `CalendarGet4342D274Error` | `src/Act/Errors/CalendarGet4342D274Error.cs` |

### CalendarGetPreferencesAd38D5Be

- **Signature**: `CalendarGetPreferencesAd38D5Be(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsCalendarCalendarPreferences`
- **Error**: `ApiException<CalendarGetPreferencesAd38D5BeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsCalendarCalendarPreferences` | `src/Act/Models/ActWebApiModelsCalendarCalendarPreferences.cs` |
| `CalendarGetPreferencesAd38D5BeError` | `src/Act/Errors/CalendarGetPreferencesAd38D5BeError.cs` |

### CalendarPostPreference4E44150A

- **Signature**: `CalendarPostPreference4E44150A(CalendarPostPreference4E44150ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsCalendarCalendarPreferences`
- **Error**: `ApiException<CalendarPostPreference4E44150AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CalendarPostPreference4E44150ARequest` | `src/Act/Requests/Calendar/CalendarPostPreference4E44150ARequest.cs` |
| `FirsDayOfWorkWeek` | `src/Act/Models/Enums/FirsDayOfWorkWeek.cs` |
| `FirsDayOfWeek` | `src/Act/Models/Enums/FirsDayOfWeek.cs` |
| `ActWebApiModelsCalendarCalendarPreferences` | `src/Act/Models/ActWebApiModelsCalendarCalendarPreferences.cs` |
| `CalendarPostPreference4E44150AError` | `src/Act/Errors/CalendarPostPreference4E44150AError.cs` |

### CalendarPutPreferenceDe71004C

- **Signature**: `CalendarPutPreferenceDe71004C(CalendarPutPreferenceDe71004CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsCalendarCalendarPreferences`
- **Error**: `ApiException<CalendarPutPreferenceDe71004CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CalendarPutPreferenceDe71004CRequest` | `src/Act/Requests/Calendar/CalendarPutPreferenceDe71004CRequest.cs` |
| `FirsDayOfWorkWeek` | `src/Act/Models/Enums/FirsDayOfWorkWeek.cs` |
| `FirsDayOfWeek` | `src/Act/Models/Enums/FirsDayOfWeek.cs` |
| `ActWebApiModelsCalendarCalendarPreferences` | `src/Act/Models/ActWebApiModelsCalendarCalendarPreferences.cs` |
| `CalendarPutPreferenceDe71004CError` | `src/Act/Errors/CalendarPutPreferenceDe71004CError.cs` |

