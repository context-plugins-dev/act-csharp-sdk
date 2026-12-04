<!-- Generated file — do not edit; regenerated with the SDK. -->

# Configurations — operations

Accessor: `client.Configurations` · Source: `src/Act/Api/Configurations.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34F

- **Signature**: `ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34F(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34FError` | `src/Act/Errors/ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34FError.cs` |

### ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834E

- **Signature**: `ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834E(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834EError` | `src/Act/Errors/ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834EError.cs` |

### ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393Bfedd

- **Signature**: `ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393Bfedd(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsConfigurationConfigurationDefinition`
- **Error**: `ApiException<ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393BfeddError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsConfigurationConfigurationDefinition` | `src/Act/Models/ActWebApiModelsConfigurationConfigurationDefinition.cs` |
| `ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393BfeddError` | `src/Act/Errors/ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393BfeddError.cs` |

### ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7

- **Signature**: `ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7(ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `ActWebApiModelsConfigurationConfigurationDefinition`
- **Error**: `ApiException<ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Request` | `src/Act/Requests/Configurations/ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Request.cs` |
| `ActWebApiModelsConfigurationConfigurationDefinition` | `src/Act/Models/ActWebApiModelsConfigurationConfigurationDefinition.cs` |
| `ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Error` | `src/Act/Errors/ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Error.cs` |

### ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9

- **Signature**: `ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsConfigurationConfigurationDefinition`
- **Error**: `ApiException<ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsConfigurationConfigurationDefinition` | `src/Act/Models/ActWebApiModelsConfigurationConfigurationDefinition.cs` |
| `ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9Error` | `src/Act/Errors/ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9Error.cs` |

### ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0

- **Signature**: `ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsUsersOpportunityPipelineViewSettings`
- **Error**: `ApiException<ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsUsersOpportunityPipelineViewSettings` | `src/Act/Models/ActWebApiModelsUsersOpportunityPipelineViewSettings.cs` |
| `ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0Error` | `src/Act/Errors/ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0Error.cs` |

### ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485

- **Signature**: `ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485(ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Request` | `src/Act/Requests/Configurations/ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Request.cs` |
| `ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Error` | `src/Act/Errors/ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Error.cs` |

### ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8

- **Signature**: `ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8(ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Name`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Request` | `src/Act/Requests/Configurations/ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Request.cs` |
| `ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Error` | `src/Act/Errors/ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Error.cs` |

### ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19Dc

- **Signature**: `ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19Dc(ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcRequest` | `src/Act/Requests/Configurations/ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcRequest.cs` |
| `ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcError` | `src/Act/Errors/ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcError.cs` |

### ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79A

- **Signature**: `ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79A(ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79ARequest` | `src/Act/Requests/Configurations/ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79ARequest.cs` |
| `ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79AError` | `src/Act/Errors/ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79AError.cs` |

