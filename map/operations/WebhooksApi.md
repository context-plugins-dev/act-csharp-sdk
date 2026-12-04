<!-- Generated file — do not edit; regenerated with the SDK. -->

# WebhooksApi — operations

Accessor: `client.WebhooksApi` · Source: `src/Act/Api/WebhooksApi.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### WebhooksContinue511537A0

- **Signature**: `WebhooksContinue511537A0(WebhooksContinue511537A0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<WebhooksContinue511537A0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WebhooksContinue511537A0Request` | `src/Act/Requests/WebhooksApi/WebhooksContinue511537A0Request.cs` |
| `WebhooksContinue511537A0Error` | `src/Act/Errors/WebhooksContinue511537A0Error.cs` |

### WebhooksDelete649F8293

- **Signature**: `WebhooksDelete649F8293(WebhooksDelete649F8293Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<WebhooksDelete649F8293Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WebhooksDelete649F8293Request` | `src/Act/Requests/WebhooksApi/WebhooksDelete649F8293Request.cs` |
| `WebhooksDelete649F8293Error` | `src/Act/Errors/WebhooksDelete649F8293Error.cs` |

### WebhooksGet3F017Bc6

- **Signature**: `WebhooksGet3F017Bc6(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsWebHooksRegistrationViewModel>`
- **Error**: `ApiException<WebhooksGet3F017Bc6Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsWebHooksRegistrationViewModel` | `src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs` |
| `WebhooksGet3F017Bc6Error` | `src/Act/Errors/WebhooksGet3F017Bc6Error.cs` |

### WebhooksGet8857Fc56

- **Signature**: `WebhooksGet8857Fc56(WebhooksGet8857Fc56Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsWebHooksRegistrationViewModel`
- **Error**: `ApiException<WebhooksGet8857Fc56Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WebhooksGet8857Fc56Request` | `src/Act/Requests/WebhooksApi/WebhooksGet8857Fc56Request.cs` |
| `ActWebApiModelsWebHooksRegistrationViewModel` | `src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs` |
| `WebhooksGet8857Fc56Error` | `src/Act/Errors/WebhooksGet8857Fc56Error.cs` |

### WebhooksPatchB8C243E8

- **Signature**: `WebhooksPatchB8C243E8(WebhooksPatchB8C243E8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsWebHooksRegistrationViewModel`
- **Error**: `ApiException<WebhooksPatchB8C243E8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WebhooksPatchB8C243E8Request` | `src/Act/Requests/WebhooksApi/WebhooksPatchB8C243E8Request.cs` |
| `MonitorEnum` | `src/Act/Models/Enums/MonitorEnum.cs` |
| `TriggerEvent` | `src/Act/Models/Enums/TriggerEvent.cs` |
| `ActWebApiModelsWebHooksRegistrationViewModel` | `src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs` |
| `WebhooksPatchB8C243E8Error` | `src/Act/Errors/WebhooksPatchB8C243E8Error.cs` |

### WebhooksPostEe3Ccfa8

- **Signature**: `WebhooksPostEe3Ccfa8(WebhooksPostEe3Ccfa8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsWebHooksRegistrationViewModel`
- **Error**: `ApiException<WebhooksPostEe3Ccfa8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WebhooksPostEe3Ccfa8Request` | `src/Act/Requests/WebhooksApi/WebhooksPostEe3Ccfa8Request.cs` |
| `MonitorEnum` | `src/Act/Models/Enums/MonitorEnum.cs` |
| `TriggerEvent` | `src/Act/Models/Enums/TriggerEvent.cs` |
| `ActWebApiModelsWebHooksRegistrationViewModel` | `src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs` |
| `WebhooksPostEe3Ccfa8Error` | `src/Act/Errors/WebhooksPostEe3Ccfa8Error.cs` |

### WebhooksPut20B03A3C

- **Signature**: `WebhooksPut20B03A3C(WebhooksPut20B03A3CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsWebHooksRegistrationViewModel`
- **Error**: `ApiException<WebhooksPut20B03A3CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WebhooksPut20B03A3CRequest` | `src/Act/Requests/WebhooksApi/WebhooksPut20B03A3CRequest.cs` |
| `MonitorEnum` | `src/Act/Models/Enums/MonitorEnum.cs` |
| `TriggerEvent` | `src/Act/Models/Enums/TriggerEvent.cs` |
| `ActWebApiModelsWebHooksRegistrationViewModel` | `src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs` |
| `WebhooksPut20B03A3CError` | `src/Act/Errors/WebhooksPut20B03A3CError.cs` |

### WebhooksPutTokenResetC1A718D3

- **Signature**: `WebhooksPutTokenResetC1A718D3(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsWebHooksRegistrationViewModel`
- **Error**: `ApiException<WebhooksPutTokenResetC1A718D3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsWebHooksRegistrationViewModel` | `src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs` |
| `WebhooksPutTokenResetC1A718D3Error` | `src/Act/Errors/WebhooksPutTokenResetC1A718D3Error.cs` |

### WebhooksSuspendA12B132D

- **Signature**: `WebhooksSuspendA12B132D(WebhooksSuspendA12B132DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<WebhooksSuspendA12B132DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WebhooksSuspendA12B132DRequest` | `src/Act/Requests/WebhooksApi/WebhooksSuspendA12B132DRequest.cs` |
| `WebhooksSuspendA12B132DError` | `src/Act/Errors/WebhooksSuspendA12B132DError.cs` |

