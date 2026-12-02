<!-- Generated file — do not edit; regenerated with the SDK. -->

# Analytics — operations

Accessor: `client.Analytics` · Source: `src/Act/Api/Analytics.cs` · 29 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AnalyticsGetActivityByUserDetails703Ca4Fb

- **Signature**: `AnalyticsGetActivityByUserDetails703Ca4Fb(AnalyticsGetActivityByUserDetails703Ca4FbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`, `TypeIds`, `UserId`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `typeIds` ← `TypeIds`, `userId` ← `UserId`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsUserActivityDetail>`
- **Error**: `ApiException<AnalyticsGetActivityByUserDetails703Ca4FbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetActivityByUserDetails703Ca4FbRequest` | `src/Act/Requests/Analytics/AnalyticsGetActivityByUserDetails703Ca4FbRequest.cs` |
| `ActWebApiModelsAnalyticsUserActivityDetail` | `src/Act/Models/ActWebApiModelsAnalyticsUserActivityDetail.cs` |
| `AnalyticsGetActivityByUserDetails703Ca4FbError` | `src/Act/Errors/AnalyticsGetActivityByUserDetails703Ca4FbError.cs` |

### AnalyticsGetActivityByUserEe78D56B

- **Signature**: `AnalyticsGetActivityByUserEe78D56B(AnalyticsGetActivityByUserEe78D56BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `typeIds` ← `TypeIds`, `userIds` ← `UserIds`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsUserActivityCount>`
- **Error**: `ApiException<AnalyticsGetActivityByUserEe78D56BError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetActivityByUserEe78D56BRequest` | `src/Act/Requests/Analytics/AnalyticsGetActivityByUserEe78D56BRequest.cs` |
| `ActWebApiModelsAnalyticsUserActivityCount` | `src/Act/Models/ActWebApiModelsAnalyticsUserActivityCount.cs` |
| `AnalyticsGetActivityByUserEe78D56BError` | `src/Act/Errors/AnalyticsGetActivityByUserEe78D56BError.cs` |

### AnalyticsGetCampaignLeadInfoE08Ec92C

- **Signature**: `AnalyticsGetCampaignLeadInfoE08Ec92C(AnalyticsGetCampaignLeadInfoE08Ec92CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `statuses` ← `Statuses`, `userIds` ← `UserIds`, `campaignIds` ← `CampaignIds`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsCampaignLeadInfo>`
- **Error**: `ApiException<AnalyticsGetCampaignLeadInfoE08Ec92CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetCampaignLeadInfoE08Ec92CRequest` | `src/Act/Requests/Analytics/AnalyticsGetCampaignLeadInfoE08Ec92CRequest.cs` |
| `ActWebApiModelsAnalyticsCampaignLeadInfo` | `src/Act/Models/ActWebApiModelsAnalyticsCampaignLeadInfo.cs` |
| `AnalyticsGetCampaignLeadInfoE08Ec92CError` | `src/Act/Errors/AnalyticsGetCampaignLeadInfoE08Ec92CError.cs` |

### AnalyticsGetCampaignLeads417Af467

- **Signature**: `AnalyticsGetCampaignLeads417Af467(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsMarketingLead>`
- **Error**: `ApiException<AnalyticsGetCampaignLeads417Af467Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsAnalyticsMarketingLead` | `src/Act/Models/ActWebApiModelsAnalyticsMarketingLead.cs` |
| `AnalyticsGetCampaignLeads417Af467Error` | `src/Act/Errors/AnalyticsGetCampaignLeads417Af467Error.cs` |

### AnalyticsGetCampaignResults0F89Cfc0

- **Signature**: `AnalyticsGetCampaignResults0F89Cfc0(AnalyticsGetCampaignResults0F89Cfc0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `campaignIds` ← `CampaignIds`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsCampaignResult>`
- **Error**: `ApiException<AnalyticsGetCampaignResults0F89Cfc0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetCampaignResults0F89Cfc0Request` | `src/Act/Requests/Analytics/AnalyticsGetCampaignResults0F89Cfc0Request.cs` |
| `ActWebApiModelsAnalyticsCampaignResult` | `src/Act/Models/ActWebApiModelsAnalyticsCampaignResult.cs` |
| `AnalyticsGetCampaignResults0F89Cfc0Error` | `src/Act/Errors/AnalyticsGetCampaignResults0F89Cfc0Error.cs` |

### AnalyticsGetCampaignSent4B94D20E

- **Signature**: `AnalyticsGetCampaignSent4B94D20E(AnalyticsGetCampaignSent4B94D20ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsCampaignInfo>`
- **Error**: `ApiException<AnalyticsGetCampaignSent4B94D20EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetCampaignSent4B94D20ERequest` | `src/Act/Requests/Analytics/AnalyticsGetCampaignSent4B94D20ERequest.cs` |
| `ActWebApiModelsAnalyticsCampaignInfo` | `src/Act/Models/ActWebApiModelsAnalyticsCampaignInfo.cs` |
| `AnalyticsGetCampaignSent4B94D20EError` | `src/Act/Errors/AnalyticsGetCampaignSent4B94D20EError.cs` |

### AnalyticsGetCustomDataB83Cb8C8

- **Signature**: `AnalyticsGetCustomDataB83Cb8C8(AnalyticsGetCustomDataB83Cb8C8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Entityname`, `Field`, `Operation`
- **Query params (wire ← C#)**: `field` ← `Field`, `operation` ← `Operation`, `start` ← `Start`, `end` ← `End`, `dateType` ← `DateType`, `valueType` ← `ValueType`, `probabilityValue` ← `ProbabilityValue`, `probabilityOperation` ← `ProbabilityOperation`, `amountValue` ← `AmountValue`, `amountOperation` ← `AmountOperation`, `omitPrivate` ← `OmitPrivate`, `typeIds` ← `TypeIds`, `userIds` ← `UserIds`, `stageIds` ← `StageIds`, `pickListItemIds` ← `PickListItemIds`, `statuses` ← `Statuses`
- **Returns**: `ActWebApiModelsAnalyticsCustomData`
- **Error**: `ApiException<AnalyticsGetCustomDataB83Cb8C8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetCustomDataB83Cb8C8Request` | `src/Act/Requests/Analytics/AnalyticsGetCustomDataB83Cb8C8Request.cs` |
| `ActWebApiModelsAnalyticsCustomData` | `src/Act/Models/ActWebApiModelsAnalyticsCustomData.cs` |
| `AnalyticsGetCustomDataB83Cb8C8Error` | `src/Act/Errors/AnalyticsGetCustomDataB83Cb8C8Error.cs` |

### AnalyticsGetCustomDataDetailsAe15B56B

- **Signature**: `AnalyticsGetCustomDataDetailsAe15B56B(AnalyticsGetCustomDataDetailsAe15B56BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Entityname`, `Field`, `FieldValue`
- **Query params (wire ← C#)**: `field` ← `Field`, `fieldValue` ← `FieldValue`, `start` ← `Start`, `end` ← `End`, `dateType` ← `DateType`, `valueType` ← `ValueType`, `probabilityValue` ← `ProbabilityValue`, `probabilityOperation` ← `ProbabilityOperation`, `amountValue` ← `AmountValue`, `amountOperation` ← `AmountOperation`, `omitPrivate` ← `OmitPrivate`, `typeIds` ← `TypeIds`, `userIds` ← `UserIds`, `stageIds` ← `StageIds`, `pickListItemIds` ← `PickListItemIds`, `statuses` ← `Statuses`
- **Returns**: `ActWebApiModelsAnalyticsCustomData`
- **Error**: `ApiException<AnalyticsGetCustomDataDetailsAe15B56BError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetCustomDataDetailsAe15B56BRequest` | `src/Act/Requests/Analytics/AnalyticsGetCustomDataDetailsAe15B56BRequest.cs` |
| `ActWebApiModelsAnalyticsCustomData` | `src/Act/Models/ActWebApiModelsAnalyticsCustomData.cs` |
| `AnalyticsGetCustomDataDetailsAe15B56BError` | `src/Act/Errors/AnalyticsGetCustomDataDetailsAe15B56BError.cs` |

### AnalyticsGetEmarketingHistory1Fecbf61

- **Signature**: `AnalyticsGetEmarketingHistory1Fecbf61(AnalyticsGetEmarketingHistory1Fecbf61Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`
- **Returns**: `ActWebApiModelsAnalyticsEmarketingHistory`
- **Error**: `ApiException<AnalyticsGetEmarketingHistory1Fecbf61Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetEmarketingHistory1Fecbf61Request` | `src/Act/Requests/Analytics/AnalyticsGetEmarketingHistory1Fecbf61Request.cs` |
| `ActWebApiModelsAnalyticsEmarketingHistory` | `src/Act/Models/ActWebApiModelsAnalyticsEmarketingHistory.cs` |
| `AnalyticsGetEmarketingHistory1Fecbf61Error` | `src/Act/Errors/AnalyticsGetEmarketingHistory1Fecbf61Error.cs` |

### AnalyticsGetKpiData4Dfff7Fb

- **Signature**: `AnalyticsGetKpiData4Dfff7Fb(AnalyticsGetKpiData4Dfff7FbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupName`
- **Query params (wire ← C#)**: `groupName` ← `GroupName`, `start` ← `Start`, `end` ← `End`, `dateType` ← `DateType`, `valueType` ← `ValueType`, `probabilityValue` ← `ProbabilityValue`, `probabilityOperation` ← `ProbabilityOperation`, `amountValue` ← `AmountValue`, `amountOperation` ← `AmountOperation`, `omitPrivate` ← `OmitPrivate`, `typeIds` ← `TypeIds`, `userIds` ← `UserIds`, `stageIds` ← `StageIds`, `pickListItemIds` ← `PickListItemIds`, `statuses` ← `Statuses`
- **Returns**: `ActWebApiModelsAnalyticsKpiData`
- **Error**: `ApiException<AnalyticsGetKpiData4Dfff7FbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetKpiData4Dfff7FbRequest` | `src/Act/Requests/Analytics/AnalyticsGetKpiData4Dfff7FbRequest.cs` |
| `ActWebApiModelsAnalyticsKpiData` | `src/Act/Models/ActWebApiModelsAnalyticsKpiData.cs` |
| `AnalyticsGetKpiData4Dfff7FbError` | `src/Act/Errors/AnalyticsGetKpiData4Dfff7FbError.cs` |

### AnalyticsGetLimitedTaskListActivities65Ecb9F3

- **Signature**: `AnalyticsGetLimitedTaskListActivities65Ecb9F3(AnalyticsGetLimitedTaskListActivities65Ecb9F3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `max` ← `Max`, `typeIds` ← `TypeIds`, `priorityIds` ← `PriorityIds`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsTaskListActivity>`
- **Error**: `ApiException<AnalyticsGetLimitedTaskListActivities65Ecb9F3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetLimitedTaskListActivities65Ecb9F3Request` | `src/Act/Requests/Analytics/AnalyticsGetLimitedTaskListActivities65Ecb9F3Request.cs` |
| `ActWebApiModelsAnalyticsTaskListActivity` | `src/Act/Models/ActWebApiModelsAnalyticsTaskListActivity.cs` |
| `AnalyticsGetLimitedTaskListActivities65Ecb9F3Error` | `src/Act/Errors/AnalyticsGetLimitedTaskListActivities65Ecb9F3Error.cs` |

### AnalyticsGetOpportunityActualVersusPredictedRevenue3Dbfebce

- **Signature**: `AnalyticsGetOpportunityActualVersusPredictedRevenue3Dbfebce(AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `args.interval` ← `ArgsInterval`, `args.start` ← `ArgsStart`, `args.end` ← `ArgsEnd`, `args.fiscalYearStart` ← `ArgsFiscalYearStart`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue>`
- **Error**: `ApiException<AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceRequest` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceRequest.cs` |
| `ArgsInterval` | `src/Act/Models/Enums/ArgsInterval.cs` |
| `ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue` | `src/Act/Models/ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue.cs` |
| `AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceError` | `src/Act/Errors/AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceError.cs` |

### AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3

- **Signature**: `AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3(AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `stageIds` ← `StageIds`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsTimeInStage>`
- **Error**: `ApiException<AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Request` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Request.cs` |
| `ActWebApiModelsAnalyticsTimeInStage` | `src/Act/Models/ActWebApiModelsAnalyticsTimeInStage.cs` |
| `AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Error` | `src/Act/Errors/AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Error.cs` |

### AnalyticsGetOpportunityCloseReasonCountAbe6C32D

- **Signature**: `AnalyticsGetOpportunityCloseReasonCountAbe6C32D(AnalyticsGetOpportunityCloseReasonCountAbe6C32DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`, `Status`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `status` ← `Status`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsCloseReasonCount>`
- **Error**: `ApiException<AnalyticsGetOpportunityCloseReasonCountAbe6C32DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityCloseReasonCountAbe6C32DRequest` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityCloseReasonCountAbe6C32DRequest.cs` |
| `Status` | `src/Act/Models/Enums/Status.cs` |
| `ActWebApiModelsAnalyticsCloseReasonCount` | `src/Act/Models/ActWebApiModelsAnalyticsCloseReasonCount.cs` |
| `AnalyticsGetOpportunityCloseReasonCountAbe6C32DError` | `src/Act/Errors/AnalyticsGetOpportunityCloseReasonCountAbe6C32DError.cs` |

### AnalyticsGetOpportunityCloseReasonDetails6Bba1207

- **Signature**: `AnalyticsGetOpportunityCloseReasonDetails6Bba1207(AnalyticsGetOpportunityCloseReasonDetails6Bba1207Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`, `Status`, `CloseReason`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `status` ← `Status`, `closeReason` ← `CloseReason`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsCloseReasonDetails>`
- **Error**: `ApiException<AnalyticsGetOpportunityCloseReasonDetails6Bba1207Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityCloseReasonDetails6Bba1207Request` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityCloseReasonDetails6Bba1207Request.cs` |
| `Status` | `src/Act/Models/Enums/Status.cs` |
| `ActWebApiModelsAnalyticsCloseReasonDetails` | `src/Act/Models/ActWebApiModelsAnalyticsCloseReasonDetails.cs` |
| `AnalyticsGetOpportunityCloseReasonDetails6Bba1207Error` | `src/Act/Errors/AnalyticsGetOpportunityCloseReasonDetails6Bba1207Error.cs` |

### AnalyticsGetOpportunityCountByStagesCd8840Ae

- **Signature**: `AnalyticsGetOpportunityCountByStagesCd8840Ae(AnalyticsGetOpportunityCountByStagesCd8840AeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `dateType` ← `DateType`, `valueType` ← `ValueType`, `probabilityValue` ← `ProbabilityValue`, `probabilityOperation` ← `ProbabilityOperation`, `amountValue` ← `AmountValue`, `amountOperation` ← `AmountOperation`, `omitPrivate` ← `OmitPrivate`, `typeIds` ← `TypeIds`, `userIds` ← `UserIds`, `stageIds` ← `StageIds`, `pickListItemIds` ← `PickListItemIds`, `statuses` ← `Statuses`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsOpportunityStageCount>`
- **Error**: `ApiException<AnalyticsGetOpportunityCountByStagesCd8840AeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityCountByStagesCd8840AeRequest` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityCountByStagesCd8840AeRequest.cs` |
| `ActWebApiModelsAnalyticsOpportunityStageCount` | `src/Act/Models/ActWebApiModelsAnalyticsOpportunityStageCount.cs` |
| `AnalyticsGetOpportunityCountByStagesCd8840AeError` | `src/Act/Errors/AnalyticsGetOpportunityCountByStagesCd8840AeError.cs` |

### AnalyticsGetOpportunityForecastByProduct6A5F800E

- **Signature**: `AnalyticsGetOpportunityForecastByProduct6A5F800E(AnalyticsGetOpportunityForecastByProduct6A5F800ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `productIds` ← `ProductIds`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsForecastByProduct>`
- **Error**: `ApiException<AnalyticsGetOpportunityForecastByProduct6A5F800EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityForecastByProduct6A5F800ERequest` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityForecastByProduct6A5F800ERequest.cs` |
| `ActWebApiModelsAnalyticsForecastByProduct` | `src/Act/Models/ActWebApiModelsAnalyticsForecastByProduct.cs` |
| `AnalyticsGetOpportunityForecastByProduct6A5F800EError` | `src/Act/Errors/AnalyticsGetOpportunityForecastByProduct6A5F800EError.cs` |

### AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8

- **Signature**: `AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8(AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ProductId`
- **Query params (wire ← C#)**: `productId` ← `ProductId`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsForecastByProductDetail>`
- **Error**: `ApiException<AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Request` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Request.cs` |
| `ActWebApiModelsAnalyticsForecastByProductDetail` | `src/Act/Models/ActWebApiModelsAnalyticsForecastByProductDetail.cs` |
| `AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Error` | `src/Act/Errors/AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Error.cs` |

### AnalyticsGetOpportunityForecastByRepDetails987464Ae

- **Signature**: `AnalyticsGetOpportunityForecastByRepDetails987464Ae(AnalyticsGetOpportunityForecastByRepDetails987464AeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`
- **Query params (wire ← C#)**: `userId` ← `UserId`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsForecastByRepDetail>`
- **Error**: `ApiException<AnalyticsGetOpportunityForecastByRepDetails987464AeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityForecastByRepDetails987464AeRequest` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityForecastByRepDetails987464AeRequest.cs` |
| `ActWebApiModelsAnalyticsForecastByRepDetail` | `src/Act/Models/ActWebApiModelsAnalyticsForecastByRepDetail.cs` |
| `AnalyticsGetOpportunityForecastByRepDetails987464AeError` | `src/Act/Errors/AnalyticsGetOpportunityForecastByRepDetails987464AeError.cs` |

### AnalyticsGetOpportunityForecastByRepF4797D7A

- **Signature**: `AnalyticsGetOpportunityForecastByRepF4797D7A(AnalyticsGetOpportunityForecastByRepF4797D7ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `userIds` ← `UserIds`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsForecastByRep>`
- **Error**: `ApiException<AnalyticsGetOpportunityForecastByRepF4797D7AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityForecastByRepF4797D7ARequest` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityForecastByRepF4797D7ARequest.cs` |
| `ActWebApiModelsAnalyticsForecastByRep` | `src/Act/Models/ActWebApiModelsAnalyticsForecastByRep.cs` |
| `AnalyticsGetOpportunityForecastByRepF4797D7AError` | `src/Act/Errors/AnalyticsGetOpportunityForecastByRepF4797D7AError.cs` |

### AnalyticsGetOpportunityInPipeline139Fd0C7

- **Signature**: `AnalyticsGetOpportunityInPipeline139Fd0C7(AnalyticsGetOpportunityInPipeline139Fd0C7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>`
- **Error**: `ApiException<AnalyticsGetOpportunityInPipeline139Fd0C7Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityInPipeline139Fd0C7Request` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityInPipeline139Fd0C7Request.cs` |
| `ActWebApiModelsAnalyticsPipelineOpportunity` | `src/Act/Models/ActWebApiModelsAnalyticsPipelineOpportunity.cs` |
| `AnalyticsGetOpportunityInPipeline139Fd0C7Error` | `src/Act/Errors/AnalyticsGetOpportunityInPipeline139Fd0C7Error.cs` |

### AnalyticsGetOpportunityInPipeline28599Da0

- **Signature**: `AnalyticsGetOpportunityInPipeline28599Da0(AnalyticsGetOpportunityInPipeline28599Da0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `dateType` ← `DateType`, `valueType` ← `ValueType`, `probabilityValue` ← `ProbabilityValue`, `probabilityOperation` ← `ProbabilityOperation`, `amountValue` ← `AmountValue`, `amountOperation` ← `AmountOperation`, `omitPrivate` ← `OmitPrivate`, `typeIds` ← `TypeIds`, `userIds` ← `UserIds`, `stageIds` ← `StageIds`, `pickListItemIds` ← `PickListItemIds`, `statuses` ← `Statuses`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>`
- **Error**: `ApiException<AnalyticsGetOpportunityInPipeline28599Da0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityInPipeline28599Da0Request` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityInPipeline28599Da0Request.cs` |
| `ActWebApiModelsAnalyticsPipelineOpportunity` | `src/Act/Models/ActWebApiModelsAnalyticsPipelineOpportunity.cs` |
| `AnalyticsGetOpportunityInPipeline28599Da0Error` | `src/Act/Errors/AnalyticsGetOpportunityInPipeline28599Da0Error.cs` |

### AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8

- **Signature**: `AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8(AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `productIds` ← `ProductIds`, `args.interval` ← `ArgsInterval`, `args.start` ← `ArgsStart`, `args.end` ← `ArgsEnd`, `args.fiscalYearStart` ← `ArgsFiscalYearStart`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsPeriodicRevenueAndCost>`
- **Error**: `ApiException<AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Request` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Request.cs` |
| `ArgsInterval` | `src/Act/Models/Enums/ArgsInterval.cs` |
| `ActWebApiModelsAnalyticsPeriodicRevenueAndCost` | `src/Act/Models/ActWebApiModelsAnalyticsPeriodicRevenueAndCost.cs` |
| `AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Error` | `src/Act/Errors/AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Error.cs` |

### AnalyticsGetOpportunitySalesByProductDetails89Ce77Dd

- **Signature**: `AnalyticsGetOpportunitySalesByProductDetails89Ce77Dd(AnalyticsGetOpportunitySalesByProductDetails89Ce77DdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`, `ProductId`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `productId` ← `ProductId`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsSalesByProductDetail>`
- **Error**: `ApiException<AnalyticsGetOpportunitySalesByProductDetails89Ce77DdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunitySalesByProductDetails89Ce77DdRequest` | `src/Act/Requests/Analytics/AnalyticsGetOpportunitySalesByProductDetails89Ce77DdRequest.cs` |
| `ActWebApiModelsAnalyticsSalesByProductDetail` | `src/Act/Models/ActWebApiModelsAnalyticsSalesByProductDetail.cs` |
| `AnalyticsGetOpportunitySalesByProductDetails89Ce77DdError` | `src/Act/Errors/AnalyticsGetOpportunitySalesByProductDetails89Ce77DdError.cs` |

### AnalyticsGetOpportunitySalesByProductE254Ef71

- **Signature**: `AnalyticsGetOpportunitySalesByProductE254Ef71(AnalyticsGetOpportunitySalesByProductE254Ef71Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `productIds` ← `ProductIds`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsSalesByProduct>`
- **Error**: `ApiException<AnalyticsGetOpportunitySalesByProductE254Ef71Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunitySalesByProductE254Ef71Request` | `src/Act/Requests/Analytics/AnalyticsGetOpportunitySalesByProductE254Ef71Request.cs` |
| `ActWebApiModelsAnalyticsSalesByProduct` | `src/Act/Models/ActWebApiModelsAnalyticsSalesByProduct.cs` |
| `AnalyticsGetOpportunitySalesByProductE254Ef71Error` | `src/Act/Errors/AnalyticsGetOpportunitySalesByProductE254Ef71Error.cs` |

### AnalyticsGetOpportunitySalesByRep75Fc5215

- **Signature**: `AnalyticsGetOpportunitySalesByRep75Fc5215(AnalyticsGetOpportunitySalesByRep75Fc5215Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `userIds` ← `UserIds`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsSalesByRep>`
- **Error**: `ApiException<AnalyticsGetOpportunitySalesByRep75Fc5215Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunitySalesByRep75Fc5215Request` | `src/Act/Requests/Analytics/AnalyticsGetOpportunitySalesByRep75Fc5215Request.cs` |
| `ActWebApiModelsAnalyticsSalesByRep` | `src/Act/Models/ActWebApiModelsAnalyticsSalesByRep.cs` |
| `AnalyticsGetOpportunitySalesByRep75Fc5215Error` | `src/Act/Errors/AnalyticsGetOpportunitySalesByRep75Fc5215Error.cs` |

### AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32

- **Signature**: `AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32(AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`, `UserId`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `userId` ← `UserId`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsSalesByRepDetail>`
- **Error**: `ApiException<AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Request` | `src/Act/Requests/Analytics/AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Request.cs` |
| `ActWebApiModelsAnalyticsSalesByRepDetail` | `src/Act/Models/ActWebApiModelsAnalyticsSalesByRepDetail.cs` |
| `AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Error` | `src/Act/Errors/AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Error.cs` |

### AnalyticsGetOpportunityWonVersusLost797C4A7F

- **Signature**: `AnalyticsGetOpportunityWonVersusLost797C4A7F(AnalyticsGetOpportunityWonVersusLost797C4A7FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Start`, `End`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsWonLostMetrics>`
- **Error**: `ApiException<AnalyticsGetOpportunityWonVersusLost797C4A7FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetOpportunityWonVersusLost797C4A7FRequest` | `src/Act/Requests/Analytics/AnalyticsGetOpportunityWonVersusLost797C4A7FRequest.cs` |
| `ActWebApiModelsAnalyticsWonLostMetrics` | `src/Act/Models/ActWebApiModelsAnalyticsWonLostMetrics.cs` |
| `AnalyticsGetOpportunityWonVersusLost797C4A7FError` | `src/Act/Errors/AnalyticsGetOpportunityWonVersusLost797C4A7FError.cs` |

### AnalyticsGetTopOpenOpportunities19Fbf97E

- **Signature**: `AnalyticsGetTopOpenOpportunities19Fbf97E(AnalyticsGetTopOpenOpportunities19Fbf97ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `start` ← `Start`, `end` ← `End`, `dateType` ← `DateType`, `valueType` ← `ValueType`, `probabilityValue` ← `ProbabilityValue`, `probabilityOperation` ← `ProbabilityOperation`, `amountValue` ← `AmountValue`, `amountOperation` ← `AmountOperation`, `omitPrivate` ← `OmitPrivate`, `max` ← `Max`, `typeIds` ← `TypeIds`, `userIds` ← `UserIds`, `stageIds` ← `StageIds`, `pickListItemIds` ← `PickListItemIds`, `statuses` ← `Statuses`
- **Returns**: `IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>`
- **Error**: `ApiException<AnalyticsGetTopOpenOpportunities19Fbf97EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AnalyticsGetTopOpenOpportunities19Fbf97ERequest` | `src/Act/Requests/Analytics/AnalyticsGetTopOpenOpportunities19Fbf97ERequest.cs` |
| `ActWebApiModelsAnalyticsPipelineOpportunity` | `src/Act/Models/ActWebApiModelsAnalyticsPipelineOpportunity.cs` |
| `AnalyticsGetTopOpenOpportunities19Fbf97EError` | `src/Act/Errors/AnalyticsGetTopOpenOpportunities19Fbf97EError.cs` |

