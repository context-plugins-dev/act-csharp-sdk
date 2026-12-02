<!-- Generated file — do not edit; regenerated with the SDK. -->

# MarketingAutomations — operations

Accessor: `client.MarketingAutomations` · Source: `src/Act/Api/MarketingAutomations.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### MarketingAutomationsGetCampaign29De6Bdc

- **Signature**: `MarketingAutomationsGetCampaign29De6Bdc(MarketingAutomationsGetCampaign29De6BdcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyList<ActWebApiModelsMarketingAutomationCampaign>`
- **Error**: `ApiException<MarketingAutomationsGetCampaign29De6BdcError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MarketingAutomationsGetCampaign29De6BdcRequest` | `src/Act/Requests/MarketingAutomations/MarketingAutomationsGetCampaign29De6BdcRequest.cs` |
| `ActWebApiModelsMarketingAutomationCampaign` | `src/Act/Models/ActWebApiModelsMarketingAutomationCampaign.cs` |
| `MarketingAutomationsGetCampaign29De6BdcError` | `src/Act/Errors/MarketingAutomationsGetCampaign29De6BdcError.cs` |

### MarketingAutomationsGetCampaignResults2Dd93C76

- **Signature**: `MarketingAutomationsGetCampaignResults2Dd93C76(MarketingAutomationsGetCampaignResults2Dd93C76Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyList<ActWebApiModelsMarketingAutomationCampaignResult>`
- **Error**: `ApiException<MarketingAutomationsGetCampaignResults2Dd93C76Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MarketingAutomationsGetCampaignResults2Dd93C76Request` | `src/Act/Requests/MarketingAutomations/MarketingAutomationsGetCampaignResults2Dd93C76Request.cs` |
| `ActWebApiModelsMarketingAutomationCampaignResult` | `src/Act/Models/ActWebApiModelsMarketingAutomationCampaignResult.cs` |
| `MarketingAutomationsGetCampaignResults2Dd93C76Error` | `src/Act/Errors/MarketingAutomationsGetCampaignResults2Dd93C76Error.cs` |

### MarketingAutomationsPostEmail60Dbc5D7

- **Signature**: `MarketingAutomationsPostEmail60Dbc5D7(MarketingAutomationsPostEmail60Dbc5D7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `EmailId`, `CampaignId`, `CampaignName`
- **Returns**: `ActWebApiModelsMarketingAutomationMarketingAutomationEmail`
- **Error**: `ApiException<MarketingAutomationsPostEmail60Dbc5D7Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MarketingAutomationsPostEmail60Dbc5D7Request` | `src/Act/Requests/MarketingAutomations/MarketingAutomationsPostEmail60Dbc5D7Request.cs` |
| `ActWebApiModelsMarketingAutomationMarketingAutomationEmail` | `src/Act/Models/ActWebApiModelsMarketingAutomationMarketingAutomationEmail.cs` |
| `MarketingAutomationsPostEmail60Dbc5D7Error` | `src/Act/Errors/MarketingAutomationsPostEmail60Dbc5D7Error.cs` |

