<!-- Generated file — do not edit; regenerated with the SDK. -->

# Users — operations

Accessor: `client.Users` · Source: `src/Act/Api/Users.cs` · 17 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### UsersDelete3C7F08Ed

- **Signature**: `UsersDelete3C7F08Ed(UsersDelete3C7F08EdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `reassignTo` ← `ReassignTo`, `removeContact` ← `RemoveContact`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UsersDelete3C7F08EdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersDelete3C7F08EdRequest` | `src/Act/Requests/Users/UsersDelete3C7F08EdRequest.cs` |
| `UsersDelete3C7F08EdError` | `src/Act/Errors/UsersDelete3C7F08EdError.cs` |

### UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07

- **Signature**: `UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07(UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Request` | `src/Act/Requests/Users/UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Request.cs` |
| `UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error` | `src/Act/Errors/UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error.cs` |

### UsersDeleteAndContact6643F4Aa

- **Signature**: `UsersDeleteAndContact6643F4Aa(UsersDeleteAndContact6643F4AaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UsersDeleteAndContact6643F4AaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersDeleteAndContact6643F4AaRequest` | `src/Act/Requests/Users/UsersDeleteAndContact6643F4AaRequest.cs` |
| `UsersDeleteAndContact6643F4AaError` | `src/Act/Errors/UsersDeleteAndContact6643F4AaError.cs` |

### UsersGet8564C547

- **Signature**: `UsersGet8564C547(UsersGet8564C547Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsUsersUserInfo`
- **Error**: `ApiException<UsersGet8564C547Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersGet8564C547Request` | `src/Act/Requests/Users/UsersGet8564C547Request.cs` |
| `ActWebApiModelsUsersUserInfo` | `src/Act/Models/ActWebApiModelsUsersUserInfo.cs` |
| `UsersGet8564C547Error` | `src/Act/Errors/UsersGet8564C547Error.cs` |

### UsersGetAccessors17298Fe5

- **Signature**: `UsersGetAccessors17298Fe5(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsUsersAccessor>`
- **Error**: `ApiException<UsersGetAccessors17298Fe5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsUsersAccessor` | `src/Act/Models/ActWebApiModelsUsersAccessor.cs` |
| `UsersGetAccessors17298Fe5Error` | `src/Act/Errors/UsersGetAccessors17298Fe5Error.cs` |

### UsersGetAnalyticConfigurationViewDefinitions3800Da22

- **Signature**: `UsersGetAnalyticConfigurationViewDefinitions3800Da22(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsConfigurationConfigurationDefinition`
- **Error**: `ApiException<UsersGetAnalyticConfigurationViewDefinitions3800Da22Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsConfigurationConfigurationDefinition` | `src/Act/Models/ActWebApiModelsConfigurationConfigurationDefinition.cs` |
| `UsersGetAnalyticConfigurationViewDefinitions3800Da22Error` | `src/Act/Errors/UsersGetAnalyticConfigurationViewDefinitions3800Da22Error.cs` |

### UsersGetAvailablePermissions784083Af

- **Signature**: `UsersGetAvailablePermissions784083Af(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsUsersPermission`
- **Error**: `ApiException<UsersGetAvailablePermissions784083AfError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsUsersPermission` | `src/Act/Models/ActWebApiModelsUsersPermission.cs` |
| `UsersGetAvailablePermissions784083AfError` | `src/Act/Errors/UsersGetAvailablePermissions784083AfError.cs` |

### UsersGetBf8Bffda

- **Signature**: `UsersGetBf8Bffda(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsUsersUserInfo>`
- **Error**: `ApiException<UsersGetBf8BffdaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsUsersUserInfo` | `src/Act/Models/ActWebApiModelsUsersUserInfo.cs` |
| `UsersGetBf8BffdaError` | `src/Act/Errors/UsersGetBf8BffdaError.cs` |

### UsersGetOpportunityPipelineViewSettingsC69F11A7

- **Signature**: `UsersGetOpportunityPipelineViewSettingsC69F11A7(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsUsersOpportunityPipelineViewSettings`
- **Error**: `ApiException<UsersGetOpportunityPipelineViewSettingsC69F11A7Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsUsersOpportunityPipelineViewSettings` | `src/Act/Models/ActWebApiModelsUsersOpportunityPipelineViewSettings.cs` |
| `UsersGetOpportunityPipelineViewSettingsC69F11A7Error` | `src/Act/Errors/UsersGetOpportunityPipelineViewSettingsC69F11A7Error.cs` |

### UsersGetPermissionsB71A17B9

- **Signature**: `UsersGetPermissionsB71A17B9(UsersGetPermissionsB71A17B9Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsUsersFeature`
- **Error**: `ApiException<UsersGetPermissionsB71A17B9Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersGetPermissionsB71A17B9Request` | `src/Act/Requests/Users/UsersGetPermissionsB71A17B9Request.cs` |
| `ActWebApiModelsUsersFeature` | `src/Act/Models/ActWebApiModelsUsersFeature.cs` |
| `UsersGetPermissionsB71A17B9Error` | `src/Act/Errors/UsersGetPermissionsB71A17B9Error.cs` |

### UsersGetPermissionsBb6D4D6B

- **Signature**: `UsersGetPermissionsBb6D4D6B(UsersGetPermissionsBb6D4D6BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`
- **Returns**: `IReadOnlyList<ActWebApiModelsUsersFeature>`
- **Error**: `ApiException<UsersGetPermissionsBb6D4D6BError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersGetPermissionsBb6D4D6BRequest` | `src/Act/Requests/Users/UsersGetPermissionsBb6D4D6BRequest.cs` |
| `ActWebApiModelsUsersFeature` | `src/Act/Models/ActWebApiModelsUsersFeature.cs` |
| `UsersGetPermissionsBb6D4D6BError` | `src/Act/Errors/UsersGetPermissionsBb6D4D6BError.cs` |

### UsersGetPermissionsDd385B36

- **Signature**: `UsersGetPermissionsDd385B36(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsUsersFeature>`
- **Error**: `ApiException<UsersGetPermissionsDd385B36Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsUsersFeature` | `src/Act/Models/ActWebApiModelsUsersFeature.cs` |
| `UsersGetPermissionsDd385B36Error` | `src/Act/Errors/UsersGetPermissionsDd385B36Error.cs` |

### UsersGetPermissionsFae9Ef9C

- **Signature**: `UsersGetPermissionsFae9Ef9C(UsersGetPermissionsFae9Ef9CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`, `Id`
- **Returns**: `ActWebApiModelsUsersFeature`
- **Error**: `ApiException<UsersGetPermissionsFae9Ef9CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersGetPermissionsFae9Ef9CRequest` | `src/Act/Requests/Users/UsersGetPermissionsFae9Ef9CRequest.cs` |
| `ActWebApiModelsUsersFeature` | `src/Act/Models/ActWebApiModelsUsersFeature.cs` |
| `UsersGetPermissionsFae9Ef9CError` | `src/Act/Errors/UsersGetPermissionsFae9Ef9CError.cs` |

### UsersPost0F04839D

- **Signature**: `UsersPost0F04839D(UsersPost0F04839DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsUsersUserInfo`
- **Error**: `ApiException<UsersPost0F04839DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersPost0F04839DRequest` | `src/Act/Requests/Users/UsersPost0F04839DRequest.cs` |
| `StatusActWebApiUsersApi` | `src/Act/Models/Enums/StatusActWebApiUsersApi.cs` |
| `ActWebApiModelsUsersPermission` | `src/Act/Models/ActWebApiModelsUsersPermission.cs` |
| `ActWebApiModelsUsersUserInfo` | `src/Act/Models/ActWebApiModelsUsersUserInfo.cs` |
| `UsersPost0F04839DError` | `src/Act/Errors/UsersPost0F04839DError.cs` |

### UsersPost3Cf6457E

- **Signature**: `UsersPost3Cf6457E(UsersPost3Cf6457ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsUsersUserInfo`
- **Error**: `ApiException<UsersPost3Cf6457EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersPost3Cf6457ERequest` | `src/Act/Requests/Users/UsersPost3Cf6457ERequest.cs` |
| `StatusActWebApiUsersApi` | `src/Act/Models/Enums/StatusActWebApiUsersApi.cs` |
| `ActWebApiModelsUsersPermission` | `src/Act/Models/ActWebApiModelsUsersPermission.cs` |
| `ActWebApiModelsUsersUserInfo` | `src/Act/Models/ActWebApiModelsUsersUserInfo.cs` |
| `UsersPost3Cf6457EError` | `src/Act/Errors/UsersPost3Cf6457EError.cs` |

### UsersPutAnalyticConfigurationViewDefinitions676A59Fa

- **Signature**: `UsersPutAnalyticConfigurationViewDefinitions676A59Fa(UsersPutAnalyticConfigurationViewDefinitions676A59FaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UsersPutAnalyticConfigurationViewDefinitions676A59FaError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersPutAnalyticConfigurationViewDefinitions676A59FaRequest` | `src/Act/Requests/Users/UsersPutAnalyticConfigurationViewDefinitions676A59FaRequest.cs` |
| `UsersPutAnalyticConfigurationViewDefinitions676A59FaError` | `src/Act/Errors/UsersPutAnalyticConfigurationViewDefinitions676A59FaError.cs` |

### UsersPutOpportunityPipelineViewSettingsCb26E079

- **Signature**: `UsersPutOpportunityPipelineViewSettingsCb26E079(UsersPutOpportunityPipelineViewSettingsCb26E079Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserIdTemplate`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<UsersPutOpportunityPipelineViewSettingsCb26E079Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UsersPutOpportunityPipelineViewSettingsCb26E079Request` | `src/Act/Requests/Users/UsersPutOpportunityPipelineViewSettingsCb26E079Request.cs` |
| `UsersPutOpportunityPipelineViewSettingsCb26E079Error` | `src/Act/Errors/UsersPutOpportunityPipelineViewSettingsCb26E079Error.cs` |

