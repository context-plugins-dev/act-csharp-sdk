# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [ActClient](src/Act/ActClient.cs)

## ActivitySeries

> Source: [ActivitySeries](src/Act/Api/ActivitySeries.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ActivitySeriesDeleteDeprecatedFbe2Ffcb(ActivitySeriesDeleteDeprecatedFbe2FfcbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This will not remove activities that were part of the series and were rescheduled.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ActivitySeries.ActivitySeriesDeleteDeprecatedFbe2Ffcb(
        new ActivitySeriesDeleteDeprecatedFbe2FfcbRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ActivitySeriesDeleteDeprecatedFbe2FfcbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivitySeriesDeleteDeprecatedFbe2FfcbRequest](src/Act/Requests/ActivitySeries/ActivitySeriesDeleteDeprecatedFbe2FfcbRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ActivitySeriesDeleteDeprecatedFbe2FfcbError](src/Act/Errors/ActivitySeriesDeleteDeprecatedFbe2FfcbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivitySeries&gt; ActivitySeriesGetDeprecated1026Bb09(ActivitySeriesGetDeprecated1026Bb09Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ActivitySeries.ActivitySeriesGetDeprecated1026Bb09(
        new ActivitySeriesGetDeprecated1026Bb09Request { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivitySeries
}
catch (ApiException<ActivitySeriesGetDeprecated1026Bb09Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivitySeriesGetDeprecated1026Bb09Request](src/Act/Requests/ActivitySeries/ActivitySeriesGetDeprecated1026Bb09Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivitySeries](src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ActivitySeriesGetDeprecated1026Bb09Error](src/Act/Errors/ActivitySeriesGetDeprecated1026Bb09Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesActivitySeries&gt;&gt; ActivitySeriesGetDeprecatedFe2F02D8(ActivitySeriesGetDeprecatedFe2F02D8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ActivitySeries.ActivitySeriesGetDeprecatedFe2F02D8(
        new ActivitySeriesGetDeprecatedFe2F02D8Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesActivitySeries>
}
catch (ApiException<ActivitySeriesGetDeprecatedFe2F02D8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivitySeriesGetDeprecatedFe2F02D8Request](src/Act/Requests/ActivitySeries/ActivitySeriesGetDeprecatedFe2F02D8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesActivitySeries](src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ActivitySeriesGetDeprecatedFe2F02D8Error](src/Act/Errors/ActivitySeriesGetDeprecatedFe2F02D8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivitySeries&gt; ActivitySeriesPatchDeprecated70F1Ee46(ActivitySeriesPatchDeprecated70F1Ee46Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ActivitySeries.ActivitySeriesPatchDeprecated70F1Ee46(
        new ActivitySeriesPatchDeprecated70F1Ee46Request { IdTemplate = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivitySeries
}
catch (ApiException<ActivitySeriesPatchDeprecated70F1Ee46Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivitySeriesPatchDeprecated70F1Ee46Request](src/Act/Requests/ActivitySeries/ActivitySeriesPatchDeprecated70F1Ee46Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivitySeries](src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ActivitySeriesPatchDeprecated70F1Ee46Error](src/Act/Errors/ActivitySeriesPatchDeprecated70F1Ee46Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivitySeries&gt; ActivitySeriesPostDeprecated3028Aef2(ActivitySeriesPostDeprecated3028Aef2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ActivitySeries.ActivitySeriesPostDeprecated3028Aef2(
        new ActivitySeriesPostDeprecated3028Aef2Request());
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivitySeries
}
catch (ApiException<ActivitySeriesPostDeprecated3028Aef2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivitySeriesPostDeprecated3028Aef2Request](src/Act/Requests/ActivitySeries/ActivitySeriesPostDeprecated3028Aef2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivitySeries](src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ActivitySeriesPostDeprecated3028Aef2Error](src/Act/Errors/ActivitySeriesPostDeprecated3028Aef2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivitySeries&gt; ActivitySeriesPutDeprecatedCda0E3Cc(ActivitySeriesPutDeprecatedCda0E3CcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.ActivitySeries.ActivitySeriesPutDeprecatedCda0E3Cc(
        new ActivitySeriesPutDeprecatedCda0E3CcRequest { IdTemplate = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivitySeries
}
catch (ApiException<ActivitySeriesPutDeprecatedCda0E3CcError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivitySeriesPutDeprecatedCda0E3CcRequest](src/Act/Requests/ActivitySeries/ActivitySeriesPutDeprecatedCda0E3CcRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivitySeries](src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ActivitySeriesPutDeprecatedCda0E3CcError](src/Act/Errors/ActivitySeriesPutDeprecatedCda0E3CcError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Analytics

> Source: [Analytics](src/Act/Api/Analytics.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsUserActivityDetail&gt;&gt; AnalyticsGetActivityByUserDetails703Ca4Fb(AnalyticsGetActivityByUserDetails703Ca4FbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetActivityByUserDetails703Ca4Fb(
        new AnalyticsGetActivityByUserDetails703Ca4FbRequest
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            TypeIds = ["some example string"],
            UserId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsUserActivityDetail>
}
catch (ApiException<AnalyticsGetActivityByUserDetails703Ca4FbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetActivityByUserDetails703Ca4FbRequest](src/Act/Requests/Analytics/AnalyticsGetActivityByUserDetails703Ca4FbRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsUserActivityDetail](src/Act/Models/ActWebApiModelsAnalyticsUserActivityDetail.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetActivityByUserDetails703Ca4FbError](src/Act/Errors/AnalyticsGetActivityByUserDetails703Ca4FbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsUserActivityCount&gt;&gt; AnalyticsGetActivityByUserEe78D56B(AnalyticsGetActivityByUserEe78D56BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetActivityByUserEe78D56B(
        new AnalyticsGetActivityByUserEe78D56BRequest
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsUserActivityCount>
}
catch (ApiException<AnalyticsGetActivityByUserEe78D56BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetActivityByUserEe78D56BRequest](src/Act/Requests/Analytics/AnalyticsGetActivityByUserEe78D56BRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsUserActivityCount](src/Act/Models/ActWebApiModelsAnalyticsUserActivityCount.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetActivityByUserEe78D56BError](src/Act/Errors/AnalyticsGetActivityByUserEe78D56BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsCampaignLeadInfo&gt;&gt; AnalyticsGetCampaignLeadInfoE08Ec92C(AnalyticsGetCampaignLeadInfoE08Ec92CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetCampaignLeadInfoE08Ec92C(
        new AnalyticsGetCampaignLeadInfoE08Ec92CRequest
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsCampaignLeadInfo>
}
catch (ApiException<AnalyticsGetCampaignLeadInfoE08Ec92CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetCampaignLeadInfoE08Ec92CRequest](src/Act/Requests/Analytics/AnalyticsGetCampaignLeadInfoE08Ec92CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsCampaignLeadInfo](src/Act/Models/ActWebApiModelsAnalyticsCampaignLeadInfo.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetCampaignLeadInfoE08Ec92CError](src/Act/Errors/AnalyticsGetCampaignLeadInfoE08Ec92CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsMarketingLead&gt;&gt; AnalyticsGetCampaignLeads417Af467(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetCampaignLeads417Af467();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsMarketingLead>
}
catch (ApiException<AnalyticsGetCampaignLeads417Af467Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsMarketingLead](src/Act/Models/ActWebApiModelsAnalyticsMarketingLead.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetCampaignLeads417Af467Error](src/Act/Errors/AnalyticsGetCampaignLeads417Af467Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsCampaignResult&gt;&gt; AnalyticsGetCampaignResults0F89Cfc0(AnalyticsGetCampaignResults0F89Cfc0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetCampaignResults0F89Cfc0(
        new AnalyticsGetCampaignResults0F89Cfc0Request
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsCampaignResult>
}
catch (ApiException<AnalyticsGetCampaignResults0F89Cfc0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetCampaignResults0F89Cfc0Request](src/Act/Requests/Analytics/AnalyticsGetCampaignResults0F89Cfc0Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsCampaignResult](src/Act/Models/ActWebApiModelsAnalyticsCampaignResult.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetCampaignResults0F89Cfc0Error](src/Act/Errors/AnalyticsGetCampaignResults0F89Cfc0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsCampaignInfo&gt;&gt; AnalyticsGetCampaignSent4B94D20E(AnalyticsGetCampaignSent4B94D20ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetCampaignSent4B94D20E(new AnalyticsGetCampaignSent4B94D20ERequest
    {
        Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsCampaignInfo>
}
catch (ApiException<AnalyticsGetCampaignSent4B94D20EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetCampaignSent4B94D20ERequest](src/Act/Requests/Analytics/AnalyticsGetCampaignSent4B94D20ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsCampaignInfo](src/Act/Models/ActWebApiModelsAnalyticsCampaignInfo.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetCampaignSent4B94D20EError](src/Act/Errors/AnalyticsGetCampaignSent4B94D20EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsAnalyticsCustomData&gt; AnalyticsGetCustomDataDetailsAe15B56B(AnalyticsGetCustomDataDetailsAe15B56BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetCustomDataDetailsAe15B56B(
        new AnalyticsGetCustomDataDetailsAe15B56BRequest
        {
            Entityname = "some example string",
            Field = "some example string",
            FieldValue = "some example string",
        });
    // TODO: Handle 'response' of type ActWebApiModelsAnalyticsCustomData
}
catch (ApiException<AnalyticsGetCustomDataDetailsAe15B56BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetCustomDataDetailsAe15B56BRequest](src/Act/Requests/Analytics/AnalyticsGetCustomDataDetailsAe15B56BRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsAnalyticsCustomData](src/Act/Models/ActWebApiModelsAnalyticsCustomData.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetCustomDataDetailsAe15B56BError](src/Act/Errors/AnalyticsGetCustomDataDetailsAe15B56BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsAnalyticsCustomData&gt; AnalyticsGetCustomDataB83Cb8C8(AnalyticsGetCustomDataB83Cb8C8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetCustomDataB83Cb8C8(new AnalyticsGetCustomDataB83Cb8C8Request
    {
        Entityname = "some example string",
        Field = "some example string",
        Operation = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsAnalyticsCustomData
}
catch (ApiException<AnalyticsGetCustomDataB83Cb8C8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetCustomDataB83Cb8C8Request](src/Act/Requests/Analytics/AnalyticsGetCustomDataB83Cb8C8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsAnalyticsCustomData](src/Act/Models/ActWebApiModelsAnalyticsCustomData.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetCustomDataB83Cb8C8Error](src/Act/Errors/AnalyticsGetCustomDataB83Cb8C8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsAnalyticsEmarketingHistory&gt; AnalyticsGetEmarketingHistory1Fecbf61(AnalyticsGetEmarketingHistory1Fecbf61Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetEmarketingHistory1Fecbf61(
        new AnalyticsGetEmarketingHistory1Fecbf61Request
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type ActWebApiModelsAnalyticsEmarketingHistory
}
catch (ApiException<AnalyticsGetEmarketingHistory1Fecbf61Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetEmarketingHistory1Fecbf61Request](src/Act/Requests/Analytics/AnalyticsGetEmarketingHistory1Fecbf61Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsAnalyticsEmarketingHistory](src/Act/Models/ActWebApiModelsAnalyticsEmarketingHistory.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetEmarketingHistory1Fecbf61Error](src/Act/Errors/AnalyticsGetEmarketingHistory1Fecbf61Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsAnalyticsKpiData&gt; AnalyticsGetKpiData4Dfff7Fb(AnalyticsGetKpiData4Dfff7FbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetKpiData4Dfff7Fb(new AnalyticsGetKpiData4Dfff7FbRequest
    {
        GroupName = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsAnalyticsKpiData
}
catch (ApiException<AnalyticsGetKpiData4Dfff7FbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetKpiData4Dfff7FbRequest](src/Act/Requests/Analytics/AnalyticsGetKpiData4Dfff7FbRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsAnalyticsKpiData](src/Act/Models/ActWebApiModelsAnalyticsKpiData.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetKpiData4Dfff7FbError](src/Act/Errors/AnalyticsGetKpiData4Dfff7FbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsTaskListActivity&gt;&gt; AnalyticsGetLimitedTaskListActivities65Ecb9F3(AnalyticsGetLimitedTaskListActivities65Ecb9F3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetLimitedTaskListActivities65Ecb9F3(
        new AnalyticsGetLimitedTaskListActivities65Ecb9F3Request
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsTaskListActivity>
}
catch (ApiException<AnalyticsGetLimitedTaskListActivities65Ecb9F3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetLimitedTaskListActivities65Ecb9F3Request](src/Act/Requests/Analytics/AnalyticsGetLimitedTaskListActivities65Ecb9F3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsTaskListActivity](src/Act/Models/ActWebApiModelsAnalyticsTaskListActivity.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetLimitedTaskListActivities65Ecb9F3Error](src/Act/Errors/AnalyticsGetLimitedTaskListActivities65Ecb9F3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue&gt;&gt; AnalyticsGetOpportunityActualVersusPredictedRevenue3Dbfebce(AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityActualVersusPredictedRevenue3Dbfebce(
        new AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceRequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue>
}
catch (ApiException<AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceRequest](src/Act/Requests/Analytics/AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue](src/Act/Models/ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceError](src/Act/Errors/AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsTimeInStage&gt;&gt; AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3(AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3(
        new AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Request
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsTimeInStage>
}
catch (ApiException<AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Request](src/Act/Requests/Analytics/AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsTimeInStage](src/Act/Models/ActWebApiModelsAnalyticsTimeInStage.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Error](src/Act/Errors/AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsCloseReasonCount&gt;&gt; AnalyticsGetOpportunityCloseReasonCountAbe6C32D(AnalyticsGetOpportunityCloseReasonCountAbe6C32DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityCloseReasonCountAbe6C32D(
        new AnalyticsGetOpportunityCloseReasonCountAbe6C32DRequest
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            Status = Status.Open,
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsCloseReasonCount>
}
catch (ApiException<AnalyticsGetOpportunityCloseReasonCountAbe6C32DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityCloseReasonCountAbe6C32DRequest](src/Act/Requests/Analytics/AnalyticsGetOpportunityCloseReasonCountAbe6C32DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsCloseReasonCount](src/Act/Models/ActWebApiModelsAnalyticsCloseReasonCount.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityCloseReasonCountAbe6C32DError](src/Act/Errors/AnalyticsGetOpportunityCloseReasonCountAbe6C32DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsCloseReasonDetails&gt;&gt; AnalyticsGetOpportunityCloseReasonDetails6Bba1207(AnalyticsGetOpportunityCloseReasonDetails6Bba1207Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityCloseReasonDetails6Bba1207(
        new AnalyticsGetOpportunityCloseReasonDetails6Bba1207Request
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            Status = Status.Open,
            CloseReason = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsCloseReasonDetails>
}
catch (ApiException<AnalyticsGetOpportunityCloseReasonDetails6Bba1207Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityCloseReasonDetails6Bba1207Request](src/Act/Requests/Analytics/AnalyticsGetOpportunityCloseReasonDetails6Bba1207Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsCloseReasonDetails](src/Act/Models/ActWebApiModelsAnalyticsCloseReasonDetails.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityCloseReasonDetails6Bba1207Error](src/Act/Errors/AnalyticsGetOpportunityCloseReasonDetails6Bba1207Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsOpportunityStageCount&gt;&gt; AnalyticsGetOpportunityCountByStagesCd8840Ae(AnalyticsGetOpportunityCountByStagesCd8840AeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityCountByStagesCd8840Ae(
        new AnalyticsGetOpportunityCountByStagesCd8840AeRequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsOpportunityStageCount>
}
catch (ApiException<AnalyticsGetOpportunityCountByStagesCd8840AeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityCountByStagesCd8840AeRequest](src/Act/Requests/Analytics/AnalyticsGetOpportunityCountByStagesCd8840AeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsOpportunityStageCount](src/Act/Models/ActWebApiModelsAnalyticsOpportunityStageCount.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityCountByStagesCd8840AeError](src/Act/Errors/AnalyticsGetOpportunityCountByStagesCd8840AeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsForecastByProductDetail&gt;&gt; AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8(AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8(
        new AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Request { ProductId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsForecastByProductDetail>
}
catch (ApiException<AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Request](src/Act/Requests/Analytics/AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsForecastByProductDetail](src/Act/Models/ActWebApiModelsAnalyticsForecastByProductDetail.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Error](src/Act/Errors/AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsForecastByProduct&gt;&gt; AnalyticsGetOpportunityForecastByProduct6A5F800E(AnalyticsGetOpportunityForecastByProduct6A5F800ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityForecastByProduct6A5F800E(
        new AnalyticsGetOpportunityForecastByProduct6A5F800ERequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsForecastByProduct>
}
catch (ApiException<AnalyticsGetOpportunityForecastByProduct6A5F800EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityForecastByProduct6A5F800ERequest](src/Act/Requests/Analytics/AnalyticsGetOpportunityForecastByProduct6A5F800ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsForecastByProduct](src/Act/Models/ActWebApiModelsAnalyticsForecastByProduct.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityForecastByProduct6A5F800EError](src/Act/Errors/AnalyticsGetOpportunityForecastByProduct6A5F800EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsForecastByRepDetail&gt;&gt; AnalyticsGetOpportunityForecastByRepDetails987464Ae(AnalyticsGetOpportunityForecastByRepDetails987464AeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityForecastByRepDetails987464Ae(
        new AnalyticsGetOpportunityForecastByRepDetails987464AeRequest { UserId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsForecastByRepDetail>
}
catch (ApiException<AnalyticsGetOpportunityForecastByRepDetails987464AeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityForecastByRepDetails987464AeRequest](src/Act/Requests/Analytics/AnalyticsGetOpportunityForecastByRepDetails987464AeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsForecastByRepDetail](src/Act/Models/ActWebApiModelsAnalyticsForecastByRepDetail.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityForecastByRepDetails987464AeError](src/Act/Errors/AnalyticsGetOpportunityForecastByRepDetails987464AeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsForecastByRep&gt;&gt; AnalyticsGetOpportunityForecastByRepF4797D7A(AnalyticsGetOpportunityForecastByRepF4797D7ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityForecastByRepF4797D7A(
        new AnalyticsGetOpportunityForecastByRepF4797D7ARequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsForecastByRep>
}
catch (ApiException<AnalyticsGetOpportunityForecastByRepF4797D7AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityForecastByRepF4797D7ARequest](src/Act/Requests/Analytics/AnalyticsGetOpportunityForecastByRepF4797D7ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsForecastByRep](src/Act/Models/ActWebApiModelsAnalyticsForecastByRep.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityForecastByRepF4797D7AError](src/Act/Errors/AnalyticsGetOpportunityForecastByRepF4797D7AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsPipelineOpportunity&gt;&gt; AnalyticsGetOpportunityInPipeline139Fd0C7(AnalyticsGetOpportunityInPipeline139Fd0C7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityInPipeline139Fd0C7(
        new AnalyticsGetOpportunityInPipeline139Fd0C7Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>
}
catch (ApiException<AnalyticsGetOpportunityInPipeline139Fd0C7Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityInPipeline139Fd0C7Request](src/Act/Requests/Analytics/AnalyticsGetOpportunityInPipeline139Fd0C7Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsPipelineOpportunity](src/Act/Models/ActWebApiModelsAnalyticsPipelineOpportunity.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityInPipeline139Fd0C7Error](src/Act/Errors/AnalyticsGetOpportunityInPipeline139Fd0C7Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsPipelineOpportunity&gt;&gt; AnalyticsGetOpportunityInPipeline28599Da0(AnalyticsGetOpportunityInPipeline28599Da0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityInPipeline28599Da0(
        new AnalyticsGetOpportunityInPipeline28599Da0Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>
}
catch (ApiException<AnalyticsGetOpportunityInPipeline28599Da0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityInPipeline28599Da0Request](src/Act/Requests/Analytics/AnalyticsGetOpportunityInPipeline28599Da0Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsPipelineOpportunity](src/Act/Models/ActWebApiModelsAnalyticsPipelineOpportunity.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityInPipeline28599Da0Error](src/Act/Errors/AnalyticsGetOpportunityInPipeline28599Da0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsPeriodicRevenueAndCost&gt;&gt; AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8(AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8(
        new AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsPeriodicRevenueAndCost>
}
catch (ApiException<AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Request](src/Act/Requests/Analytics/AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsPeriodicRevenueAndCost](src/Act/Models/ActWebApiModelsAnalyticsPeriodicRevenueAndCost.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Error](src/Act/Errors/AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsSalesByProductDetail&gt;&gt; AnalyticsGetOpportunitySalesByProductDetails89Ce77Dd(AnalyticsGetOpportunitySalesByProductDetails89Ce77DdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunitySalesByProductDetails89Ce77Dd(
        new AnalyticsGetOpportunitySalesByProductDetails89Ce77DdRequest
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            ProductId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsSalesByProductDetail>
}
catch (ApiException<AnalyticsGetOpportunitySalesByProductDetails89Ce77DdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunitySalesByProductDetails89Ce77DdRequest](src/Act/Requests/Analytics/AnalyticsGetOpportunitySalesByProductDetails89Ce77DdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsSalesByProductDetail](src/Act/Models/ActWebApiModelsAnalyticsSalesByProductDetail.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunitySalesByProductDetails89Ce77DdError](src/Act/Errors/AnalyticsGetOpportunitySalesByProductDetails89Ce77DdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsSalesByProduct&gt;&gt; AnalyticsGetOpportunitySalesByProductE254Ef71(AnalyticsGetOpportunitySalesByProductE254Ef71Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunitySalesByProductE254Ef71(
        new AnalyticsGetOpportunitySalesByProductE254Ef71Request
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsSalesByProduct>
}
catch (ApiException<AnalyticsGetOpportunitySalesByProductE254Ef71Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunitySalesByProductE254Ef71Request](src/Act/Requests/Analytics/AnalyticsGetOpportunitySalesByProductE254Ef71Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsSalesByProduct](src/Act/Models/ActWebApiModelsAnalyticsSalesByProduct.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunitySalesByProductE254Ef71Error](src/Act/Errors/AnalyticsGetOpportunitySalesByProductE254Ef71Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsSalesByRepDetail&gt;&gt; AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32(AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32(
        new AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Request
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            UserId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsSalesByRepDetail>
}
catch (ApiException<AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Request](src/Act/Requests/Analytics/AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsSalesByRepDetail](src/Act/Models/ActWebApiModelsAnalyticsSalesByRepDetail.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Error](src/Act/Errors/AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsSalesByRep&gt;&gt; AnalyticsGetOpportunitySalesByRep75Fc5215(AnalyticsGetOpportunitySalesByRep75Fc5215Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunitySalesByRep75Fc5215(
        new AnalyticsGetOpportunitySalesByRep75Fc5215Request
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsSalesByRep>
}
catch (ApiException<AnalyticsGetOpportunitySalesByRep75Fc5215Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunitySalesByRep75Fc5215Request](src/Act/Requests/Analytics/AnalyticsGetOpportunitySalesByRep75Fc5215Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsSalesByRep](src/Act/Models/ActWebApiModelsAnalyticsSalesByRep.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunitySalesByRep75Fc5215Error](src/Act/Errors/AnalyticsGetOpportunitySalesByRep75Fc5215Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsWonLostMetrics&gt;&gt; AnalyticsGetOpportunityWonVersusLost797C4A7F(AnalyticsGetOpportunityWonVersusLost797C4A7FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetOpportunityWonVersusLost797C4A7F(
        new AnalyticsGetOpportunityWonVersusLost797C4A7FRequest
        {
            Start = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
            End = DateTimeOffset.Parse("2024-01-15T09:30:00Z"),
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsWonLostMetrics>
}
catch (ApiException<AnalyticsGetOpportunityWonVersusLost797C4A7FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetOpportunityWonVersusLost797C4A7FRequest](src/Act/Requests/Analytics/AnalyticsGetOpportunityWonVersusLost797C4A7FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsWonLostMetrics](src/Act/Models/ActWebApiModelsAnalyticsWonLostMetrics.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetOpportunityWonVersusLost797C4A7FError](src/Act/Errors/AnalyticsGetOpportunityWonVersusLost797C4A7FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsAnalyticsPipelineOpportunity&gt;&gt; AnalyticsGetTopOpenOpportunities19Fbf97E(AnalyticsGetTopOpenOpportunities19Fbf97ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Analytics.AnalyticsGetTopOpenOpportunities19Fbf97E(
        new AnalyticsGetTopOpenOpportunities19Fbf97ERequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>
}
catch (ApiException<AnalyticsGetTopOpenOpportunities19Fbf97EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AnalyticsGetTopOpenOpportunities19Fbf97ERequest](src/Act/Requests/Analytics/AnalyticsGetTopOpenOpportunities19Fbf97ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsAnalyticsPipelineOpportunity](src/Act/Models/ActWebApiModelsAnalyticsPipelineOpportunity.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[AnalyticsGetTopOpenOpportunities19Fbf97EError](src/Act/Errors/AnalyticsGetTopOpenOpportunities19Fbf97EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Cors

> Source: [Cors](src/Act/Api/Cors.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CorsDeleteAllowedCorsOriginC0A842D5(CorsDeleteAllowedCorsOriginC0A842D5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cors.CorsDeleteAllowedCorsOriginC0A842D5(new CorsDeleteAllowedCorsOriginC0A842D5Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CorsDeleteAllowedCorsOriginC0A842D5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CorsDeleteAllowedCorsOriginC0A842D5Request](src/Act/Requests/Cors/CorsDeleteAllowedCorsOriginC0A842D5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CorsDeleteAllowedCorsOriginC0A842D5Error](src/Act/Errors/CorsDeleteAllowedCorsOriginC0A842D5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; CorsGetAllowedCors656A6Dca(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cors.CorsGetAllowedCors656A6Dca();
    // TODO: Handle 'response' of type string
}
catch (ApiException<CorsGetAllowedCors656A6DcaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CorsGetAllowedCors656A6DcaError](src/Act/Errors/CorsGetAllowedCors656A6DcaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; CorsGetAllowedCors949584D1(CorsGetAllowedCors949584D1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cors.CorsGetAllowedCors949584D1(new CorsGetAllowedCors949584D1Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CorsGetAllowedCors949584D1Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CorsGetAllowedCors949584D1Request](src/Act/Requests/Cors/CorsGetAllowedCors949584D1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CorsGetAllowedCors949584D1Error](src/Act/Errors/CorsGetAllowedCors949584D1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;string&gt; CorsPutAllowedCorsOriginFd355C2F(CorsPutAllowedCorsOriginFd355C2FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Cors.CorsPutAllowedCorsOriginFd355C2F(new CorsPutAllowedCorsOriginFd355C2FRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type string
}
catch (ApiException<CorsPutAllowedCorsOriginFd355C2FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CorsPutAllowedCorsOriginFd355C2FRequest](src/Act/Requests/Cors/CorsPutAllowedCorsOriginFd355C2FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>string</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CorsPutAllowedCorsOriginFd355C2FError](src/Act/Errors/CorsPutAllowedCorsOriginFd355C2FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Calendar

> Source: [Calendar](src/Act/Api/Calendar.cs)

<details>
<summary><code>Task&lt;ActWebApiModelsCalendarCalendarPreferences&gt; CalendarGetPreferencesAd38D5Be(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendar.CalendarGetPreferencesAd38D5Be();
    // TODO: Handle 'response' of type ActWebApiModelsCalendarCalendarPreferences
}
catch (ApiException<CalendarGetPreferencesAd38D5BeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCalendarCalendarPreferences](src/Act/Models/ActWebApiModelsCalendarCalendarPreferences.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CalendarGetPreferencesAd38D5BeError](src/Act/Errors/CalendarGetPreferencesAd38D5BeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsCalendarSchedule&gt; CalendarGet4342D274(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendar.CalendarGet4342D274();
    // TODO: Handle 'response' of type ActWebApiModelsCalendarSchedule
}
catch (ApiException<CalendarGet4342D274Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCalendarSchedule](src/Act/Models/ActWebApiModelsCalendarSchedule.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CalendarGet4342D274Error](src/Act/Errors/CalendarGet4342D274Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsCalendarCalendarPreferences&gt; CalendarPostPreference4E44150A(CalendarPostPreference4E44150ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendar.CalendarPostPreference4E44150A(new CalendarPostPreference4E44150ARequest());
    // TODO: Handle 'response' of type ActWebApiModelsCalendarCalendarPreferences
}
catch (ApiException<CalendarPostPreference4E44150AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CalendarPostPreference4E44150ARequest](src/Act/Requests/Calendar/CalendarPostPreference4E44150ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCalendarCalendarPreferences](src/Act/Models/ActWebApiModelsCalendarCalendarPreferences.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CalendarPostPreference4E44150AError](src/Act/Errors/CalendarPostPreference4E44150AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsCalendarCalendarPreferences&gt; CalendarPutPreferenceDe71004C(CalendarPutPreferenceDe71004CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Calendar.CalendarPutPreferenceDe71004C(new CalendarPutPreferenceDe71004CRequest());
    // TODO: Handle 'response' of type ActWebApiModelsCalendarCalendarPreferences
}
catch (ApiException<CalendarPutPreferenceDe71004CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CalendarPutPreferenceDe71004CRequest](src/Act/Requests/Calendar/CalendarPutPreferenceDe71004CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCalendarCalendarPreferences](src/Act/Models/ActWebApiModelsCalendarCalendarPreferences.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CalendarPutPreferenceDe71004CError](src/Act/Errors/CalendarPutPreferenceDe71004CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Companies

> Source: [Companies](src/Act/Api/Companies.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CompaniesDeleteAssociatedCompaniesFromContactE46F5427(CompaniesDeleteAssociatedCompaniesFromContactE46F5427Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesDeleteAssociatedCompaniesFromContactE46F5427(
        new CompaniesDeleteAssociatedCompaniesFromContactE46F5427Request { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CompaniesDeleteAssociatedCompaniesFromContactE46F5427Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesDeleteAssociatedCompaniesFromContactE46F5427Request](src/Act/Requests/Companies/CompaniesDeleteAssociatedCompaniesFromContactE46F5427Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesDeleteAssociatedCompaniesFromContactE46F5427Error](src/Act/Errors/CompaniesDeleteAssociatedCompaniesFromContactE46F5427Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CompaniesDeleteAssociatedCompaniesFromContactF2Baec23(CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesDeleteAssociatedCompaniesFromContactF2Baec23(
        new CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Request
        {
            ContactId = "some example string",
            CompanyId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Request](src/Act/Requests/Companies/CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Error](src/Act/Errors/CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037(CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037(
        new CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Request
        {
            OpportunityId = "some example string",
            CompanyId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Request](src/Act/Requests/Companies/CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Error](src/Act/Errors/CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000(CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000(
        new CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Request](src/Act/Requests/Companies/CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Error](src/Act/Errors/CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CompaniesDeleteCompanyB5D7C6B0(CompaniesDeleteCompanyB5D7C6B0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesDeleteCompanyB5D7C6B0(new CompaniesDeleteCompanyB5D7C6B0Request
    {
        CompanyId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CompaniesDeleteCompanyB5D7C6B0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesDeleteCompanyB5D7C6B0Request](src/Act/Requests/Companies/CompaniesDeleteCompanyB5D7C6B0Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesDeleteCompanyB5D7C6B0Error](src/Act/Errors/CompaniesDeleteCompanyB5D7C6B0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsCompaniesCompany&gt;&gt; CompaniesGetAssociatedCompaniesByContact87388C7A(CompaniesGetAssociatedCompaniesByContact87388C7ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesGetAssociatedCompaniesByContact87388C7A(
        new CompaniesGetAssociatedCompaniesByContact87388C7ARequest { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsCompaniesCompany>
}
catch (ApiException<CompaniesGetAssociatedCompaniesByContact87388C7AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesGetAssociatedCompaniesByContact87388C7ARequest](src/Act/Requests/Companies/CompaniesGetAssociatedCompaniesByContact87388C7ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsCompaniesCompany](src/Act/Models/ActWebApiModelsCompaniesCompany.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesGetAssociatedCompaniesByContact87388C7AError](src/Act/Errors/CompaniesGetAssociatedCompaniesByContact87388C7AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsCompaniesCompany&gt;&gt; CompaniesGetAssociatedCompaniesFromActivity67Cdae40(CompaniesGetAssociatedCompaniesFromActivity67Cdae40Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesGetAssociatedCompaniesFromActivity67Cdae40(
        new CompaniesGetAssociatedCompaniesFromActivity67Cdae40Request { ActivityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsCompaniesCompany>
}
catch (ApiException<CompaniesGetAssociatedCompaniesFromActivity67Cdae40Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesGetAssociatedCompaniesFromActivity67Cdae40Request](src/Act/Requests/Companies/CompaniesGetAssociatedCompaniesFromActivity67Cdae40Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsCompaniesCompany](src/Act/Models/ActWebApiModelsCompaniesCompany.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesGetAssociatedCompaniesFromActivity67Cdae40Error](src/Act/Errors/CompaniesGetAssociatedCompaniesFromActivity67Cdae40Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsCompaniesCompany&gt;&gt; CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475(CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475(
        new CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Request
        {
            EntityName = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsCompaniesCompany>
}
catch (ApiException<CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Request](src/Act/Requests/Companies/CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsCompaniesCompany](src/Act/Models/ActWebApiModelsCompaniesCompany.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Error](src/Act/Errors/CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsCompaniesCompany&gt;&gt; CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85(CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85(
        new CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsCompaniesCompany>
}
catch (ApiException<CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Request](src/Act/Requests/Companies/CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsCompaniesCompany](src/Act/Models/ActWebApiModelsCompaniesCompany.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Error](src/Act/Errors/CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsCompaniesCompany&gt;&gt; CompaniesGetCompaniesBf3259E6(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesGetCompaniesBf3259E6();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsCompaniesCompany>
}
catch (ApiException<CompaniesGetCompaniesBf3259E6Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsCompaniesCompany](src/Act/Models/ActWebApiModelsCompaniesCompany.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesGetCompaniesBf3259E6Error](src/Act/Errors/CompaniesGetCompaniesBf3259E6Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsAccessLevel&gt; CompaniesGetCompanyAccessLevelBbd21Bbe(CompaniesGetCompanyAccessLevelBbd21BbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesGetCompanyAccessLevelBbd21Bbe(
        new CompaniesGetCompanyAccessLevelBbd21BbeRequest { CompanyId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsContactsAccessLevel
}
catch (ApiException<CompaniesGetCompanyAccessLevelBbd21BbeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesGetCompanyAccessLevelBbd21BbeRequest](src/Act/Requests/Companies/CompaniesGetCompanyAccessLevelBbd21BbeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsAccessLevel](src/Act/Models/ActWebApiModelsContactsAccessLevel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesGetCompanyAccessLevelBbd21BbeError](src/Act/Errors/CompaniesGetCompanyAccessLevelBbd21BbeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsCompaniesSubCompany&gt;&gt; CompaniesGetCompanyDivisionsE369E41D(CompaniesGetCompanyDivisionsE369E41DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesGetCompanyDivisionsE369E41D(
        new CompaniesGetCompanyDivisionsE369E41DRequest { CompanyId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsCompaniesSubCompany>
}
catch (ApiException<CompaniesGetCompanyDivisionsE369E41DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesGetCompanyDivisionsE369E41DRequest](src/Act/Requests/Companies/CompaniesGetCompanyDivisionsE369E41DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsCompaniesSubCompany](src/Act/Models/ActWebApiModelsCompaniesSubCompany.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesGetCompanyDivisionsE369E41DError](src/Act/Errors/CompaniesGetCompanyDivisionsE369E41DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsUsersWebInfo&gt;&gt; CompaniesGetCompanyWebInfo45513234(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesGetCompanyWebInfo45513234();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsUsersWebInfo>
}
catch (ApiException<CompaniesGetCompanyWebInfo45513234Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsUsersWebInfo](src/Act/Models/ActWebApiModelsUsersWebInfo.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesGetCompanyWebInfo45513234Error](src/Act/Errors/CompaniesGetCompanyWebInfo45513234Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsCompaniesCompany&gt; CompaniesGetCompanyAc884Df5(CompaniesGetCompanyAc884Df5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesGetCompanyAc884Df5(new CompaniesGetCompanyAc884Df5Request
    {
        CompanyId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsCompaniesCompany
}
catch (ApiException<CompaniesGetCompanyAc884Df5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesGetCompanyAc884Df5Request](src/Act/Requests/Companies/CompaniesGetCompanyAc884Df5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCompaniesCompany](src/Act/Models/ActWebApiModelsCompaniesCompany.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesGetCompanyAc884Df5Error](src/Act/Errors/CompaniesGetCompanyAc884Df5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsCompaniesCompany&gt; CompaniesPatchCompany316D8304(CompaniesPatchCompany316D8304Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesPatchCompany316D8304(new CompaniesPatchCompany316D8304Request
    {
        CompanyId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsCompaniesCompany
}
catch (ApiException<CompaniesPatchCompany316D8304Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesPatchCompany316D8304Request](src/Act/Requests/Companies/CompaniesPatchCompany316D8304Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCompaniesCompany](src/Act/Models/ActWebApiModelsCompaniesCompany.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesPatchCompany316D8304Error](src/Act/Errors/CompaniesPatchCompany316D8304Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsCompaniesCompany&gt; CompaniesPostCompany6941Acd1(CompaniesPostCompany6941Acd1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesPostCompany6941Acd1(new CompaniesPostCompany6941Acd1Request());
    // TODO: Handle 'response' of type ActWebApiModelsCompaniesCompany
}
catch (ApiException<CompaniesPostCompany6941Acd1Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesPostCompany6941Acd1Request](src/Act/Requests/Companies/CompaniesPostCompany6941Acd1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCompaniesCompany](src/Act/Models/ActWebApiModelsCompaniesCompany.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesPostCompany6941Acd1Error](src/Act/Errors/CompaniesPostCompany6941Acd1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContact&gt;&gt; CompaniesPutAssociatedCompaniesToContact49B35Db0(CompaniesPutAssociatedCompaniesToContact49B35Db0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesPutAssociatedCompaniesToContact49B35Db0(
        new CompaniesPutAssociatedCompaniesToContact49B35Db0Request
        {
            ContactId = "some example string",
            CompanyId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContact>
}
catch (ApiException<CompaniesPutAssociatedCompaniesToContact49B35Db0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesPutAssociatedCompaniesToContact49B35Db0Request](src/Act/Requests/Companies/CompaniesPutAssociatedCompaniesToContact49B35Db0Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContact](src/Act/Models/ActWebApiModelsContactsContact.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesPutAssociatedCompaniesToContact49B35Db0Error](src/Act/Errors/CompaniesPutAssociatedCompaniesToContact49B35Db0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContact&gt;&gt; CompaniesPutAssociatedCompaniesToContactB13F22Ef(CompaniesPutAssociatedCompaniesToContactB13F22EfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesPutAssociatedCompaniesToContactB13F22Ef(
        new CompaniesPutAssociatedCompaniesToContactB13F22EfRequest { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContact>
}
catch (ApiException<CompaniesPutAssociatedCompaniesToContactB13F22EfError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesPutAssociatedCompaniesToContactB13F22EfRequest](src/Act/Requests/Companies/CompaniesPutAssociatedCompaniesToContactB13F22EfRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContact](src/Act/Models/ActWebApiModelsContactsContact.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesPutAssociatedCompaniesToContactB13F22EfError](src/Act/Errors/CompaniesPutAssociatedCompaniesToContactB13F22EfError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContact&gt;&gt; CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2(CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2(
        new CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContact>
}
catch (ApiException<CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Request](src/Act/Requests/Companies/CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContact](src/Act/Models/ActWebApiModelsContactsContact.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Error](src/Act/Errors/CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContact&gt;&gt; CompaniesPutAssociatedCompaniesToOpportunityD9F284C2(CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesPutAssociatedCompaniesToOpportunityD9F284C2(
        new CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Request
        {
            OpportunityId = "some example string",
            CompanyId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContact>
}
catch (ApiException<CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Request](src/Act/Requests/Companies/CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContact](src/Act/Models/ActWebApiModelsContactsContact.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Error](src/Act/Errors/CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsAccessLevel&gt; CompaniesPutCompanyAccessorsF48F95Ca(CompaniesPutCompanyAccessorsF48F95CaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesPutCompanyAccessorsF48F95Ca(
        new CompaniesPutCompanyAccessorsF48F95CaRequest { CompanyId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsContactsAccessLevel
}
catch (ApiException<CompaniesPutCompanyAccessorsF48F95CaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesPutCompanyAccessorsF48F95CaRequest](src/Act/Requests/Companies/CompaniesPutCompanyAccessorsF48F95CaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsAccessLevel](src/Act/Models/ActWebApiModelsContactsAccessLevel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesPutCompanyAccessorsF48F95CaError](src/Act/Errors/CompaniesPutCompanyAccessorsF48F95CaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsAccessLevel&gt; CompaniesPutCompanyWebInfo3631Acf6(CompaniesPutCompanyWebInfo3631Acf6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesPutCompanyWebInfo3631Acf6(
        new CompaniesPutCompanyWebInfo3631Acf6Request
        {
            IdTemplate = "some example string",
            LinkId = "some example string",
        });
    // TODO: Handle 'response' of type ActWebApiModelsContactsAccessLevel
}
catch (ApiException<CompaniesPutCompanyWebInfo3631Acf6Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesPutCompanyWebInfo3631Acf6Request](src/Act/Requests/Companies/CompaniesPutCompanyWebInfo3631Acf6Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsAccessLevel](src/Act/Models/ActWebApiModelsContactsAccessLevel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesPutCompanyWebInfo3631Acf6Error](src/Act/Errors/CompaniesPutCompanyWebInfo3631Acf6Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsCompaniesCompany&gt; CompaniesPutCompanyA1350C65(CompaniesPutCompanyA1350C65Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Companies.CompaniesPutCompanyA1350C65(new CompaniesPutCompanyA1350C65Request
    {
        CompanyId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsCompaniesCompany
}
catch (ApiException<CompaniesPutCompanyA1350C65Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompaniesPutCompanyA1350C65Request](src/Act/Requests/Companies/CompaniesPutCompanyA1350C65Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCompaniesCompany](src/Act/Models/ActWebApiModelsCompaniesCompany.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CompaniesPutCompanyA1350C65Error](src/Act/Errors/CompaniesPutCompanyA1350C65Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Configurations

> Source: [Configurations](src/Act/Api/Configurations.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34F(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34F();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34FError](src/Act/Errors/ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834E(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834E();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834EError](src/Act/Errors/ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsConfigurationConfigurationDefinition&gt; ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393Bfedd(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393Bfedd();
    // TODO: Handle 'response' of type ActWebApiModelsConfigurationConfigurationDefinition
}
catch (ApiException<ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393BfeddError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsConfigurationConfigurationDefinition](src/Act/Models/ActWebApiModelsConfigurationConfigurationDefinition.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393BfeddError](src/Act/Errors/ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393BfeddError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsConfigurationConfigurationDefinition&gt; ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7(ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7(
        new ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Request { Name = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsConfigurationConfigurationDefinition
}
catch (ApiException<ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Request](src/Act/Requests/Configurations/ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsConfigurationConfigurationDefinition](src/Act/Models/ActWebApiModelsConfigurationConfigurationDefinition.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Error](src/Act/Errors/ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsConfigurationConfigurationDefinition&gt; ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9();
    // TODO: Handle 'response' of type ActWebApiModelsConfigurationConfigurationDefinition
}
catch (ApiException<ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsConfigurationConfigurationDefinition](src/Act/Models/ActWebApiModelsConfigurationConfigurationDefinition.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9Error](src/Act/Errors/ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersOpportunityPipelineViewSettings&gt; ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0();
    // TODO: Handle 'response' of type ActWebApiModelsUsersOpportunityPipelineViewSettings
}
catch (ApiException<ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersOpportunityPipelineViewSettings](src/Act/Models/ActWebApiModelsUsersOpportunityPipelineViewSettings.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0Error](src/Act/Errors/ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485(ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485(
        new ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Request());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Request](src/Act/Requests/Configurations/ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Error](src/Act/Errors/ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8(ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8(
        new ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Request { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Request](src/Act/Requests/Configurations/ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Error](src/Act/Errors/ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19Dc(ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19Dc(
        new ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcRequest](src/Act/Requests/Configurations/ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcError](src/Act/Errors/ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79A(ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Configurations.ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79A(
        new ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79ARequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79ARequest](src/Act/Requests/Configurations/ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79AError](src/Act/Errors/ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Contacts

> Source: [Contacts](src/Act/Api/Contacts.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ContactsDeleteAssociatedContactsFromCompany01636144(ContactsDeleteAssociatedContactsFromCompany01636144Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsDeleteAssociatedContactsFromCompany01636144(
        new ContactsDeleteAssociatedContactsFromCompany01636144Request { CompanyId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ContactsDeleteAssociatedContactsFromCompany01636144Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsDeleteAssociatedContactsFromCompany01636144Request](src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromCompany01636144Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsDeleteAssociatedContactsFromCompany01636144Error](src/Act/Errors/ContactsDeleteAssociatedContactsFromCompany01636144Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ContactsDeleteAssociatedContactsFromCompanyBf82Bc0F(ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsDeleteAssociatedContactsFromCompanyBf82Bc0F(
        new ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FRequest
        {
            CompanyId = "some example string",
            ContactId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FRequest](src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FError](src/Act/Errors/ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ContactsDeleteAssociatedContactsFromGroup62F8F0Fa(ContactsDeleteAssociatedContactsFromGroup62F8F0FaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsDeleteAssociatedContactsFromGroup62F8F0Fa(
        new ContactsDeleteAssociatedContactsFromGroup62F8F0FaRequest
        {
            GroupId = "some example string",
            ContactId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ContactsDeleteAssociatedContactsFromGroup62F8F0FaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsDeleteAssociatedContactsFromGroup62F8F0FaRequest](src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromGroup62F8F0FaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsDeleteAssociatedContactsFromGroup62F8F0FaError](src/Act/Errors/ContactsDeleteAssociatedContactsFromGroup62F8F0FaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ContactsDeleteAssociatedContactsFromGroupAcb6D180(ContactsDeleteAssociatedContactsFromGroupAcb6D180Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsDeleteAssociatedContactsFromGroupAcb6D180(
        new ContactsDeleteAssociatedContactsFromGroupAcb6D180Request { GroupId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ContactsDeleteAssociatedContactsFromGroupAcb6D180Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsDeleteAssociatedContactsFromGroupAcb6D180Request](src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromGroupAcb6D180Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsDeleteAssociatedContactsFromGroupAcb6D180Error](src/Act/Errors/ContactsDeleteAssociatedContactsFromGroupAcb6D180Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2(ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2(
        new ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Request](src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Error](src/Act/Errors/ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsDeleteAssociatedContactsFromOpportunity474A1A27(ContactsDeleteAssociatedContactsFromOpportunity474A1A27Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsDeleteAssociatedContactsFromOpportunity474A1A27(
        new ContactsDeleteAssociatedContactsFromOpportunity474A1A27Request
        {
            OpportunityId = "some example string",
            ContactId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsDeleteAssociatedContactsFromOpportunity474A1A27Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsDeleteAssociatedContactsFromOpportunity474A1A27Request](src/Act/Requests/Contacts/ContactsDeleteAssociatedContactsFromOpportunity474A1A27Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsDeleteAssociatedContactsFromOpportunity474A1A27Error](src/Act/Errors/ContactsDeleteAssociatedContactsFromOpportunity474A1A27Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ContactsDeleteContact59870332(ContactsDeleteContact59870332Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsDeleteContact59870332(new ContactsDeleteContact59870332Request
    {
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ContactsDeleteContact59870332Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsDeleteContact59870332Request](src/Act/Requests/Contacts/ContactsDeleteContact59870332Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsDeleteContact59870332Error](src/Act/Errors/ContactsDeleteContact59870332Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsGetAssociatedContactsFromCompany34A1C438(ContactsGetAssociatedContactsFromCompany34A1C438Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetAssociatedContactsFromCompany34A1C438(
        new ContactsGetAssociatedContactsFromCompany34A1C438Request { CompanyId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsGetAssociatedContactsFromCompany34A1C438Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetAssociatedContactsFromCompany34A1C438Request](src/Act/Requests/Contacts/ContactsGetAssociatedContactsFromCompany34A1C438Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetAssociatedContactsFromCompany34A1C438Error](src/Act/Errors/ContactsGetAssociatedContactsFromCompany34A1C438Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsGetAssociatedContactsFromCustomEntity6197F6E7(ContactsGetAssociatedContactsFromCustomEntity6197F6E7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetAssociatedContactsFromCustomEntity6197F6E7(
        new ContactsGetAssociatedContactsFromCustomEntity6197F6E7Request
        {
            EntityName = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsGetAssociatedContactsFromCustomEntity6197F6E7Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetAssociatedContactsFromCustomEntity6197F6E7Request](src/Act/Requests/Contacts/ContactsGetAssociatedContactsFromCustomEntity6197F6E7Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetAssociatedContactsFromCustomEntity6197F6E7Error](src/Act/Errors/ContactsGetAssociatedContactsFromCustomEntity6197F6E7Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsGetAssociatedContactsFromGroup8Fb71684(ContactsGetAssociatedContactsFromGroup8Fb71684Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetAssociatedContactsFromGroup8Fb71684(
        new ContactsGetAssociatedContactsFromGroup8Fb71684Request { GroupId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsGetAssociatedContactsFromGroup8Fb71684Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetAssociatedContactsFromGroup8Fb71684Request](src/Act/Requests/Contacts/ContactsGetAssociatedContactsFromGroup8Fb71684Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetAssociatedContactsFromGroup8Fb71684Error](src/Act/Errors/ContactsGetAssociatedContactsFromGroup8Fb71684Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsGetAssociatedContactsFromOpportunity25342Ca2(ContactsGetAssociatedContactsFromOpportunity25342Ca2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetAssociatedContactsFromOpportunity25342Ca2(
        new ContactsGetAssociatedContactsFromOpportunity25342Ca2Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsGetAssociatedContactsFromOpportunity25342Ca2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetAssociatedContactsFromOpportunity25342Ca2Request](src/Act/Requests/Contacts/ContactsGetAssociatedContactsFromOpportunity25342Ca2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetAssociatedContactsFromOpportunity25342Ca2Error](src/Act/Errors/ContactsGetAssociatedContactsFromOpportunity25342Ca2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsAccessLevel&gt; ContactsGetContactAccessLevel1Fd81Cbe(ContactsGetContactAccessLevel1Fd81CbeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetContactAccessLevel1Fd81Cbe(
        new ContactsGetContactAccessLevel1Fd81CbeRequest { ContactId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsContactsAccessLevel
}
catch (ApiException<ContactsGetContactAccessLevel1Fd81CbeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetContactAccessLevel1Fd81CbeRequest](src/Act/Requests/Contacts/ContactsGetContactAccessLevel1Fd81CbeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsAccessLevel](src/Act/Models/ActWebApiModelsContactsAccessLevel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetContactAccessLevel1Fd81CbeError](src/Act/Errors/ContactsGetContactAccessLevel1Fd81CbeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsUsersWebInfo&gt;&gt; ContactsGetContactWebInfo52862Aa8(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetContactWebInfo52862Aa8();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsUsersWebInfo>
}
catch (ApiException<ContactsGetContactWebInfo52862Aa8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsUsersWebInfo](src/Act/Models/ActWebApiModelsUsersWebInfo.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetContactWebInfo52862Aa8Error](src/Act/Errors/ContactsGetContactWebInfo52862Aa8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt; ContactsGetContactE09Eb702(ContactsGetContactE09Eb702Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetContactE09Eb702(new ContactsGetContactE09Eb702Request
    {
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsContactsContactActWebApiContactsApi
}
catch (ApiException<ContactsGetContactE09Eb702Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetContactE09Eb702Request](src/Act/Requests/Contacts/ContactsGetContactE09Eb702Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetContactE09Eb702Error](src/Act/Errors/ContactsGetContactE09Eb702Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsGetContactsByGroupArray1477F23B(ContactsGetContactsByGroupArray1477F23BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetContactsByGroupArray1477F23B(
        new ContactsGetContactsByGroupArray1477F23BRequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsGetContactsByGroupArray1477F23BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetContactsByGroupArray1477F23BRequest](src/Act/Requests/Contacts/ContactsGetContactsByGroupArray1477F23BRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetContactsByGroupArray1477F23BError](src/Act/Errors/ContactsGetContactsByGroupArray1477F23BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsGetContactsByIds55F074Bd(ContactsGetContactsByIds55F074BdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetContactsByIds55F074Bd(new ContactsGetContactsByIds55F074BdRequest
    {
        Ids = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsGetContactsByIds55F074BdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetContactsByIds55F074BdRequest](src/Act/Requests/Contacts/ContactsGetContactsByIds55F074BdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetContactsByIds55F074BdError](src/Act/Errors/ContactsGetContactsByIds55F074BdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsGetContactsNearby79C9A6E2(ContactsGetContactsNearby79C9A6E2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetContactsNearby79C9A6E2(new ContactsGetContactsNearby79C9A6E2Request
    {
        Latitude = 1.5d,
        Longitude = 1.5d,
        Radius = 1,
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsGetContactsNearby79C9A6E2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetContactsNearby79C9A6E2Request](src/Act/Requests/Contacts/ContactsGetContactsNearby79C9A6E2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetContactsNearby79C9A6E2Error](src/Act/Errors/ContactsGetContactsNearby79C9A6E2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsGetContacts70C5959A(ContactsGetContacts70C5959ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetContacts70C5959A(new ContactsGetContacts70C5959ARequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsGetContacts70C5959AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetContacts70C5959ARequest](src/Act/Requests/Contacts/ContactsGetContacts70C5959ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetContacts70C5959AError](src/Act/Errors/ContactsGetContacts70C5959AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt; ContactsGetMyRecordA9Bca3Eb(ContactsGetMyRecordA9Bca3EbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsGetMyRecordA9Bca3Eb(new ContactsGetMyRecordA9Bca3EbRequest());
    // TODO: Handle 'response' of type ActWebApiModelsContactsContactActWebApiContactsApi
}
catch (ApiException<ContactsGetMyRecordA9Bca3EbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsGetMyRecordA9Bca3EbRequest](src/Act/Requests/Contacts/ContactsGetMyRecordA9Bca3EbRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsGetMyRecordA9Bca3EbError](src/Act/Errors/ContactsGetMyRecordA9Bca3EbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt; ContactsPatchContact7296Ff7D(ContactsPatchContact7296Ff7DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPatchContact7296Ff7D(new ContactsPatchContact7296Ff7DRequest
    {
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsContactsContactActWebApiContactsApi
}
catch (ApiException<ContactsPatchContact7296Ff7DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPatchContact7296Ff7DRequest](src/Act/Requests/Contacts/ContactsPatchContact7296Ff7DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPatchContact7296Ff7DError](src/Act/Errors/ContactsPatchContact7296Ff7DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt; ContactsPostContact03914590(ContactsPostContact03914590Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPostContact03914590(new ContactsPostContact03914590Request());
    // TODO: Handle 'response' of type ActWebApiModelsContactsContactActWebApiContactsApi
}
catch (ApiException<ContactsPostContact03914590Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPostContact03914590Request](src/Act/Requests/Contacts/ContactsPostContact03914590Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPostContact03914590Error](src/Act/Errors/ContactsPostContact03914590Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsPutAssociatedContactsToCompany621Af2E3(ContactsPutAssociatedContactsToCompany621Af2E3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutAssociatedContactsToCompany621Af2E3(
        new ContactsPutAssociatedContactsToCompany621Af2E3Request
        {
            CompanyId = "some example string",
            ContactId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsPutAssociatedContactsToCompany621Af2E3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutAssociatedContactsToCompany621Af2E3Request](src/Act/Requests/Contacts/ContactsPutAssociatedContactsToCompany621Af2E3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutAssociatedContactsToCompany621Af2E3Error](src/Act/Errors/ContactsPutAssociatedContactsToCompany621Af2E3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsPutAssociatedContactsToCompanyAff2F533(ContactsPutAssociatedContactsToCompanyAff2F533Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutAssociatedContactsToCompanyAff2F533(
        new ContactsPutAssociatedContactsToCompanyAff2F533Request { CompanyId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsPutAssociatedContactsToCompanyAff2F533Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutAssociatedContactsToCompanyAff2F533Request](src/Act/Requests/Contacts/ContactsPutAssociatedContactsToCompanyAff2F533Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutAssociatedContactsToCompanyAff2F533Error](src/Act/Errors/ContactsPutAssociatedContactsToCompanyAff2F533Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsPutAssociatedContactsToGroup4264268C(ContactsPutAssociatedContactsToGroup4264268CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutAssociatedContactsToGroup4264268C(
        new ContactsPutAssociatedContactsToGroup4264268CRequest { GroupId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsPutAssociatedContactsToGroup4264268CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutAssociatedContactsToGroup4264268CRequest](src/Act/Requests/Contacts/ContactsPutAssociatedContactsToGroup4264268CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutAssociatedContactsToGroup4264268CError](src/Act/Errors/ContactsPutAssociatedContactsToGroup4264268CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsPutAssociatedContactsToGroupF1Ca97F7(ContactsPutAssociatedContactsToGroupF1Ca97F7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutAssociatedContactsToGroupF1Ca97F7(
        new ContactsPutAssociatedContactsToGroupF1Ca97F7Request
        {
            GroupId = "some example string",
            ContactId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsPutAssociatedContactsToGroupF1Ca97F7Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutAssociatedContactsToGroupF1Ca97F7Request](src/Act/Requests/Contacts/ContactsPutAssociatedContactsToGroupF1Ca97F7Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutAssociatedContactsToGroupF1Ca97F7Error](src/Act/Errors/ContactsPutAssociatedContactsToGroupF1Ca97F7Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsPutAssociatedContactsToOpportunity098F6405(ContactsPutAssociatedContactsToOpportunity098F6405Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutAssociatedContactsToOpportunity098F6405(
        new ContactsPutAssociatedContactsToOpportunity098F6405Request
        {
            OpportunityId = "some example string",
            ContactId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsPutAssociatedContactsToOpportunity098F6405Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutAssociatedContactsToOpportunity098F6405Request](src/Act/Requests/Contacts/ContactsPutAssociatedContactsToOpportunity098F6405Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutAssociatedContactsToOpportunity098F6405Error](src/Act/Errors/ContactsPutAssociatedContactsToOpportunity098F6405Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsPutAssociatedContactsToOpportunityC1B26508(ContactsPutAssociatedContactsToOpportunityC1B26508Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutAssociatedContactsToOpportunityC1B26508(
        new ContactsPutAssociatedContactsToOpportunityC1B26508Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsPutAssociatedContactsToOpportunityC1B26508Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutAssociatedContactsToOpportunityC1B26508Request](src/Act/Requests/Contacts/ContactsPutAssociatedContactsToOpportunityC1B26508Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutAssociatedContactsToOpportunityC1B26508Error](src/Act/Errors/ContactsPutAssociatedContactsToOpportunityC1B26508Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsAccessLevel&gt; ContactsPutContactAccessors626023E8(ContactsPutContactAccessors626023E8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutContactAccessors626023E8(
        new ContactsPutContactAccessors626023E8Request { ContactId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsContactsAccessLevel
}
catch (ApiException<ContactsPutContactAccessors626023E8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutContactAccessors626023E8Request](src/Act/Requests/Contacts/ContactsPutContactAccessors626023E8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsAccessLevel](src/Act/Models/ActWebApiModelsContactsAccessLevel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutContactAccessors626023E8Error](src/Act/Errors/ContactsPutContactAccessors626023E8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt; ContactsPutContact9B5285C5(ContactsPutContact9B5285C5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutContact9B5285C5(new ContactsPutContact9B5285C5Request
    {
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsContactsContactActWebApiContactsApi
}
catch (ApiException<ContactsPutContact9B5285C5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutContact9B5285C5Request](src/Act/Requests/Contacts/ContactsPutContact9B5285C5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutContact9B5285C5Error](src/Act/Errors/ContactsPutContact9B5285C5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsPutDuplicateContacts5Bfa5E9A(ContactsPutDuplicateContacts5Bfa5E9ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutDuplicateContacts5Bfa5E9A(
        new ContactsPutDuplicateContacts5Bfa5E9ARequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsPutDuplicateContacts5Bfa5E9AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutDuplicateContacts5Bfa5E9ARequest](src/Act/Requests/Contacts/ContactsPutDuplicateContacts5Bfa5E9ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutDuplicateContacts5Bfa5E9AError](src/Act/Errors/ContactsPutDuplicateContacts5Bfa5E9AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; ContactsPutDuplicateContactsA9B3D92A(ContactsPutDuplicateContactsA9B3D92ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutDuplicateContactsA9B3D92A(
        new ContactsPutDuplicateContactsA9B3D92ARequest { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<ContactsPutDuplicateContactsA9B3D92AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutDuplicateContactsA9B3D92ARequest](src/Act/Requests/Contacts/ContactsPutDuplicateContactsA9B3D92ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutDuplicateContactsA9B3D92AError](src/Act/Errors/ContactsPutDuplicateContactsA9B3D92AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt; ContactsPutHotLeadSubscription2249F5F4(ContactsPutHotLeadSubscription2249F5F4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutHotLeadSubscription2249F5F4(
        new ContactsPutHotLeadSubscription2249F5F4Request { ContactId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsContactsContactActWebApiContactsApi
}
catch (ApiException<ContactsPutHotLeadSubscription2249F5F4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutHotLeadSubscription2249F5F4Request](src/Act/Requests/Contacts/ContactsPutHotLeadSubscription2249F5F4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutHotLeadSubscription2249F5F4Error](src/Act/Errors/ContactsPutHotLeadSubscription2249F5F4Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsAccessLevel&gt; ContactsPutWebInfo802Ba403(ContactsPutWebInfo802Ba403Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Contacts.ContactsPutWebInfo802Ba403(new ContactsPutWebInfo802Ba403Request
    {
        IdTemplate = "some example string",
        LinkId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsContactsAccessLevel
}
catch (ApiException<ContactsPutWebInfo802Ba403Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ContactsPutWebInfo802Ba403Request](src/Act/Requests/Contacts/ContactsPutWebInfo802Ba403Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsAccessLevel](src/Act/Models/ActWebApiModelsContactsAccessLevel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ContactsPutWebInfo802Ba403Error](src/Act/Errors/ContactsPutWebInfo802Ba403Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CustomEntities

> Source: [CustomEntities](src/Act/Api/CustomEntities.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; CustomEntitiesDeleteB426Ab4B(CustomEntitiesDeleteB426Ab4BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomEntities.CustomEntitiesDeleteB426Ab4B(new CustomEntitiesDeleteB426Ab4BRequest
    {
        EntityName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<CustomEntitiesDeleteB426Ab4BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CustomEntitiesDeleteB426Ab4BRequest](src/Act/Requests/CustomEntities/CustomEntitiesDeleteB426Ab4BRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CustomEntitiesDeleteB426Ab4BError](src/Act/Errors/CustomEntitiesDeleteB426Ab4BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsCustomEntity&gt;&gt; CustomEntitiesGet534E3316(CustomEntitiesGet534E3316Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomEntities.CustomEntitiesGet534E3316(new CustomEntitiesGet534E3316Request
    {
        EntityName = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsCustomEntity>
}
catch (ApiException<CustomEntitiesGet534E3316Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CustomEntitiesGet534E3316Request](src/Act/Requests/CustomEntities/CustomEntitiesGet534E3316Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsCustomEntity](src/Act/Models/ActWebApiModelsCustomEntity.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CustomEntitiesGet534E3316Error](src/Act/Errors/CustomEntitiesGet534E3316Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsCustomEntity&gt; CustomEntitiesGetE50407Cc(CustomEntitiesGetE50407CcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomEntities.CustomEntitiesGetE50407Cc(new CustomEntitiesGetE50407CcRequest
    {
        EntityName = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsCustomEntity
}
catch (ApiException<CustomEntitiesGetE50407CcError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CustomEntitiesGetE50407CcRequest](src/Act/Requests/CustomEntities/CustomEntitiesGetE50407CcRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCustomEntity](src/Act/Models/ActWebApiModelsCustomEntity.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CustomEntitiesGetE50407CcError](src/Act/Errors/CustomEntitiesGetE50407CcError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsCustomEntity&gt; CustomEntitiesPost4Be499F1(CustomEntitiesPost4Be499F1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomEntities.CustomEntitiesPost4Be499F1(new CustomEntitiesPost4Be499F1Request
    {
        EntityName = "some example string",
        Body = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>
        {
            ["key"] = new Dictionary<string, JsonElement>(),
        },
    });
    // TODO: Handle 'response' of type ActWebApiModelsCustomEntity
}
catch (ApiException<CustomEntitiesPost4Be499F1Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CustomEntitiesPost4Be499F1Request](src/Act/Requests/CustomEntities/CustomEntitiesPost4Be499F1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCustomEntity](src/Act/Models/ActWebApiModelsCustomEntity.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CustomEntitiesPost4Be499F1Error](src/Act/Errors/CustomEntitiesPost4Be499F1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsCustomEntity&gt; CustomEntitiesPutE2Ee1D22(CustomEntitiesPutE2Ee1D22Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CustomEntities.CustomEntitiesPutE2Ee1D22(new CustomEntitiesPutE2Ee1D22Request
    {
        EntityName = "some example string",
        Id = "some example string",
        Body = new Dictionary<string, IReadOnlyDictionary<string, JsonElement>>
        {
            ["key"] = new Dictionary<string, JsonElement>(),
        },
    });
    // TODO: Handle 'response' of type ActWebApiModelsCustomEntity
}
catch (ApiException<CustomEntitiesPutE2Ee1D22Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CustomEntitiesPutE2Ee1D22Request](src/Act/Requests/CustomEntities/CustomEntitiesPutE2Ee1D22Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsCustomEntity](src/Act/Models/ActWebApiModelsCustomEntity.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[CustomEntitiesPutE2Ee1D22Error](src/Act/Errors/CustomEntitiesPutE2Ee1D22Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Database

> Source: [Database](src/Act/Api/Database.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DatabaseDeleteDatabaseBackup13928Ffb(DatabaseDeleteDatabaseBackup13928FfbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabaseDeleteDatabaseBackup13928Ffb(
        new DatabaseDeleteDatabaseBackup13928FfbRequest { Filename = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DatabaseDeleteDatabaseBackup13928FfbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DatabaseDeleteDatabaseBackup13928FfbRequest](src/Act/Requests/Database/DatabaseDeleteDatabaseBackup13928FfbRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabaseDeleteDatabaseBackup13928FfbError](src/Act/Errors/DatabaseDeleteDatabaseBackup13928FfbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DatabaseDeleteDemoDataE0546Cc6(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabaseDeleteDemoDataE0546Cc6();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DatabaseDeleteDemoDataE0546Cc6Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabaseDeleteDemoDataE0546Cc6Error](src/Act/Errors/DatabaseDeleteDemoDataE0546Cc6Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsDatabaseDatabaseBackupInfo&gt; DatabaseGetDatabaseBackupA1F60887(DatabaseGetDatabaseBackupA1F60887Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabaseGetDatabaseBackupA1F60887(new DatabaseGetDatabaseBackupA1F60887Request
    {
        Filename = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsDatabaseDatabaseBackupInfo
}
catch (ApiException<DatabaseGetDatabaseBackupA1F60887Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DatabaseGetDatabaseBackupA1F60887Request](src/Act/Requests/Database/DatabaseGetDatabaseBackupA1F60887Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsDatabaseDatabaseBackupInfo](src/Act/Models/ActWebApiModelsDatabaseDatabaseBackupInfo.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabaseGetDatabaseBackupA1F60887Error](src/Act/Errors/DatabaseGetDatabaseBackupA1F60887Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsDatabaseDatabaseBackupInfo&gt; DatabaseGetDatabaseBackups202Fe0Bb(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabaseGetDatabaseBackups202Fe0Bb();
    // TODO: Handle 'response' of type ActWebApiModelsDatabaseDatabaseBackupInfo
}
catch (ApiException<DatabaseGetDatabaseBackups202Fe0BbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsDatabaseDatabaseBackupInfo](src/Act/Models/ActWebApiModelsDatabaseDatabaseBackupInfo.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabaseGetDatabaseBackups202Fe0BbError](src/Act/Errors/DatabaseGetDatabaseBackups202Fe0BbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DatabaseGetDemoDataStatusD1Cd9D1F(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabaseGetDemoDataStatusD1Cd9D1F();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DatabaseGetDemoDataStatusD1Cd9D1FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabaseGetDemoDataStatusD1Cd9D1FError](src/Act/Errors/DatabaseGetDemoDataStatusD1Cd9D1FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DatabaseGetLock1B68F9F3(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabaseGetLock1B68F9F3();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DatabaseGetLock1B68F9F3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabaseGetLock1B68F9F3Error](src/Act/Errors/DatabaseGetLock1B68F9F3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DatabaseGetOpenSessionsE10D6976(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabaseGetOpenSessionsE10D6976();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DatabaseGetOpenSessionsE10D6976Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabaseGetOpenSessionsE10D6976Error](src/Act/Errors/DatabaseGetOpenSessionsE10D6976Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsDatabaseDatabaseBackupUser&gt; DatabasePostDatabaseBackupC5Ec02Be(DatabasePostDatabaseBackupC5Ec02BeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabasePostDatabaseBackupC5Ec02Be(
        new DatabasePostDatabaseBackupC5Ec02BeRequest());
    // TODO: Handle 'response' of type ActWebApiModelsDatabaseDatabaseBackupUser
}
catch (ApiException<DatabasePostDatabaseBackupC5Ec02BeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DatabasePostDatabaseBackupC5Ec02BeRequest](src/Act/Requests/Database/DatabasePostDatabaseBackupC5Ec02BeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsDatabaseDatabaseBackupUser](src/Act/Models/ActWebApiModelsDatabaseDatabaseBackupUser.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabasePostDatabaseBackupC5Ec02BeError](src/Act/Errors/DatabasePostDatabaseBackupC5Ec02BeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DatabasePostDatabase2Ebcd826(DatabasePostDatabase2Ebcd826Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Database.DatabasePostDatabase2Ebcd826(new DatabasePostDatabase2Ebcd826Request
    {
        DatabaseName = "some example string",
        Username = "some example string",
        Password = "some example string",
    });
}
catch (ApiException<DatabasePostDatabase2Ebcd826Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DatabasePostDatabase2Ebcd826Request](src/Act/Requests/Database/DatabasePostDatabase2Ebcd826Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabasePostDatabase2Ebcd826Error](src/Act/Errors/DatabasePostDatabase2Ebcd826Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DatabasePostDemoData8Bc3A811(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabasePostDemoData8Bc3A811();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DatabasePostDemoData8Bc3A811Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabasePostDemoData8Bc3A811Error](src/Act/Errors/DatabasePostDemoData8Bc3A811Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsDatabaseLockResult&gt; DatabasePostLock59B1C239(DatabasePostLock59B1C239Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabasePostLock59B1C239(new DatabasePostLock59B1C239Request());
    // TODO: Handle 'response' of type ActWebApiModelsDatabaseLockResult
}
catch (ApiException<DatabasePostLock59B1C239Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DatabasePostLock59B1C239Request](src/Act/Requests/Database/DatabasePostLock59B1C239Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsDatabaseLockResult](src/Act/Models/ActWebApiModelsDatabaseLockResult.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabasePostLock59B1C239Error](src/Act/Errors/DatabasePostLock59B1C239Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DatabasePostUnlock2Cd3Dc88(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabasePostUnlock2Cd3Dc88();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DatabasePostUnlock2Cd3Dc88Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabasePostUnlock2Cd3Dc88Error](src/Act/Errors/DatabasePostUnlock2Cd3Dc88Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsDatabaseDatabaseBackupUser&gt; DatabasePutDatabaseBackup7E76A423(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Database.DatabasePutDatabaseBackup7E76A423();
    // TODO: Handle 'response' of type ActWebApiModelsDatabaseDatabaseBackupUser
}
catch (ApiException<DatabasePutDatabaseBackup7E76A423Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsDatabaseDatabaseBackupUser](src/Act/Models/ActWebApiModelsDatabaseDatabaseBackupUser.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DatabasePutDatabaseBackup7E76A423Error](src/Act/Errors/DatabasePutDatabaseBackup7E76A423Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## DocumentTypes

> Source: [DocumentTypes](src/Act/Api/DocumentTypes.cs)

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataTypeCodesHistoryType&gt; DocumentTypesGetHistoryTypesByDocumentType82E4F41A(DocumentTypesGetHistoryTypesByDocumentType82E4F41ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DocumentTypes.DocumentTypesGetHistoryTypesByDocumentType82E4F41A(
        new DocumentTypesGetHistoryTypesByDocumentType82E4F41ARequest { Name = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataTypeCodesHistoryType
}
catch (ApiException<DocumentTypesGetHistoryTypesByDocumentType82E4F41AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentTypesGetHistoryTypesByDocumentType82E4F41ARequest](src/Act/Requests/DocumentTypes/DocumentTypesGetHistoryTypesByDocumentType82E4F41ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataTypeCodesHistoryType](src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentTypesGetHistoryTypesByDocumentType82E4F41AError](src/Act/Errors/DocumentTypesGetHistoryTypesByDocumentType82E4F41AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataTypeCodesHistoryType&gt;&gt; DocumentTypesGetHistoryTypesByDocumentTypes9824C3Ca(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DocumentTypes.DocumentTypesGetHistoryTypesByDocumentTypes9824C3Ca();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>
}
catch (ApiException<DocumentTypesGetHistoryTypesByDocumentTypes9824C3CaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataTypeCodesHistoryType](src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentTypesGetHistoryTypesByDocumentTypes9824C3CaError](src/Act/Errors/DocumentTypesGetHistoryTypesByDocumentTypes9824C3CaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataTypeCodesActivityType&gt;&gt; DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724(DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DocumentTypes.DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724(
        new DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Request { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataTypeCodesActivityType>
}
catch (ApiException<DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Request](src/Act/Requests/DocumentTypes/DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataTypeCodesActivityType](src/Act/Models/ActWebApiModelsMetaDataTypeCodesActivityType.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Error](src/Act/Errors/DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataTypeCodesHistoryType&gt;&gt; DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.DocumentTypes.DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>
}
catch (ApiException<DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataTypeCodesHistoryType](src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4Error](src/Act/Errors/DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Documents

> Source: [Documents](src/Act/Api/Documents.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DocumentsDelete279427F5(DocumentsDelete279427F5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.DocumentsDelete279427F5(new DocumentsDelete279427F5Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DocumentsDelete279427F5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentsDelete279427F5Request](src/Act/Requests/Documents/DocumentsDelete279427F5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentsDelete279427F5Error](src/Act/Errors/DocumentsDelete279427F5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; DocumentsGetByCompanyC720909D(DocumentsGetByCompanyC720909DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.DocumentsGetByCompanyC720909D(new DocumentsGetByCompanyC720909DRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<DocumentsGetByCompanyC720909DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentsGetByCompanyC720909DRequest](src/Act/Requests/Documents/DocumentsGetByCompanyC720909DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentsGetByCompanyC720909DError](src/Act/Errors/DocumentsGetByCompanyC720909DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; DocumentsGetByContact82B4A666(DocumentsGetByContact82B4A666Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.DocumentsGetByContact82B4A666(new DocumentsGetByContact82B4A666Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<DocumentsGetByContact82B4A666Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentsGetByContact82B4A666Request](src/Act/Requests/Documents/DocumentsGetByContact82B4A666Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentsGetByContact82B4A666Error](src/Act/Errors/DocumentsGetByContact82B4A666Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; DocumentsGetByGroupEe07Fd6E(DocumentsGetByGroupEe07Fd6ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.DocumentsGetByGroupEe07Fd6E(new DocumentsGetByGroupEe07Fd6ERequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<DocumentsGetByGroupEe07Fd6EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentsGetByGroupEe07Fd6ERequest](src/Act/Requests/Documents/DocumentsGetByGroupEe07Fd6ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentsGetByGroupEe07Fd6EError](src/Act/Errors/DocumentsGetByGroupEe07Fd6EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; DocumentsGetByOpportunityFcf404D8(DocumentsGetByOpportunityFcf404D8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.DocumentsGetByOpportunityFcf404D8(new DocumentsGetByOpportunityFcf404D8Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<DocumentsGetByOpportunityFcf404D8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentsGetByOpportunityFcf404D8Request](src/Act/Requests/Documents/DocumentsGetByOpportunityFcf404D8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentsGetByOpportunityFcf404D8Error](src/Act/Errors/DocumentsGetByOpportunityFcf404D8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsHistoriesHistory&gt; DocumentsGet7Bf30D0C(DocumentsGet7Bf30D0CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.DocumentsGet7Bf30D0C(new DocumentsGet7Bf30D0CRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsHistoriesHistory
}
catch (ApiException<DocumentsGet7Bf30D0CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentsGet7Bf30D0CRequest](src/Act/Requests/Documents/DocumentsGet7Bf30D0CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentsGet7Bf30D0CError](src/Act/Errors/DocumentsGet7Bf30D0CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; DocumentsGetB0F423Df(DocumentsGetB0F423DfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.DocumentsGetB0F423Df(new DocumentsGetB0F423DfRequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<DocumentsGetB0F423DfError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentsGetB0F423DfRequest](src/Act/Requests/Documents/DocumentsGetB0F423DfRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentsGetB0F423DfError](src/Act/Errors/DocumentsGetB0F423DfError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsHistoriesHistory&gt; DocumentsPostEff22Da1(DocumentsPostEff22Da1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.DocumentsPostEff22Da1(new DocumentsPostEff22Da1Request());
    // TODO: Handle 'response' of type ActWebApiModelsHistoriesHistory
}
catch (ApiException<DocumentsPostEff22Da1Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentsPostEff22Da1Request](src/Act/Requests/Documents/DocumentsPostEff22Da1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentsPostEff22Da1Error](src/Act/Errors/DocumentsPostEff22Da1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsHistoriesHistory&gt; DocumentsPut33A1Cd5B(DocumentsPut33A1Cd5BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Documents.DocumentsPut33A1Cd5B(new DocumentsPut33A1Cd5BRequest
    {
        IdTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsHistoriesHistory
}
catch (ApiException<DocumentsPut33A1Cd5BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DocumentsPut33A1Cd5BRequest](src/Act/Requests/Documents/DocumentsPut33A1Cd5BRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[DocumentsPut33A1Cd5BError](src/Act/Errors/DocumentsPut33A1Cd5BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Geographics

> Source: [Geographics](src/Act/Api/Geographics.cs)

<details>
<summary><code>Task GeographicsDeletePhoneMask6E1968Fc(GeographicsDeletePhoneMask6E1968FcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Geographics.GeographicsDeletePhoneMask6E1968Fc(new GeographicsDeletePhoneMask6E1968FcRequest
    {
        Id = "some example string",
    });
}
catch (ApiException<GeographicsDeletePhoneMask6E1968FcError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GeographicsDeletePhoneMask6E1968FcRequest](src/Act/Requests/Geographics/GeographicsDeletePhoneMask6E1968FcRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GeographicsDeletePhoneMask6E1968FcError](src/Act/Errors/GeographicsDeletePhoneMask6E1968FcError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsGeographicsContactCountByLocation&gt;&gt; GeographicsGetContactGeolocations88Fa78Ba(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Geographics.GeographicsGetContactGeolocations88Fa78Ba();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsGeographicsContactCountByLocation>
}
catch (ApiException<GeographicsGetContactGeolocations88Fa78BaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsGeographicsContactCountByLocation](src/Act/Models/ActWebApiModelsGeographicsContactCountByLocation.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GeographicsGetContactGeolocations88Fa78BaError](src/Act/Errors/GeographicsGetContactGeolocations88Fa78BaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsGeographicsCountry&gt;&gt; GeographicsGetCountries36346831(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Geographics.GeographicsGetCountries36346831();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsGeographicsCountry>
}
catch (ApiException<GeographicsGetCountries36346831Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsGeographicsCountry](src/Act/Models/ActWebApiModelsGeographicsCountry.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GeographicsGetCountries36346831Error](src/Act/Errors/GeographicsGetCountries36346831Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsGeographicsMask&gt;&gt; GeographicsGetPhoneFormatsDf3Dde31(GeographicsGetPhoneFormatsDf3Dde31Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Geographics.GeographicsGetPhoneFormatsDf3Dde31(
        new GeographicsGetPhoneFormatsDf3Dde31Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsGeographicsMask>
}
catch (ApiException<GeographicsGetPhoneFormatsDf3Dde31Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GeographicsGetPhoneFormatsDf3Dde31Request](src/Act/Requests/Geographics/GeographicsGetPhoneFormatsDf3Dde31Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsGeographicsMask](src/Act/Models/ActWebApiModelsGeographicsMask.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GeographicsGetPhoneFormatsDf3Dde31Error](src/Act/Errors/GeographicsGetPhoneFormatsDf3Dde31Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsGeographicsMask&gt; GeographicsPutDefaultPhoneMaskB645F864(GeographicsPutDefaultPhoneMaskB645F864Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Geographics.GeographicsPutDefaultPhoneMaskB645F864(
        new GeographicsPutDefaultPhoneMaskB645F864Request { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsGeographicsMask
}
catch (ApiException<GeographicsPutDefaultPhoneMaskB645F864Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GeographicsPutDefaultPhoneMaskB645F864Request](src/Act/Requests/Geographics/GeographicsPutDefaultPhoneMaskB645F864Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsGeographicsMask](src/Act/Models/ActWebApiModelsGeographicsMask.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GeographicsPutDefaultPhoneMaskB645F864Error](src/Act/Errors/GeographicsPutDefaultPhoneMaskB645F864Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Groups

> Source: [Groups](src/Act/Api/Groups.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GroupsDeleteAssociatedGroupsFromContactCfef8Edf(GroupsDeleteAssociatedGroupsFromContactCfef8EdfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsDeleteAssociatedGroupsFromContactCfef8Edf(
        new GroupsDeleteAssociatedGroupsFromContactCfef8EdfRequest { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GroupsDeleteAssociatedGroupsFromContactCfef8EdfError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsDeleteAssociatedGroupsFromContactCfef8EdfRequest](src/Act/Requests/Groups/GroupsDeleteAssociatedGroupsFromContactCfef8EdfRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsDeleteAssociatedGroupsFromContactCfef8EdfError](src/Act/Errors/GroupsDeleteAssociatedGroupsFromContactCfef8EdfError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GroupsDeleteAssociatedGroupsFromContactD64A54E1(GroupsDeleteAssociatedGroupsFromContactD64A54E1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsDeleteAssociatedGroupsFromContactD64A54E1(
        new GroupsDeleteAssociatedGroupsFromContactD64A54E1Request
        {
            ContactId = "some example string",
            GroupId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GroupsDeleteAssociatedGroupsFromContactD64A54E1Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsDeleteAssociatedGroupsFromContactD64A54E1Request](src/Act/Requests/Groups/GroupsDeleteAssociatedGroupsFromContactD64A54E1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsDeleteAssociatedGroupsFromContactD64A54E1Error](src/Act/Errors/GroupsDeleteAssociatedGroupsFromContactD64A54E1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GroupsDeleteAssociatedGroupsFromOpportunity4A000B6E(GroupsDeleteAssociatedGroupsFromOpportunity4A000B6ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsDeleteAssociatedGroupsFromOpportunity4A000B6E(
        new GroupsDeleteAssociatedGroupsFromOpportunity4A000B6ERequest { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GroupsDeleteAssociatedGroupsFromOpportunity4A000B6EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsDeleteAssociatedGroupsFromOpportunity4A000B6ERequest](src/Act/Requests/Groups/GroupsDeleteAssociatedGroupsFromOpportunity4A000B6ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsDeleteAssociatedGroupsFromOpportunity4A000B6EError](src/Act/Errors/GroupsDeleteAssociatedGroupsFromOpportunity4A000B6EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GroupsDeleteAssociatedGroupsFromOpportunity678469A3(GroupsDeleteAssociatedGroupsFromOpportunity678469A3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsDeleteAssociatedGroupsFromOpportunity678469A3(
        new GroupsDeleteAssociatedGroupsFromOpportunity678469A3Request
        {
            OpportunityId = "some example string",
            GroupId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GroupsDeleteAssociatedGroupsFromOpportunity678469A3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsDeleteAssociatedGroupsFromOpportunity678469A3Request](src/Act/Requests/Groups/GroupsDeleteAssociatedGroupsFromOpportunity678469A3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsDeleteAssociatedGroupsFromOpportunity678469A3Error](src/Act/Errors/GroupsDeleteAssociatedGroupsFromOpportunity678469A3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GroupsDeleteGroup26D17601(GroupsDeleteGroup26D17601Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsDeleteGroup26D17601(new GroupsDeleteGroup26D17601Request
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<GroupsDeleteGroup26D17601Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsDeleteGroup26D17601Request](src/Act/Requests/Groups/GroupsDeleteGroup26D17601Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsDeleteGroup26D17601Error](src/Act/Errors/GroupsDeleteGroup26D17601Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsGroupsGroup&gt;&gt; GroupsGetAssociatedGroupsFromContact584D5498(GroupsGetAssociatedGroupsFromContact584D5498Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsGetAssociatedGroupsFromContact584D5498(
        new GroupsGetAssociatedGroupsFromContact584D5498Request { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsGroupsGroup>
}
catch (ApiException<GroupsGetAssociatedGroupsFromContact584D5498Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsGetAssociatedGroupsFromContact584D5498Request](src/Act/Requests/Groups/GroupsGetAssociatedGroupsFromContact584D5498Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsGroupsGroup](src/Act/Models/ActWebApiModelsGroupsGroup.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsGetAssociatedGroupsFromContact584D5498Error](src/Act/Errors/GroupsGetAssociatedGroupsFromContact584D5498Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsGroupsGroup&gt;&gt; GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3(GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3(
        new GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Request
        {
            EntityName = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsGroupsGroup>
}
catch (ApiException<GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Request](src/Act/Requests/Groups/GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsGroupsGroup](src/Act/Models/ActWebApiModelsGroupsGroup.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Error](src/Act/Errors/GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsGroupsGroup&gt;&gt; GroupsGetAssociatedGroupsFromGroup163D567E(GroupsGetAssociatedGroupsFromGroup163D567ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsGetAssociatedGroupsFromGroup163D567E(
        new GroupsGetAssociatedGroupsFromGroup163D567ERequest { GroupId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsGroupsGroup>
}
catch (ApiException<GroupsGetAssociatedGroupsFromGroup163D567EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsGetAssociatedGroupsFromGroup163D567ERequest](src/Act/Requests/Groups/GroupsGetAssociatedGroupsFromGroup163D567ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsGroupsGroup](src/Act/Models/ActWebApiModelsGroupsGroup.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsGetAssociatedGroupsFromGroup163D567EError](src/Act/Errors/GroupsGetAssociatedGroupsFromGroup163D567EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsGroupsGroup&gt;&gt; GroupsGetAssociatedGroupsFromOpportunityB7851Ae9(GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsGetAssociatedGroupsFromOpportunityB7851Ae9(
        new GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsGroupsGroup>
}
catch (ApiException<GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Request](src/Act/Requests/Groups/GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsGroupsGroup](src/Act/Models/ActWebApiModelsGroupsGroup.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Error](src/Act/Errors/GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsListsDynamicListMetadata&gt;&gt; GroupsGetDynamicListCriteriaMetadata5F31C879(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsGetDynamicListCriteriaMetadata5F31C879();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsListsDynamicListMetadata>
}
catch (ApiException<GroupsGetDynamicListCriteriaMetadata5F31C879Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsListsDynamicListMetadata](src/Act/Models/ActWebApiModelsListsDynamicListMetadata.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsGetDynamicListCriteriaMetadata5F31C879Error](src/Act/Errors/GroupsGetDynamicListCriteriaMetadata5F31C879Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt;&gt; GroupsGetDynamicListCriteriaOperators199Db107(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsGetDynamicListCriteriaOperators199Db107();
    // TODO: Handle 'response' of type IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>
}
catch (ApiException<GroupsGetDynamicListCriteriaOperators199Db107Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsGetDynamicListCriteriaOperators199Db107Error](src/Act/Errors/GroupsGetDynamicListCriteriaOperators199Db107Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsListsCriteria&gt;&gt; GroupsGetDynamicListCriteria02B7B98D(GroupsGetDynamicListCriteria02B7B98DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsGetDynamicListCriteria02B7B98D(
        new GroupsGetDynamicListCriteria02B7B98DRequest { ListId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsListsCriteria>
}
catch (ApiException<GroupsGetDynamicListCriteria02B7B98DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsGetDynamicListCriteria02B7B98DRequest](src/Act/Requests/Groups/GroupsGetDynamicListCriteria02B7B98DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsListsCriteria](src/Act/Models/ActWebApiModelsListsCriteria.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsGetDynamicListCriteria02B7B98DError](src/Act/Errors/GroupsGetDynamicListCriteria02B7B98DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsAccessLevel&gt; GroupsGetGroupAccessLevel907B2362(GroupsGetGroupAccessLevel907B2362Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsGetGroupAccessLevel907B2362(new GroupsGetGroupAccessLevel907B2362Request
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsContactsAccessLevel
}
catch (ApiException<GroupsGetGroupAccessLevel907B2362Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsGetGroupAccessLevel907B2362Request](src/Act/Requests/Groups/GroupsGetGroupAccessLevel907B2362Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsAccessLevel](src/Act/Models/ActWebApiModelsContactsAccessLevel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsGetGroupAccessLevel907B2362Error](src/Act/Errors/GroupsGetGroupAccessLevel907B2362Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsGroupsGroup&gt; GroupsGetGroups99Bf0A48(GroupsGetGroups99Bf0A48Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsGetGroups99Bf0A48(new GroupsGetGroups99Bf0A48Request
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsGroupsGroup
}
catch (ApiException<GroupsGetGroups99Bf0A48Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsGetGroups99Bf0A48Request](src/Act/Requests/Groups/GroupsGetGroups99Bf0A48Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsGroupsGroup](src/Act/Models/ActWebApiModelsGroupsGroup.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsGetGroups99Bf0A48Error](src/Act/Errors/GroupsGetGroups99Bf0A48Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsGroupsGroup&gt;&gt; GroupsGetGroupsDd9B20F4(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsGetGroupsDd9B20F4();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsGroupsGroup>
}
catch (ApiException<GroupsGetGroupsDd9B20F4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsGroupsGroup](src/Act/Models/ActWebApiModelsGroupsGroup.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsGetGroupsDd9B20F4Error](src/Act/Errors/GroupsGetGroupsDd9B20F4Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsGroupsGroup&gt; GroupsPatchGroupF19E7730(GroupsPatchGroupF19E7730Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPatchGroupF19E7730(new GroupsPatchGroupF19E7730Request
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsGroupsGroup
}
catch (ApiException<GroupsPatchGroupF19E7730Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPatchGroupF19E7730Request](src/Act/Requests/Groups/GroupsPatchGroupF19E7730Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsGroupsGroup](src/Act/Models/ActWebApiModelsGroupsGroup.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPatchGroupF19E7730Error](src/Act/Errors/GroupsPatchGroupF19E7730Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsCompaniesCompanyActWebApiGroupsApi&gt;&gt; GroupsPostDynamicListCriteriaCompanyPreview192Bfb76(GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPostDynamicListCriteriaCompanyPreview192Bfb76(
        new GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsCompaniesCompanyActWebApiGroupsApi>
}
catch (ApiException<GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Request](src/Act/Requests/Groups/GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsCompaniesCompanyActWebApiGroupsApi](src/Act/Models/ActWebApiModelsCompaniesCompanyActWebApiGroupsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Error](src/Act/Errors/GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiGroupsApi&gt;&gt; GroupsPostDynamicListCriteriaContactPreview04388Db5(GroupsPostDynamicListCriteriaContactPreview04388Db5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPostDynamicListCriteriaContactPreview04388Db5(
        new GroupsPostDynamicListCriteriaContactPreview04388Db5Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>
}
catch (ApiException<GroupsPostDynamicListCriteriaContactPreview04388Db5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPostDynamicListCriteriaContactPreview04388Db5Request](src/Act/Requests/Groups/GroupsPostDynamicListCriteriaContactPreview04388Db5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiGroupsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPostDynamicListCriteriaContactPreview04388Db5Error](src/Act/Errors/GroupsPostDynamicListCriteriaContactPreview04388Db5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsGroupsGroup&gt;&gt; GroupsPostDynamicListCriteriaGroupPreviewC2843Be4(GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPostDynamicListCriteriaGroupPreviewC2843Be4(
        new GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsGroupsGroup>
}
catch (ApiException<GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Request](src/Act/Requests/Groups/GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsGroupsGroup](src/Act/Models/ActWebApiModelsGroupsGroup.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Error](src/Act/Errors/GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunity&gt;&gt; GroupsPostDynamicListCriteriaOpportunityPreview29303F6D(GroupsPostDynamicListCriteriaOpportunityPreview29303F6DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPostDynamicListCriteriaOpportunityPreview29303F6D(
        new GroupsPostDynamicListCriteriaOpportunityPreview29303F6DRequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunity>
}
catch (ApiException<GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPostDynamicListCriteriaOpportunityPreview29303F6DRequest](src/Act/Requests/Groups/GroupsPostDynamicListCriteriaOpportunityPreview29303F6DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunity](src/Act/Models/ActWebApiModelsOpportunitiesOpportunity.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError](src/Act/Errors/GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiGroupsApi&gt;&gt; GroupsPostDynamicListCriteriaPreviewC5992D65(GroupsPostDynamicListCriteriaPreviewC5992D65Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPostDynamicListCriteriaPreviewC5992D65(
        new GroupsPostDynamicListCriteriaPreviewC5992D65Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>
}
catch (ApiException<GroupsPostDynamicListCriteriaPreviewC5992D65Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPostDynamicListCriteriaPreviewC5992D65Request](src/Act/Requests/Groups/GroupsPostDynamicListCriteriaPreviewC5992D65Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiGroupsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPostDynamicListCriteriaPreviewC5992D65Error](src/Act/Errors/GroupsPostDynamicListCriteriaPreviewC5992D65Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsGroupsGroup&gt; GroupsPostGroup22C1Ba27(GroupsPostGroup22C1Ba27Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPostGroup22C1Ba27(new GroupsPostGroup22C1Ba27Request());
    // TODO: Handle 'response' of type ActWebApiModelsGroupsGroup
}
catch (ApiException<GroupsPostGroup22C1Ba27Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPostGroup22C1Ba27Request](src/Act/Requests/Groups/GroupsPostGroup22C1Ba27Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsGroupsGroup](src/Act/Models/ActWebApiModelsGroupsGroup.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPostGroup22C1Ba27Error](src/Act/Errors/GroupsPostGroup22C1Ba27Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiGroupsApi&gt;&gt; GroupsPutAssociatedGroupsToContactA219Addd(GroupsPutAssociatedGroupsToContactA219AdddRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPutAssociatedGroupsToContactA219Addd(
        new GroupsPutAssociatedGroupsToContactA219AdddRequest { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>
}
catch (ApiException<GroupsPutAssociatedGroupsToContactA219AdddError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPutAssociatedGroupsToContactA219AdddRequest](src/Act/Requests/Groups/GroupsPutAssociatedGroupsToContactA219AdddRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiGroupsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPutAssociatedGroupsToContactA219AdddError](src/Act/Errors/GroupsPutAssociatedGroupsToContactA219AdddError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiGroupsApi&gt;&gt; GroupsPutAssociatedGroupsToContactF74551Da(GroupsPutAssociatedGroupsToContactF74551DaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPutAssociatedGroupsToContactF74551Da(
        new GroupsPutAssociatedGroupsToContactF74551DaRequest
        {
            ContactId = "some example string",
            GroupId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>
}
catch (ApiException<GroupsPutAssociatedGroupsToContactF74551DaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPutAssociatedGroupsToContactF74551DaRequest](src/Act/Requests/Groups/GroupsPutAssociatedGroupsToContactF74551DaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiGroupsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPutAssociatedGroupsToContactF74551DaError](src/Act/Errors/GroupsPutAssociatedGroupsToContactF74551DaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiGroupsApi&gt;&gt; GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6A(GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6A(
        new GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6ARequest
        {
            OpportunityId = "some example string",
            GroupId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>
}
catch (ApiException<GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6ARequest](src/Act/Requests/Groups/GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiGroupsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6AError](src/Act/Errors/GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiGroupsApi&gt;&gt; GroupsPutAssociatedGroupsToOpportunity7Bca2Fde(GroupsPutAssociatedGroupsToOpportunity7Bca2FdeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPutAssociatedGroupsToOpportunity7Bca2Fde(
        new GroupsPutAssociatedGroupsToOpportunity7Bca2FdeRequest { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>
}
catch (ApiException<GroupsPutAssociatedGroupsToOpportunity7Bca2FdeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPutAssociatedGroupsToOpportunity7Bca2FdeRequest](src/Act/Requests/Groups/GroupsPutAssociatedGroupsToOpportunity7Bca2FdeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiGroupsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiGroupsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPutAssociatedGroupsToOpportunity7Bca2FdeError](src/Act/Errors/GroupsPutAssociatedGroupsToOpportunity7Bca2FdeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsListsCriteria&gt;&gt; GroupsPutDynamicListCriteria1D93Bfeb(GroupsPutDynamicListCriteria1D93BfebRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPutDynamicListCriteria1D93Bfeb(
        new GroupsPutDynamicListCriteria1D93BfebRequest
        {
            ListId = "some example string",
            Body = [new ActWebApiModelsListsCriteria()],
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsListsCriteria>
}
catch (ApiException<GroupsPutDynamicListCriteria1D93BfebError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPutDynamicListCriteria1D93BfebRequest](src/Act/Requests/Groups/GroupsPutDynamicListCriteria1D93BfebRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsListsCriteria](src/Act/Models/ActWebApiModelsListsCriteria.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPutDynamicListCriteria1D93BfebError](src/Act/Errors/GroupsPutDynamicListCriteria1D93BfebError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsAccessLevel&gt; GroupsPutGroupAccessors2D0Dd7Fe(GroupsPutGroupAccessors2D0Dd7FeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPutGroupAccessors2D0Dd7Fe(new GroupsPutGroupAccessors2D0Dd7FeRequest
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsContactsAccessLevel
}
catch (ApiException<GroupsPutGroupAccessors2D0Dd7FeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPutGroupAccessors2D0Dd7FeRequest](src/Act/Requests/Groups/GroupsPutGroupAccessors2D0Dd7FeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsAccessLevel](src/Act/Models/ActWebApiModelsContactsAccessLevel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPutGroupAccessors2D0Dd7FeError](src/Act/Errors/GroupsPutGroupAccessors2D0Dd7FeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsGroupsGroup&gt; GroupsPutGroupFeb23D37(GroupsPutGroupFeb23D37Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Groups.GroupsPutGroupFeb23D37(new GroupsPutGroupFeb23D37Request
    {
        GroupId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsGroupsGroup
}
catch (ApiException<GroupsPutGroupFeb23D37Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GroupsPutGroupFeb23D37Request](src/Act/Requests/Groups/GroupsPutGroupFeb23D37Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsGroupsGroup](src/Act/Models/ActWebApiModelsGroupsGroup.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[GroupsPutGroupFeb23D37Error](src/Act/Errors/GroupsPutGroupFeb23D37Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## History

> Source: [History](src/Act/Api/History.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; HistoryDeleteContact20F52D44(HistoryDeleteContact20F52D44Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryDeleteContact20F52D44(new HistoryDeleteContact20F52D44Request
    {
        Id = "some example string",
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<HistoryDeleteContact20F52D44Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryDeleteContact20F52D44Request](src/Act/Requests/History/HistoryDeleteContact20F52D44Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryDeleteContact20F52D44Error](src/Act/Errors/HistoryDeleteContact20F52D44Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; HistoryDeleteBd3B55A2(HistoryDeleteBd3B55A2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryDeleteBd3B55A2(new HistoryDeleteBd3B55A2Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<HistoryDeleteBd3B55A2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryDeleteBd3B55A2Request](src/Act/Requests/History/HistoryDeleteBd3B55A2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryDeleteBd3B55A2Error](src/Act/Errors/HistoryDeleteBd3B55A2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; HistoryGetByActivity18775420(HistoryGetByActivity18775420Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryGetByActivity18775420(new HistoryGetByActivity18775420Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<HistoryGetByActivity18775420Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryGetByActivity18775420Request](src/Act/Requests/History/HistoryGetByActivity18775420Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryGetByActivity18775420Error](src/Act/Errors/HistoryGetByActivity18775420Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; HistoryGetByCompanyD8603D38(HistoryGetByCompanyD8603D38Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryGetByCompanyD8603D38(new HistoryGetByCompanyD8603D38Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<HistoryGetByCompanyD8603D38Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryGetByCompanyD8603D38Request](src/Act/Requests/History/HistoryGetByCompanyD8603D38Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryGetByCompanyD8603D38Error](src/Act/Errors/HistoryGetByCompanyD8603D38Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; HistoryGetByContact6664D670(HistoryGetByContact6664D670Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryGetByContact6664D670(new HistoryGetByContact6664D670Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<HistoryGetByContact6664D670Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryGetByContact6664D670Request](src/Act/Requests/History/HistoryGetByContact6664D670Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryGetByContact6664D670Error](src/Act/Errors/HistoryGetByContact6664D670Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; HistoryGetByGroupB093613F(HistoryGetByGroupB093613FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryGetByGroupB093613F(new HistoryGetByGroupB093613FRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<HistoryGetByGroupB093613FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryGetByGroupB093613FRequest](src/Act/Requests/History/HistoryGetByGroupB093613FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryGetByGroupB093613FError](src/Act/Errors/HistoryGetByGroupB093613FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; HistoryGetByOpportunityBc00064D(HistoryGetByOpportunityBc00064DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryGetByOpportunityBc00064D(new HistoryGetByOpportunityBc00064DRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<HistoryGetByOpportunityBc00064DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryGetByOpportunityBc00064DRequest](src/Act/Requests/History/HistoryGetByOpportunityBc00064DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryGetByOpportunityBc00064DError](src/Act/Errors/HistoryGetByOpportunityBc00064DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsHistoriesHistory&gt; HistoryGetE89Efec9(HistoryGetE89Efec9Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryGetE89Efec9(new HistoryGetE89Efec9Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsHistoriesHistory
}
catch (ApiException<HistoryGetE89Efec9Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryGetE89Efec9Request](src/Act/Requests/History/HistoryGetE89Efec9Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryGetE89Efec9Error](src/Act/Errors/HistoryGetE89Efec9Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsHistoriesHistory&gt;&gt; HistoryGetF9Fa0741(HistoryGetF9Fa0741Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryGetF9Fa0741(new HistoryGetF9Fa0741Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsHistoriesHistory>
}
catch (ApiException<HistoryGetF9Fa0741Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryGetF9Fa0741Request](src/Act/Requests/History/HistoryGetF9Fa0741Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryGetF9Fa0741Error](src/Act/Errors/HistoryGetF9Fa0741Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsHistoriesHistory&gt; HistoryPatchB2B2Dd81(HistoryPatchB2B2Dd81Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryPatchB2B2Dd81(new HistoryPatchB2B2Dd81Request
    {
        IdTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsHistoriesHistory
}
catch (ApiException<HistoryPatchB2B2Dd81Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryPatchB2B2Dd81Request](src/Act/Requests/History/HistoryPatchB2B2Dd81Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryPatchB2B2Dd81Error](src/Act/Errors/HistoryPatchB2B2Dd81Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsHistoriesHistory&gt; HistoryPostE2B6Cabd(HistoryPostE2B6CabdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryPostE2B6Cabd(new HistoryPostE2B6CabdRequest());
    // TODO: Handle 'response' of type ActWebApiModelsHistoriesHistory
}
catch (ApiException<HistoryPostE2B6CabdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryPostE2B6CabdRequest](src/Act/Requests/History/HistoryPostE2B6CabdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryPostE2B6CabdError](src/Act/Errors/HistoryPostE2B6CabdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsHistoriesHistory&gt; HistoryPutContactInHistory59F6F097(HistoryPutContactInHistory59F6F097Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryPutContactInHistory59F6F097(new HistoryPutContactInHistory59F6F097Request
    {
        Id = "some example string",
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsHistoriesHistory
}
catch (ApiException<HistoryPutContactInHistory59F6F097Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryPutContactInHistory59F6F097Request](src/Act/Requests/History/HistoryPutContactInHistory59F6F097Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryPutContactInHistory59F6F097Error](src/Act/Errors/HistoryPutContactInHistory59F6F097Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsHistoriesHistory&gt; HistoryPut5Ef99B3D(HistoryPut5Ef99B3DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.History.HistoryPut5Ef99B3D(new HistoryPut5Ef99B3DRequest
    {
        IdTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsHistoriesHistory
}
catch (ApiException<HistoryPut5Ef99B3DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryPut5Ef99B3DRequest](src/Act/Requests/History/HistoryPut5Ef99B3DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsHistoriesHistory](src/Act/Models/ActWebApiModelsHistoriesHistory.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryPut5Ef99B3DError](src/Act/Errors/HistoryPut5Ef99B3DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## HistoryTypes

> Source: [HistoryTypes](src/Act/Api/HistoryTypes.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataTypeCodesActivityType&gt;&gt; HistoryTypesGetDeprecatedHistoryTypeByName3232927F(HistoryTypesGetDeprecatedHistoryTypeByName3232927FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HistoryTypes.HistoryTypesGetDeprecatedHistoryTypeByName3232927F(
        new HistoryTypesGetDeprecatedHistoryTypeByName3232927FRequest { Name = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataTypeCodesActivityType>
}
catch (ApiException<HistoryTypesGetDeprecatedHistoryTypeByName3232927FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryTypesGetDeprecatedHistoryTypeByName3232927FRequest](src/Act/Requests/HistoryTypes/HistoryTypesGetDeprecatedHistoryTypeByName3232927FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataTypeCodesActivityType](src/Act/Models/ActWebApiModelsMetaDataTypeCodesActivityType.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryTypesGetDeprecatedHistoryTypeByName3232927FError](src/Act/Errors/HistoryTypesGetDeprecatedHistoryTypeByName3232927FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataTypeCodesHistoryType&gt;&gt; HistoryTypesGetDeprecatedHistoryTypes76F493Ab(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HistoryTypes.HistoryTypesGetDeprecatedHistoryTypes76F493Ab();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>
}
catch (ApiException<HistoryTypesGetDeprecatedHistoryTypes76F493AbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataTypeCodesHistoryType](src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryTypesGetDeprecatedHistoryTypes76F493AbError](src/Act/Errors/HistoryTypesGetDeprecatedHistoryTypes76F493AbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataTypeCodesHistoryType&gt; HistoryTypesGetHistoryTypeById4E0Af16E(HistoryTypesGetHistoryTypeById4E0Af16ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HistoryTypes.HistoryTypesGetHistoryTypeById4E0Af16E(
        new HistoryTypesGetHistoryTypeById4E0Af16ERequest { Id = 1 });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataTypeCodesHistoryType
}
catch (ApiException<HistoryTypesGetHistoryTypeById4E0Af16EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryTypesGetHistoryTypeById4E0Af16ERequest](src/Act/Requests/HistoryTypes/HistoryTypesGetHistoryTypeById4E0Af16ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataTypeCodesHistoryType](src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryTypesGetHistoryTypeById4E0Af16EError](src/Act/Errors/HistoryTypesGetHistoryTypeById4E0Af16EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataTypeCodesHistoryType&gt;&gt; HistoryTypesGetHistoryTypesByTaskTypeIdC004Badf(HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HistoryTypes.HistoryTypesGetHistoryTypesByTaskTypeIdC004Badf(
        new HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfRequest { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>
}
catch (ApiException<HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfRequest](src/Act/Requests/HistoryTypes/HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataTypeCodesHistoryType](src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfError](src/Act/Errors/HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataTypeCodesHistoryType&gt;&gt; HistoryTypesGetHistoryTypes2691B741(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.HistoryTypes.HistoryTypesGetHistoryTypes2691B741();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>
}
catch (ApiException<HistoryTypesGetHistoryTypes2691B741Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataTypeCodesHistoryType](src/Act/Models/ActWebApiModelsMetaDataTypeCodesHistoryType.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[HistoryTypesGetHistoryTypes2691B741Error](src/Act/Errors/HistoryTypesGetHistoryTypes2691B741Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Import

> Source: [Import](src/Act/Api/Import.cs)

<details>
<summary><code>Task&lt;ActWebApiModelsImportImportResult&gt; ImportGetImportResult0Bf82A0A(ImportGetImportResult0Bf82A0ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.ImportGetImportResult0Bf82A0A(new ImportGetImportResult0Bf82A0ARequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsImportImportResult
}
catch (ApiException<ImportGetImportResult0Bf82A0AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportGetImportResult0Bf82A0ARequest](src/Act/Requests/Import/ImportGetImportResult0Bf82A0ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsImportImportResult](src/Act/Models/ActWebApiModelsImportImportResult.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ImportGetImportResult0Bf82A0AError](src/Act/Errors/ImportGetImportResult0Bf82A0AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsImportMappingData&gt; ImportPostImportMappingC381049D(ImportPostImportMappingC381049DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.ImportPostImportMappingC381049D(new ImportPostImportMappingC381049DRequest
    {
        EntityType = EntityType.Contact,
    });
    // TODO: Handle 'response' of type ActWebApiModelsImportMappingData
}
catch (ApiException<ImportPostImportMappingC381049DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportPostImportMappingC381049DRequest](src/Act/Requests/Import/ImportPostImportMappingC381049DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsImportMappingData](src/Act/Models/ActWebApiModelsImportMappingData.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ImportPostImportMappingC381049DError](src/Act/Errors/ImportPostImportMappingC381049DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsImportGenerateImport&gt; ImportPostImportFf1F73F5(ImportPostImportFf1F73F5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.ImportPostImportFf1F73F5(new ImportPostImportFf1F73F5Request());
    // TODO: Handle 'response' of type ActWebApiModelsImportGenerateImport
}
catch (ApiException<ImportPostImportFf1F73F5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportPostImportFf1F73F5Request](src/Act/Requests/Import/ImportPostImportFf1F73F5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsImportGenerateImport](src/Act/Models/ActWebApiModelsImportGenerateImport.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ImportPostImportFf1F73F5Error](src/Act/Errors/ImportPostImportFf1F73F5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ImportPostStartImport39Edcfd5(ImportPostStartImport39Edcfd5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Import.ImportPostStartImport39Edcfd5(new ImportPostStartImport39Edcfd5Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ImportPostStartImport39Edcfd5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ImportPostStartImport39Edcfd5Request](src/Act/Requests/Import/ImportPostStartImport39Edcfd5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ImportPostStartImport39Edcfd5Error](src/Act/Errors/ImportPostStartImport39Edcfd5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MarketingAutomations

> Source: [MarketingAutomations](src/Act/Api/MarketingAutomations.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMarketingAutomationCampaignResult&gt;&gt; MarketingAutomationsGetCampaignResults2Dd93C76(MarketingAutomationsGetCampaignResults2Dd93C76Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MarketingAutomations.MarketingAutomationsGetCampaignResults2Dd93C76(
        new MarketingAutomationsGetCampaignResults2Dd93C76Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMarketingAutomationCampaignResult>
}
catch (ApiException<MarketingAutomationsGetCampaignResults2Dd93C76Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MarketingAutomationsGetCampaignResults2Dd93C76Request](src/Act/Requests/MarketingAutomations/MarketingAutomationsGetCampaignResults2Dd93C76Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMarketingAutomationCampaignResult](src/Act/Models/ActWebApiModelsMarketingAutomationCampaignResult.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MarketingAutomationsGetCampaignResults2Dd93C76Error](src/Act/Errors/MarketingAutomationsGetCampaignResults2Dd93C76Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMarketingAutomationCampaign&gt;&gt; MarketingAutomationsGetCampaign29De6Bdc(MarketingAutomationsGetCampaign29De6BdcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MarketingAutomations.MarketingAutomationsGetCampaign29De6Bdc(
        new MarketingAutomationsGetCampaign29De6BdcRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMarketingAutomationCampaign>
}
catch (ApiException<MarketingAutomationsGetCampaign29De6BdcError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MarketingAutomationsGetCampaign29De6BdcRequest](src/Act/Requests/MarketingAutomations/MarketingAutomationsGetCampaign29De6BdcRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMarketingAutomationCampaign](src/Act/Models/ActWebApiModelsMarketingAutomationCampaign.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MarketingAutomationsGetCampaign29De6BdcError](src/Act/Errors/MarketingAutomationsGetCampaign29De6BdcError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMarketingAutomationMarketingAutomationEmail&gt; MarketingAutomationsPostEmail60Dbc5D7(MarketingAutomationsPostEmail60Dbc5D7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MarketingAutomations.MarketingAutomationsPostEmail60Dbc5D7(
        new MarketingAutomationsPostEmail60Dbc5D7Request
        {
            EmailId = "some example string",
            CampaignId = "some example string",
            CampaignName = "some example string",
        });
    // TODO: Handle 'response' of type ActWebApiModelsMarketingAutomationMarketingAutomationEmail
}
catch (ApiException<MarketingAutomationsPostEmail60Dbc5D7Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MarketingAutomationsPostEmail60Dbc5D7Request](src/Act/Requests/MarketingAutomations/MarketingAutomationsPostEmail60Dbc5D7Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMarketingAutomationMarketingAutomationEmail](src/Act/Models/ActWebApiModelsMarketingAutomationMarketingAutomationEmail.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MarketingAutomationsPostEmail60Dbc5D7Error](src/Act/Errors/MarketingAutomationsPostEmail60Dbc5D7Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## MetadataInfo

> Source: [MetadataInfo](src/Act/Api/MetadataInfo.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; MetadataInfoDeleteDropDownList796D9B2D(MetadataInfoDeleteDropDownList796D9B2DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoDeleteDropDownList796D9B2D(
        new MetadataInfoDeleteDropDownList796D9B2DRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<MetadataInfoDeleteDropDownList796D9B2DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoDeleteDropDownList796D9B2DRequest](src/Act/Requests/MetadataInfo/MetadataInfoDeleteDropDownList796D9B2DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoDeleteDropDownList796D9B2DError](src/Act/Errors/MetadataInfoDeleteDropDownList796D9B2DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; MetadataInfoDeleteField96Acdbd0(MetadataInfoDeleteField96Acdbd0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoDeleteField96Acdbd0(new MetadataInfoDeleteField96Acdbd0Request
    {
        RecordType = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<MetadataInfoDeleteField96Acdbd0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoDeleteField96Acdbd0Request](src/Act/Requests/MetadataInfo/MetadataInfoDeleteField96Acdbd0Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoDeleteField96Acdbd0Error](src/Act/Errors/MetadataInfoDeleteField96Acdbd0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; MetadataInfoDeleteTable98A5268E(MetadataInfoDeleteTable98A5268ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoDeleteTable98A5268E(new MetadataInfoDeleteTable98A5268ERequest
    {
        RecordType = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<MetadataInfoDeleteTable98A5268EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoDeleteTable98A5268ERequest](src/Act/Requests/MetadataInfo/MetadataInfoDeleteTable98A5268ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoDeleteTable98A5268EError](src/Act/Errors/MetadataInfoDeleteTable98A5268EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataTypeCodesEnumTypes&gt;&gt; MetadataInfoGetAllowedDataTypesC0Bd5F64(MetadataInfoGetAllowedDataTypesC0Bd5F64Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetAllowedDataTypesC0Bd5F64(
        new MetadataInfoGetAllowedDataTypesC0Bd5F64Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataTypeCodesEnumTypes>
}
catch (ApiException<MetadataInfoGetAllowedDataTypesC0Bd5F64Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoGetAllowedDataTypesC0Bd5F64Request](src/Act/Requests/MetadataInfo/MetadataInfoGetAllowedDataTypesC0Bd5F64Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataTypeCodesEnumTypes](src/Act/Models/ActWebApiModelsMetaDataTypeCodesEnumTypes.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetAllowedDataTypesC0Bd5F64Error](src/Act/Errors/MetadataInfoGetAllowedDataTypesC0Bd5F64Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MetadataInfoGetCacheRefresh2B36A257(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataInfo.MetadataInfoGetCacheRefresh2B36A257();
}
catch (ApiException<MetadataInfoGetCacheRefresh2B36A257Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetCacheRefresh2B36A257Error](src/Act/Errors/MetadataInfoGetCacheRefresh2B36A257Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataPicklistsDropDownList&gt; MetadataInfoGetDropDownListE02B587D(MetadataInfoGetDropDownListE02B587DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetDropDownListE02B587D(
        new MetadataInfoGetDropDownListE02B587DRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataPicklistsDropDownList
}
catch (ApiException<MetadataInfoGetDropDownListE02B587DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoGetDropDownListE02B587DRequest](src/Act/Requests/MetadataInfo/MetadataInfoGetDropDownListE02B587DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataPicklistsDropDownList](src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownList.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetDropDownListE02B587DError](src/Act/Errors/MetadataInfoGetDropDownListE02B587DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataPicklistsDropDownList&gt;&gt; MetadataInfoGetDropDownLists1C3E17D1(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetDropDownLists1C3E17D1();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownList>
}
catch (ApiException<MetadataInfoGetDropDownLists1C3E17D1Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataPicklistsDropDownList](src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownList.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetDropDownLists1C3E17D1Error](src/Act/Errors/MetadataInfoGetDropDownLists1C3E17D1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataPicklistsDropDownPickListItem&gt; MetadataInfoGetDropDownPickListItemC1E8E2A4(MetadataInfoGetDropDownPickListItemC1E8E2A4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetDropDownPickListItemC1E8E2A4(
        new MetadataInfoGetDropDownPickListItemC1E8E2A4Request
        {
            List = "some example string",
            Item = "some example string",
        });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataPicklistsDropDownPickListItem
}
catch (ApiException<MetadataInfoGetDropDownPickListItemC1E8E2A4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoGetDropDownPickListItemC1E8E2A4Request](src/Act/Requests/MetadataInfo/MetadataInfoGetDropDownPickListItemC1E8E2A4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataPicklistsDropDownPickListItem](src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownPickListItem.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetDropDownPickListItemC1E8E2A4Error](src/Act/Errors/MetadataInfoGetDropDownPickListItemC1E8E2A4Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataPicklistsDropDownPickListItem&gt;&gt; MetadataInfoGetDropDownPickListItems452A074F(MetadataInfoGetDropDownPickListItems452A074FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetDropDownPickListItems452A074F(
        new MetadataInfoGetDropDownPickListItems452A074FRequest { List = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>
}
catch (ApiException<MetadataInfoGetDropDownPickListItems452A074FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoGetDropDownPickListItems452A074FRequest](src/Act/Requests/MetadataInfo/MetadataInfoGetDropDownPickListItems452A074FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataPicklistsDropDownPickListItem](src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownPickListItem.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetDropDownPickListItems452A074FError](src/Act/Errors/MetadataInfoGetDropDownPickListItems452A074FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataSchemaColumn&gt;&gt; MetadataInfoGetEntities76Edef77(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetEntities76Edef77();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataSchemaColumn>
}
catch (ApiException<MetadataInfoGetEntities76Edef77Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataSchemaColumn](src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetEntities76Edef77Error](src/Act/Errors/MetadataInfoGetEntities76Edef77Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataSchemaColumn&gt; MetadataInfoGetField43A47Ef1(MetadataInfoGetField43A47Ef1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetField43A47Ef1(new MetadataInfoGetField43A47Ef1Request
    {
        RecordType = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataSchemaColumn
}
catch (ApiException<MetadataInfoGetField43A47Ef1Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoGetField43A47Ef1Request](src/Act/Requests/MetadataInfo/MetadataInfoGetField43A47Ef1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataSchemaColumn](src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetField43A47Ef1Error](src/Act/Errors/MetadataInfoGetField43A47Ef1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataSchemaColumn&gt; MetadataInfoGetField76332063(MetadataInfoGetField76332063Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetField76332063(new MetadataInfoGetField76332063Request());
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataSchemaColumn
}
catch (ApiException<MetadataInfoGetField76332063Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoGetField76332063Request](src/Act/Requests/MetadataInfo/MetadataInfoGetField76332063Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataSchemaColumn](src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetField76332063Error](src/Act/Errors/MetadataInfoGetField76332063Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataSchemaColumn&gt; MetadataInfoGetField92E2951A(MetadataInfoGetField92E2951ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetField92E2951A(new MetadataInfoGetField92E2951ARequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataSchemaColumn
}
catch (ApiException<MetadataInfoGetField92E2951AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoGetField92E2951ARequest](src/Act/Requests/MetadataInfo/MetadataInfoGetField92E2951ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataSchemaColumn](src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetField92E2951AError](src/Act/Errors/MetadataInfoGetField92E2951AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataSchemaColumn&gt;&gt; MetadataInfoGetFields387Ca408(MetadataInfoGetFields387Ca408Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetFields387Ca408(new MetadataInfoGetFields387Ca408Request
    {
        RecordType = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataSchemaColumn>
}
catch (ApiException<MetadataInfoGetFields387Ca408Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoGetFields387Ca408Request](src/Act/Requests/MetadataInfo/MetadataInfoGetFields387Ca408Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataSchemaColumn](src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetFields387Ca408Error](src/Act/Errors/MetadataInfoGetFields387Ca408Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataPicklistsPickList&gt; MetadataInfoGetPicklist0Eaac225(MetadataInfoGetPicklist0Eaac225Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetPicklist0Eaac225(new MetadataInfoGetPicklist0Eaac225Request
    {
        Id = "some example string",
        RecordType = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataPicklistsPickList
}
catch (ApiException<MetadataInfoGetPicklist0Eaac225Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoGetPicklist0Eaac225Request](src/Act/Requests/MetadataInfo/MetadataInfoGetPicklist0Eaac225Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataPicklistsPickList](src/Act/Models/ActWebApiModelsMetaDataPicklistsPickList.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetPicklist0Eaac225Error](src/Act/Errors/MetadataInfoGetPicklist0Eaac225Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataPicklistsPickList&gt;&gt; MetadataInfoGetPicklists8295Bdc6(MetadataInfoGetPicklists8295Bdc6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoGetPicklists8295Bdc6(
        new MetadataInfoGetPicklists8295Bdc6Request { RecordType = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataPicklistsPickList>
}
catch (ApiException<MetadataInfoGetPicklists8295Bdc6Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoGetPicklists8295Bdc6Request](src/Act/Requests/MetadataInfo/MetadataInfoGetPicklists8295Bdc6Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataPicklistsPickList](src/Act/Models/ActWebApiModelsMetaDataPicklistsPickList.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoGetPicklists8295Bdc6Error](src/Act/Errors/MetadataInfoGetPicklists8295Bdc6Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task MetadataInfoPostCacheRefreshD813A0E2(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.MetadataInfo.MetadataInfoPostCacheRefreshD813A0E2();
}
catch (ApiException<MetadataInfoPostCacheRefreshD813A0E2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoPostCacheRefreshD813A0E2Error](src/Act/Errors/MetadataInfoPostCacheRefreshD813A0E2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataPicklistsDropDownList&gt; MetadataInfoPostDropDownList15B36751(MetadataInfoPostDropDownList15B36751Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoPostDropDownList15B36751(
        new MetadataInfoPostDropDownList15B36751Request
        {
            Name = "some example string",
            Type = TypeActWebApiMetadataInfoApi.Character,
        });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataPicklistsDropDownList
}
catch (ApiException<MetadataInfoPostDropDownList15B36751Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoPostDropDownList15B36751Request](src/Act/Requests/MetadataInfo/MetadataInfoPostDropDownList15B36751Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataPicklistsDropDownList](src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownList.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoPostDropDownList15B36751Error](src/Act/Errors/MetadataInfoPostDropDownList15B36751Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataSchemaNewColumn&gt; MetadataInfoPostFieldAd1Fa9C5(MetadataInfoPostFieldAd1Fa9C5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoPostFieldAd1Fa9C5(new MetadataInfoPostFieldAd1Fa9C5Request
    {
        RecordType = "some example string",
        Name = "some example string",
        Type = TypeYesNo.YesNo,
    });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataSchemaNewColumn
}
catch (ApiException<MetadataInfoPostFieldAd1Fa9C5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoPostFieldAd1Fa9C5Request](src/Act/Requests/MetadataInfo/MetadataInfoPostFieldAd1Fa9C5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataSchemaNewColumn](src/Act/Models/ActWebApiModelsMetaDataSchemaNewColumn.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoPostFieldAd1Fa9C5Error](src/Act/Errors/MetadataInfoPostFieldAd1Fa9C5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataSchemaEntity&gt; MetadataInfoPostTable6Abdbd3A(MetadataInfoPostTable6Abdbd3ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoPostTable6Abdbd3A(new MetadataInfoPostTable6Abdbd3ARequest
    {
        Name = "some example string",
        DisplayName = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataSchemaEntity
}
catch (ApiException<MetadataInfoPostTable6Abdbd3AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoPostTable6Abdbd3ARequest](src/Act/Requests/MetadataInfo/MetadataInfoPostTable6Abdbd3ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataSchemaEntity](src/Act/Models/ActWebApiModelsMetaDataSchemaEntity.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoPostTable6Abdbd3AError](src/Act/Errors/MetadataInfoPostTable6Abdbd3AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataPicklistsDropDownList&gt; MetadataInfoPutDropDownList235230B0(MetadataInfoPutDropDownList235230B0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoPutDropDownList235230B0(
        new MetadataInfoPutDropDownList235230B0Request { IdTemplate = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataPicklistsDropDownList
}
catch (ApiException<MetadataInfoPutDropDownList235230B0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoPutDropDownList235230B0Request](src/Act/Requests/MetadataInfo/MetadataInfoPutDropDownList235230B0Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataPicklistsDropDownList](src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownList.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoPutDropDownList235230B0Error](src/Act/Errors/MetadataInfoPutDropDownList235230B0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsMetaDataSchemaColumn&gt; MetadataInfoPutFieldE8Fc57Ab(MetadataInfoPutFieldE8Fc57AbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.MetadataInfo.MetadataInfoPutFieldE8Fc57Ab(new MetadataInfoPutFieldE8Fc57AbRequest
    {
        IdTemplate = "some example string",
        RecordTypeTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsMetaDataSchemaColumn
}
catch (ApiException<MetadataInfoPutFieldE8Fc57AbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[MetadataInfoPutFieldE8Fc57AbRequest](src/Act/Requests/MetadataInfo/MetadataInfoPutFieldE8Fc57AbRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsMetaDataSchemaColumn](src/Act/Models/ActWebApiModelsMetaDataSchemaColumn.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[MetadataInfoPutFieldE8Fc57AbError](src/Act/Errors/MetadataInfoPutFieldE8Fc57AbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Notes

> Source: [Notes](src/Act/Api/Notes.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; NotesDeprecateDisassociateNoteFromContactA08A29Ee(NotesDeprecateDisassociateNoteFromContactA08A29EeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesDeprecateDisassociateNoteFromContactA08A29Ee(
        new NotesDeprecateDisassociateNoteFromContactA08A29EeRequest
        {
            Id = "some example string",
            ContactId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<NotesDeprecateDisassociateNoteFromContactA08A29EeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesDeprecateDisassociateNoteFromContactA08A29EeRequest](src/Act/Requests/Notes/NotesDeprecateDisassociateNoteFromContactA08A29EeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesDeprecateDisassociateNoteFromContactA08A29EeError](src/Act/Errors/NotesDeprecateDisassociateNoteFromContactA08A29EeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; NotesDeleteNoteFromContact285Bfdc0(NotesDeleteNoteFromContact285Bfdc0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesDeleteNoteFromContact285Bfdc0(new NotesDeleteNoteFromContact285Bfdc0Request
    {
        Id = "some example string",
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<NotesDeleteNoteFromContact285Bfdc0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesDeleteNoteFromContact285Bfdc0Request](src/Act/Requests/Notes/NotesDeleteNoteFromContact285Bfdc0Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesDeleteNoteFromContact285Bfdc0Error](src/Act/Errors/NotesDeleteNoteFromContact285Bfdc0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; NotesDelete158A8476(NotesDelete158A8476Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesDelete158A8476(new NotesDelete158A8476Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<NotesDelete158A8476Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesDelete158A8476Request](src/Act/Requests/Notes/NotesDelete158A8476Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesDelete158A8476Error](src/Act/Errors/NotesDelete158A8476Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; NotesDisassociateNoteFromContact8Feb308D(NotesDisassociateNoteFromContact8Feb308DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesDisassociateNoteFromContact8Feb308D(
        new NotesDisassociateNoteFromContact8Feb308DRequest
        {
            Id = "some example string",
            ContactId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<NotesDisassociateNoteFromContact8Feb308DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesDisassociateNoteFromContact8Feb308DRequest](src/Act/Requests/Notes/NotesDisassociateNoteFromContact8Feb308DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesDisassociateNoteFromContact8Feb308DError](src/Act/Errors/NotesDisassociateNoteFromContact8Feb308DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsNotesNote&gt;&gt; NotesGetByCompaniesAfa93Dff(NotesGetByCompaniesAfa93DffRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesGetByCompaniesAfa93Dff(new NotesGetByCompaniesAfa93DffRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsNotesNote>
}
catch (ApiException<NotesGetByCompaniesAfa93DffError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesGetByCompaniesAfa93DffRequest](src/Act/Requests/Notes/NotesGetByCompaniesAfa93DffRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesGetByCompaniesAfa93DffError](src/Act/Errors/NotesGetByCompaniesAfa93DffError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsNotesNote&gt;&gt; NotesGetByContact0Ecbdd59(NotesGetByContact0Ecbdd59Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesGetByContact0Ecbdd59(new NotesGetByContact0Ecbdd59Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsNotesNote>
}
catch (ApiException<NotesGetByContact0Ecbdd59Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesGetByContact0Ecbdd59Request](src/Act/Requests/Notes/NotesGetByContact0Ecbdd59Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesGetByContact0Ecbdd59Error](src/Act/Errors/NotesGetByContact0Ecbdd59Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsNotesNote&gt;&gt; NotesGetByGroupDep998Be8Ab(NotesGetByGroupDep998Be8AbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesGetByGroupDep998Be8Ab(new NotesGetByGroupDep998Be8AbRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsNotesNote>
}
catch (ApiException<NotesGetByGroupDep998Be8AbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesGetByGroupDep998Be8AbRequest](src/Act/Requests/Notes/NotesGetByGroupDep998Be8AbRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesGetByGroupDep998Be8AbError](src/Act/Errors/NotesGetByGroupDep998Be8AbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsNotesNote&gt;&gt; NotesGetByGroup032215Ff(NotesGetByGroup032215FfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesGetByGroup032215Ff(new NotesGetByGroup032215FfRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsNotesNote>
}
catch (ApiException<NotesGetByGroup032215FfError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesGetByGroup032215FfRequest](src/Act/Requests/Notes/NotesGetByGroup032215FfRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesGetByGroup032215FfError](src/Act/Errors/NotesGetByGroup032215FfError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsNotesNote&gt;&gt; NotesGetByOpportunityDeprecated8998Bfa6(NotesGetByOpportunityDeprecated8998Bfa6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesGetByOpportunityDeprecated8998Bfa6(
        new NotesGetByOpportunityDeprecated8998Bfa6Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsNotesNote>
}
catch (ApiException<NotesGetByOpportunityDeprecated8998Bfa6Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesGetByOpportunityDeprecated8998Bfa6Request](src/Act/Requests/Notes/NotesGetByOpportunityDeprecated8998Bfa6Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesGetByOpportunityDeprecated8998Bfa6Error](src/Act/Errors/NotesGetByOpportunityDeprecated8998Bfa6Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsNotesNote&gt;&gt; NotesGetByOpportunityDb8Ccf05(NotesGetByOpportunityDb8Ccf05Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesGetByOpportunityDb8Ccf05(new NotesGetByOpportunityDb8Ccf05Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsNotesNote>
}
catch (ApiException<NotesGetByOpportunityDb8Ccf05Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesGetByOpportunityDb8Ccf05Request](src/Act/Requests/Notes/NotesGetByOpportunityDb8Ccf05Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesGetByOpportunityDb8Ccf05Error](src/Act/Errors/NotesGetByOpportunityDb8Ccf05Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsNotesNote&gt; NotesGet2C9Bcb52(NotesGet2C9Bcb52Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesGet2C9Bcb52(new NotesGet2C9Bcb52Request { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsNotesNote
}
catch (ApiException<NotesGet2C9Bcb52Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesGet2C9Bcb52Request](src/Act/Requests/Notes/NotesGet2C9Bcb52Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesGet2C9Bcb52Error](src/Act/Errors/NotesGet2C9Bcb52Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsNotesNote&gt;&gt; NotesGet82Ba5566(NotesGet82Ba5566Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesGet82Ba5566(new NotesGet82Ba5566Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsNotesNote>
}
catch (ApiException<NotesGet82Ba5566Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesGet82Ba5566Request](src/Act/Requests/Notes/NotesGet82Ba5566Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesGet82Ba5566Error](src/Act/Errors/NotesGet82Ba5566Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsNotesNote&gt; NotesPatch5F3A0F8F(NotesPatch5F3A0F8FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

NoteTypeID is optional. If not supplied, the existing note type is preserved.
Passing an invalid NoteTypeID returns HTTP 400.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesPatch5F3A0F8F(new NotesPatch5F3A0F8FRequest
    {
        IdTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsNotesNote
}
catch (ApiException<NotesPatch5F3A0F8FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesPatch5F3A0F8FRequest](src/Act/Requests/Notes/NotesPatch5F3A0F8FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesPatch5F3A0F8FError](src/Act/Errors/NotesPatch5F3A0F8FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsNotesNote&gt; NotesPostDe6D7616(NotesPostDe6D7616Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

NoteTypeID is optional. If not supplied, it defaults to 100 (General).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesPostDe6D7616(new NotesPostDe6D7616Request());
    // TODO: Handle 'response' of type ActWebApiModelsNotesNote
}
catch (ApiException<NotesPostDe6D7616Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesPostDe6D7616Request](src/Act/Requests/Notes/NotesPostDe6D7616Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesPostDe6D7616Error](src/Act/Errors/NotesPostDe6D7616Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsNotesNote&gt; NotesPutContactInNoteE698D4D1(NotesPutContactInNoteE698D4D1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesPutContactInNoteE698D4D1(new NotesPutContactInNoteE698D4D1Request
    {
        Id = "some example string",
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsNotesNote
}
catch (ApiException<NotesPutContactInNoteE698D4D1Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesPutContactInNoteE698D4D1Request](src/Act/Requests/Notes/NotesPutContactInNoteE698D4D1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesPutContactInNoteE698D4D1Error](src/Act/Errors/NotesPutContactInNoteE698D4D1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsNotesNote&gt; NotesPut3281Df1B(NotesPut3281Df1BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Notes.NotesPut3281Df1B(new NotesPut3281Df1BRequest
    {
        IdTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsNotesNote
}
catch (ApiException<NotesPut3281Df1BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[NotesPut3281Df1BRequest](src/Act/Requests/Notes/NotesPut3281Df1BRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsNotesNote](src/Act/Models/ActWebApiModelsNotesNote.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[NotesPut3281Df1BError](src/Act/Errors/NotesPut3281Df1BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Opportunities

> Source: [Opportunities](src/Act/Api/Opportunities.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2(OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2(
        new OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Request { CompanyId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Request](src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Error](src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28F(OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28F(
        new OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FRequest
        {
            CompanyId = "some example string",
            OpportunityId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FRequest](src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FError](src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219C(OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219C(
        new OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CRequest
        {
            ContactId = "some example string",
            OpportunityId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CRequest](src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError](src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205(OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205(
        new OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Request { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Request](src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Error](src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409(OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409(
        new OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Request { GroupId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Request](src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Error](src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315Ea(OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315Ea(
        new OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaRequest
        {
            GroupId = "some example string",
            OpportunityId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaRequest](src/Act/Requests/Opportunities/OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaError](src/Act/Errors/OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OpportunitiesDeleteOpportunityProcess97684F2C(OpportunitiesDeleteOpportunityProcess97684F2CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesDeleteOpportunityProcess97684F2C(
        new OpportunitiesDeleteOpportunityProcess97684F2CRequest { ProcessId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OpportunitiesDeleteOpportunityProcess97684F2CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesDeleteOpportunityProcess97684F2CRequest](src/Act/Requests/Opportunities/OpportunitiesDeleteOpportunityProcess97684F2CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesDeleteOpportunityProcess97684F2CError](src/Act/Errors/OpportunitiesDeleteOpportunityProcess97684F2CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OpportunitiesDeleteOpportunityProduct82B0765D(OpportunitiesDeleteOpportunityProduct82B0765DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesDeleteOpportunityProduct82B0765D(
        new OpportunitiesDeleteOpportunityProduct82B0765DRequest
        {
            OpportunityId = "some example string",
            ProductId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OpportunitiesDeleteOpportunityProduct82B0765DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesDeleteOpportunityProduct82B0765DRequest](src/Act/Requests/Opportunities/OpportunitiesDeleteOpportunityProduct82B0765DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesDeleteOpportunityProduct82B0765DError](src/Act/Errors/OpportunitiesDeleteOpportunityProduct82B0765DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OpportunitiesDeleteOpportunityStageFbc359Ae(OpportunitiesDeleteOpportunityStageFbc359AeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesDeleteOpportunityStageFbc359Ae(
        new OpportunitiesDeleteOpportunityStageFbc359AeRequest { StageId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OpportunitiesDeleteOpportunityStageFbc359AeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesDeleteOpportunityStageFbc359AeRequest](src/Act/Requests/Opportunities/OpportunitiesDeleteOpportunityStageFbc359AeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesDeleteOpportunityStageFbc359AeError](src/Act/Errors/OpportunitiesDeleteOpportunityStageFbc359AeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OpportunitiesDeleteOpportunityC205C3A0(OpportunitiesDeleteOpportunityC205C3A0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesDeleteOpportunityC205C3A0(
        new OpportunitiesDeleteOpportunityC205C3A0Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<OpportunitiesDeleteOpportunityC205C3A0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesDeleteOpportunityC205C3A0Request](src/Act/Requests/Opportunities/OpportunitiesDeleteOpportunityC205C3A0Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesDeleteOpportunityC205C3A0Error](src/Act/Errors/OpportunitiesDeleteOpportunityC205C3A0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4Cf(OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4Cf(
        new OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfRequest { CompanyId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfRequest](src/Act/Requests/Opportunities/OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfError](src/Act/Errors/OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesGetAssociatedOpportunitiesFromContactDfc33Eae(OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetAssociatedOpportunitiesFromContactDfc33Eae(
        new OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeRequest { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeRequest](src/Act/Requests/Opportunities/OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeError](src/Act/Errors/OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5(OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5(
        new OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Request
        {
            EntityName = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Request](src/Act/Requests/Opportunities/OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Error](src/Act/Errors/OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8(OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8(
        new OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Request { GroupId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Request](src/Act/Requests/Opportunities/OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Error](src/Act/Errors/OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; OpportunitiesGetLookupBee648B9(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetLookupBee648B9();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Act/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesGetOpportunitiesDc941A41(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunitiesDc941A41();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesGetOpportunitiesDc941A41Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunitiesDc941A41Error](src/Act/Errors/OpportunitiesGetOpportunitiesDc941A41Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsAccessLevel&gt; OpportunitiesGetOpportunityAccessLevel8D67555D(OpportunitiesGetOpportunityAccessLevel8D67555DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunityAccessLevel8D67555D(
        new OpportunitiesGetOpportunityAccessLevel8D67555DRequest { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsContactsAccessLevel
}
catch (ApiException<OpportunitiesGetOpportunityAccessLevel8D67555DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetOpportunityAccessLevel8D67555DRequest](src/Act/Requests/Opportunities/OpportunitiesGetOpportunityAccessLevel8D67555DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsAccessLevel](src/Act/Models/ActWebApiModelsContactsAccessLevel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunityAccessLevel8D67555DError](src/Act/Errors/OpportunitiesGetOpportunityAccessLevel8D67555DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesGetOpportunityListCda0Cd53(OpportunitiesGetOpportunityListCda0Cd53Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunityListCda0Cd53(
        new OpportunitiesGetOpportunityListCda0Cd53Request { Ids = ["some example string"] });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesGetOpportunityListCda0Cd53Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetOpportunityListCda0Cd53Request](src/Act/Requests/Opportunities/OpportunitiesGetOpportunityListCda0Cd53Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunityListCda0Cd53Error](src/Act/Errors/OpportunitiesGetOpportunityListCda0Cd53Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi&gt; OpportunitiesGetOpportunityProcessD2Caf9Ee(OpportunitiesGetOpportunityProcessD2Caf9EeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunityProcessD2Caf9Ee(
        new OpportunitiesGetOpportunityProcessD2Caf9EeRequest { ProcessId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesGetOpportunityProcessD2Caf9EeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetOpportunityProcessD2Caf9EeRequest](src/Act/Requests/Opportunities/OpportunitiesGetOpportunityProcessD2Caf9EeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunityProcessD2Caf9EeError](src/Act/Errors/OpportunitiesGetOpportunityProcessD2Caf9EeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi&gt;&gt; OpportunitiesGetOpportunityProcesses5865E751(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunityProcesses5865E751();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesGetOpportunityProcesses5865E751Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunityProcesses5865E751Error](src/Act/Errors/OpportunitiesGetOpportunityProcesses5865E751Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesOpportunityProduct&gt; OpportunitiesGetOpportunityProductB07Eb976(OpportunitiesGetOpportunityProductB07Eb976Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunityProductB07Eb976(
        new OpportunitiesGetOpportunityProductB07Eb976Request
        {
            OpportunityId = "some example string",
            ProductId = "some example string",
        });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesOpportunityProduct
}
catch (ApiException<OpportunitiesGetOpportunityProductB07Eb976Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetOpportunityProductB07Eb976Request](src/Act/Requests/Opportunities/OpportunitiesGetOpportunityProductB07Eb976Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesOpportunityProduct](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityProduct.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunityProductB07Eb976Error](src/Act/Errors/OpportunitiesGetOpportunityProductB07Eb976Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityProduct&gt;&gt; OpportunitiesGetOpportunityProducts8E133Cee(OpportunitiesGetOpportunityProducts8E133CeeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunityProducts8E133Cee(
        new OpportunitiesGetOpportunityProducts8E133CeeRequest { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityProduct>
}
catch (ApiException<OpportunitiesGetOpportunityProducts8E133CeeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetOpportunityProducts8E133CeeRequest](src/Act/Requests/Opportunities/OpportunitiesGetOpportunityProducts8E133CeeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityProduct](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityProduct.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunityProducts8E133CeeError](src/Act/Errors/OpportunitiesGetOpportunityProducts8E133CeeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi&gt; OpportunitiesGetOpportunityStageAcc53B3A(OpportunitiesGetOpportunityStageAcc53B3ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunityStageAcc53B3A(
        new OpportunitiesGetOpportunityStageAcc53B3ARequest { StageId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesGetOpportunityStageAcc53B3AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetOpportunityStageAcc53B3ARequest](src/Act/Requests/Opportunities/OpportunitiesGetOpportunityStageAcc53B3ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunityStageAcc53B3AError](src/Act/Errors/OpportunitiesGetOpportunityStageAcc53B3AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi&gt;&gt; OpportunitiesGetOpportunityStagesByProcessB86A73Fe(OpportunitiesGetOpportunityStagesByProcessB86A73FeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunityStagesByProcessB86A73Fe(
        new OpportunitiesGetOpportunityStagesByProcessB86A73FeRequest { ProcessId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesGetOpportunityStagesByProcessB86A73FeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetOpportunityStagesByProcessB86A73FeRequest](src/Act/Requests/Opportunities/OpportunitiesGetOpportunityStagesByProcessB86A73FeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunityStagesByProcessB86A73FeError](src/Act/Errors/OpportunitiesGetOpportunityStagesByProcessB86A73FeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi&gt;&gt; OpportunitiesGetOpportunityStages6D9C2133(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunityStages6D9C2133();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesGetOpportunityStages6D9C2133Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunityStages6D9C2133Error](src/Act/Errors/OpportunitiesGetOpportunityStages6D9C2133Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt; OpportunitiesGetOpportunityE0756909(OpportunitiesGetOpportunityE0756909Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesGetOpportunityE0756909(
        new OpportunitiesGetOpportunityE0756909Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesGetOpportunityE0756909Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesGetOpportunityE0756909Request](src/Act/Requests/Opportunities/OpportunitiesGetOpportunityE0756909Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesGetOpportunityE0756909Error](src/Act/Errors/OpportunitiesGetOpportunityE0756909Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi&gt; OpportunitiesPatchOpportunityProcess06A5Ec19(OpportunitiesPatchOpportunityProcess06A5Ec19Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPatchOpportunityProcess06A5Ec19(
        new OpportunitiesPatchOpportunityProcess06A5Ec19Request { ProcessId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesPatchOpportunityProcess06A5Ec19Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPatchOpportunityProcess06A5Ec19Request](src/Act/Requests/Opportunities/OpportunitiesPatchOpportunityProcess06A5Ec19Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPatchOpportunityProcess06A5Ec19Error](src/Act/Errors/OpportunitiesPatchOpportunityProcess06A5Ec19Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesOpportunityProduct&gt; OpportunitiesPatchOpportunityProduct647E55Bb(OpportunitiesPatchOpportunityProduct647E55BbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPatchOpportunityProduct647E55Bb(
        new OpportunitiesPatchOpportunityProduct647E55BbRequest
        {
            OpportunityIdTemplate = "some example string",
            ProductIdTemplate = "some example string",
        });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesOpportunityProduct
}
catch (ApiException<OpportunitiesPatchOpportunityProduct647E55BbError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPatchOpportunityProduct647E55BbRequest](src/Act/Requests/Opportunities/OpportunitiesPatchOpportunityProduct647E55BbRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesOpportunityProduct](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityProduct.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPatchOpportunityProduct647E55BbError](src/Act/Errors/OpportunitiesPatchOpportunityProduct647E55BbError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi&gt; OpportunitiesPatchOpportunityStage33Fd1F55(OpportunitiesPatchOpportunityStage33Fd1F55Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPatchOpportunityStage33Fd1F55(
        new OpportunitiesPatchOpportunityStage33Fd1F55Request { StageId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesPatchOpportunityStage33Fd1F55Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPatchOpportunityStage33Fd1F55Request](src/Act/Requests/Opportunities/OpportunitiesPatchOpportunityStage33Fd1F55Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPatchOpportunityStage33Fd1F55Error](src/Act/Errors/OpportunitiesPatchOpportunityStage33Fd1F55Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt; OpportunitiesPatchOpportunity254E3997(OpportunitiesPatchOpportunity254E3997Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPatchOpportunity254E3997(
        new OpportunitiesPatchOpportunity254E3997Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesPatchOpportunity254E3997Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPatchOpportunity254E3997Request](src/Act/Requests/Opportunities/OpportunitiesPatchOpportunity254E3997Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPatchOpportunity254E3997Error](src/Act/Errors/OpportunitiesPatchOpportunity254E3997Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesProcessRequest&gt; OpportunitiesPostOpportunityProcess4F592A0C(OpportunitiesPostOpportunityProcess4F592A0CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPostOpportunityProcess4F592A0C(
        new OpportunitiesPostOpportunityProcess4F592A0CRequest());
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesProcessRequest
}
catch (ApiException<OpportunitiesPostOpportunityProcess4F592A0CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPostOpportunityProcess4F592A0CRequest](src/Act/Requests/Opportunities/OpportunitiesPostOpportunityProcess4F592A0CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesProcessRequest](src/Act/Models/ActWebApiModelsOpportunitiesProcessRequest.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPostOpportunityProcess4F592A0CError](src/Act/Errors/OpportunitiesPostOpportunityProcess4F592A0CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesOpportunityProduct&gt; OpportunitiesPostOpportunityProduct128Dc173(OpportunitiesPostOpportunityProduct128Dc173Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPostOpportunityProduct128Dc173(
        new OpportunitiesPostOpportunityProduct128Dc173Request { OpportunityIdTemplate = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesOpportunityProduct
}
catch (ApiException<OpportunitiesPostOpportunityProduct128Dc173Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPostOpportunityProduct128Dc173Request](src/Act/Requests/Opportunities/OpportunitiesPostOpportunityProduct128Dc173Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesOpportunityProduct](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityProduct.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPostOpportunityProduct128Dc173Error](src/Act/Errors/OpportunitiesPostOpportunityProduct128Dc173Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi&gt; OpportunitiesPostOpportunityStageB14F6438(OpportunitiesPostOpportunityStageB14F6438Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPostOpportunityStageB14F6438(
        new OpportunitiesPostOpportunityStageB14F6438Request { ProcessId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesPostOpportunityStageB14F6438Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPostOpportunityStageB14F6438Request](src/Act/Requests/Opportunities/OpportunitiesPostOpportunityStageB14F6438Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPostOpportunityStageB14F6438Error](src/Act/Errors/OpportunitiesPostOpportunityStageB14F6438Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt; OpportunitiesPostOpportunityA5Efcd6E(OpportunitiesPostOpportunityA5Efcd6ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPostOpportunityA5Efcd6E(
        new OpportunitiesPostOpportunityA5Efcd6ERequest());
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesPostOpportunityA5Efcd6EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPostOpportunityA5Efcd6ERequest](src/Act/Requests/Opportunities/OpportunitiesPostOpportunityA5Efcd6ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPostOpportunityA5Efcd6EError](src/Act/Errors/OpportunitiesPostOpportunityA5Efcd6EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979(OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979(
        new OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Request { CompanyId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Request](src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Error](src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2(OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2(
        new OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Request
        {
            CompanyId = "some example string",
            OpportunityId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Request](src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Error](src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesPutAssociatedOpportunitiesToContact11F1253C(OpportunitiesPutAssociatedOpportunitiesToContact11F1253CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutAssociatedOpportunitiesToContact11F1253C(
        new OpportunitiesPutAssociatedOpportunitiesToContact11F1253CRequest
        {
            ContactId = "some example string",
            OpportunityId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesPutAssociatedOpportunitiesToContact11F1253CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutAssociatedOpportunitiesToContact11F1253CRequest](src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToContact11F1253CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutAssociatedOpportunitiesToContact11F1253CError](src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToContact11F1253CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesPutAssociatedOpportunitiesToContactA692E128(OpportunitiesPutAssociatedOpportunitiesToContactA692E128Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutAssociatedOpportunitiesToContactA692E128(
        new OpportunitiesPutAssociatedOpportunitiesToContactA692E128Request { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesPutAssociatedOpportunitiesToContactA692E128Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutAssociatedOpportunitiesToContactA692E128Request](src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToContactA692E128Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutAssociatedOpportunitiesToContactA692E128Error](src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToContactA692E128Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015(OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015(
        new OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Request { GroupId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Request](src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Error](src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt;&gt; OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251D(OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251D(
        new OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DRequest
        {
            GroupId = "some example string",
            OpportunityId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>
}
catch (ApiException<OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DRequest](src/Act/Requests/Opportunities/OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DError](src/Act/Errors/OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsAccessLevel&gt; OpportunitiesPutOpportunityAccessors9206D7E6(OpportunitiesPutOpportunityAccessors9206D7E6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutOpportunityAccessors9206D7E6(
        new OpportunitiesPutOpportunityAccessors9206D7E6Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsContactsAccessLevel
}
catch (ApiException<OpportunitiesPutOpportunityAccessors9206D7E6Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutOpportunityAccessors9206D7E6Request](src/Act/Requests/Opportunities/OpportunitiesPutOpportunityAccessors9206D7E6Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsAccessLevel](src/Act/Models/ActWebApiModelsContactsAccessLevel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutOpportunityAccessors9206D7E6Error](src/Act/Errors/OpportunitiesPutOpportunityAccessors9206D7E6Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi&gt; OpportunitiesPutOpportunityProcess2391Cbff(OpportunitiesPutOpportunityProcess2391CbffRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutOpportunityProcess2391Cbff(
        new OpportunitiesPutOpportunityProcess2391CbffRequest { ProcessId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesPutOpportunityProcess2391CbffError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutOpportunityProcess2391CbffRequest](src/Act/Requests/Opportunities/OpportunitiesPutOpportunityProcess2391CbffRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutOpportunityProcess2391CbffError](src/Act/Errors/OpportunitiesPutOpportunityProcess2391CbffError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesOpportunityProduct&gt; OpportunitiesPutOpportunityProduct9E7Ea7C6(OpportunitiesPutOpportunityProduct9E7Ea7C6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutOpportunityProduct9E7Ea7C6(
        new OpportunitiesPutOpportunityProduct9E7Ea7C6Request
        {
            OpportunityIdTemplate = "some example string",
            ProductIdTemplate = "some example string",
        });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesOpportunityProduct
}
catch (ApiException<OpportunitiesPutOpportunityProduct9E7Ea7C6Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutOpportunityProduct9E7Ea7C6Request](src/Act/Requests/Opportunities/OpportunitiesPutOpportunityProduct9E7Ea7C6Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesOpportunityProduct](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityProduct.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutOpportunityProduct9E7Ea7C6Error](src/Act/Errors/OpportunitiesPutOpportunityProduct9E7Ea7C6Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi&gt; OpportunitiesPutOpportunityStageC1A3196D(OpportunitiesPutOpportunityStageC1A3196DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutOpportunityStageC1A3196D(
        new OpportunitiesPutOpportunityStageC1A3196DRequest { StageId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesPutOpportunityStageC1A3196DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutOpportunityStageC1A3196DRequest](src/Act/Requests/Opportunities/OpportunitiesPutOpportunityStageC1A3196DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutOpportunityStageC1A3196DError](src/Act/Errors/OpportunitiesPutOpportunityStageC1A3196DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi&gt; OpportunitiesPutOpportunityA7A0Ec30(OpportunitiesPutOpportunityA7A0Ec30Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Opportunities.OpportunitiesPutOpportunityA7A0Ec30(
        new OpportunitiesPutOpportunityA7A0Ec30Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi
}
catch (ApiException<OpportunitiesPutOpportunityA7A0Ec30Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OpportunitiesPutOpportunityA7A0Ec30Request](src/Act/Requests/Opportunities/OpportunitiesPutOpportunityA7A0Ec30Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi](src/Act/Models/ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[OpportunitiesPutOpportunityA7A0Ec30Error](src/Act/Errors/OpportunitiesPutOpportunityA7A0Ec30Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Preferences

> Source: [Preferences](src/Act/Api/Preferences.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; PreferencesDeletePreferencesDac20Ccd(PreferencesDeletePreferencesDac20CcdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesDeletePreferencesDac20Ccd(
        new PreferencesDeletePreferencesDac20CcdRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<PreferencesDeletePreferencesDac20CcdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PreferencesDeletePreferencesDac20CcdRequest](src/Act/Requests/Preferences/PreferencesDeletePreferencesDac20CcdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesDeletePreferencesDac20CcdError](src/Act/Errors/PreferencesDeletePreferencesDac20CcdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsPreferencesCalendarColorPalette&gt;&gt; PreferencesGetColorPaletteCd5A7Dac(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesGetColorPaletteCd5A7Dac();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsPreferencesCalendarColorPalette>
}
catch (ApiException<PreferencesGetColorPaletteCd5A7DacError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsPreferencesCalendarColorPalette](src/Act/Models/ActWebApiModelsPreferencesCalendarColorPalette.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesGetColorPaletteCd5A7DacError](src/Act/Errors/PreferencesGetColorPaletteCd5A7DacError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsPreferencesSalutationNamePreferences&gt; PreferencesGetContactSalutationPreferences2C8E9C92(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesGetContactSalutationPreferences2C8E9C92();
    // TODO: Handle 'response' of type ActWebApiModelsPreferencesSalutationNamePreferences
}
catch (ApiException<PreferencesGetContactSalutationPreferences2C8E9C92Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsPreferencesSalutationNamePreferences](src/Act/Models/ActWebApiModelsPreferencesSalutationNamePreferences.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesGetContactSalutationPreferences2C8E9C92Error](src/Act/Errors/PreferencesGetContactSalutationPreferences2C8E9C92Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsPreferencesDuplicatesPreferences&gt; PreferencesGetContactsDuplicatesSettings35C0Db85(PreferencesGetContactsDuplicatesSettings35C0Db85Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesGetContactsDuplicatesSettings35C0Db85(
        new PreferencesGetContactsDuplicatesSettings35C0Db85Request
        {
            RecordType = RecordTypeActWebApiPreferencesApi.Contact,
        });
    // TODO: Handle 'response' of type ActWebApiModelsPreferencesDuplicatesPreferences
}
catch (ApiException<PreferencesGetContactsDuplicatesSettings35C0Db85Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PreferencesGetContactsDuplicatesSettings35C0Db85Request](src/Act/Requests/Preferences/PreferencesGetContactsDuplicatesSettings35C0Db85Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsPreferencesDuplicatesPreferences](src/Act/Models/ActWebApiModelsPreferencesDuplicatesPreferences.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesGetContactsDuplicatesSettings35C0Db85Error](src/Act/Errors/PreferencesGetContactsDuplicatesSettings35C0Db85Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsPreferencesDuplicatesField&gt;&gt; PreferencesGetDuplicateFieldsD08C6E56(PreferencesGetDuplicateFieldsD08C6E56Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesGetDuplicateFieldsD08C6E56(
        new PreferencesGetDuplicateFieldsD08C6E56Request { RecordType = RecordTypeActWebApiPreferencesApi.Contact });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsPreferencesDuplicatesField>
}
catch (ApiException<PreferencesGetDuplicateFieldsD08C6E56Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PreferencesGetDuplicateFieldsD08C6E56Request](src/Act/Requests/Preferences/PreferencesGetDuplicateFieldsD08C6E56Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsPreferencesDuplicatesField](src/Act/Models/ActWebApiModelsPreferencesDuplicatesField.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesGetDuplicateFieldsD08C6E56Error](src/Act/Errors/PreferencesGetDuplicateFieldsD08C6E56Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersPreference&gt; PreferencesGetPreferences1Be4A240(PreferencesGetPreferences1Be4A240Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesGetPreferences1Be4A240(
        new PreferencesGetPreferences1Be4A240Request());
    // TODO: Handle 'response' of type ActWebApiModelsUsersPreference
}
catch (ApiException<PreferencesGetPreferences1Be4A240Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PreferencesGetPreferences1Be4A240Request](src/Act/Requests/Preferences/PreferencesGetPreferences1Be4A240Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersPreference](src/Act/Models/ActWebApiModelsUsersPreference.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesGetPreferences1Be4A240Error](src/Act/Errors/PreferencesGetPreferences1Be4A240Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsPreferencesTaskPreferences&gt; PreferencesGetTasksPreferences0D5D4992(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesGetTasksPreferences0D5D4992();
    // TODO: Handle 'response' of type ActWebApiModelsPreferencesTaskPreferences
}
catch (ApiException<PreferencesGetTasksPreferences0D5D4992Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsPreferencesTaskPreferences](src/Act/Models/ActWebApiModelsPreferencesTaskPreferences.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesGetTasksPreferences0D5D4992Error](src/Act/Errors/PreferencesGetTasksPreferences0D5D4992Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersPreference&gt; PreferencesPostPreferencesAc8Ae5E2(PreferencesPostPreferencesAc8Ae5E2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesPostPreferencesAc8Ae5E2(
        new PreferencesPostPreferencesAc8Ae5E2Request());
    // TODO: Handle 'response' of type ActWebApiModelsUsersPreference
}
catch (ApiException<PreferencesPostPreferencesAc8Ae5E2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PreferencesPostPreferencesAc8Ae5E2Request](src/Act/Requests/Preferences/PreferencesPostPreferencesAc8Ae5E2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersPreference](src/Act/Models/ActWebApiModelsUsersPreference.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesPostPreferencesAc8Ae5E2Error](src/Act/Errors/PreferencesPostPreferencesAc8Ae5E2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsPreferencesSalutationNamePreferences&gt; PreferencesPutContactSalutationPreferences610E1A3F(PreferencesPutContactSalutationPreferences610E1A3FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesPutContactSalutationPreferences610E1A3F(
        new PreferencesPutContactSalutationPreferences610E1A3FRequest());
    // TODO: Handle 'response' of type ActWebApiModelsPreferencesSalutationNamePreferences
}
catch (ApiException<PreferencesPutContactSalutationPreferences610E1A3FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PreferencesPutContactSalutationPreferences610E1A3FRequest](src/Act/Requests/Preferences/PreferencesPutContactSalutationPreferences610E1A3FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsPreferencesSalutationNamePreferences](src/Act/Models/ActWebApiModelsPreferencesSalutationNamePreferences.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesPutContactSalutationPreferences610E1A3FError](src/Act/Errors/PreferencesPutContactSalutationPreferences610E1A3FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsPreferencesDuplicatesPreferences&gt; PreferencesPutContactsDuplicatesSettings331Ae30F(PreferencesPutContactsDuplicatesSettings331Ae30FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesPutContactsDuplicatesSettings331Ae30F(
        new PreferencesPutContactsDuplicatesSettings331Ae30FRequest
        {
            RecordType = RecordTypeActWebApiPreferencesApi.Contact,
        });
    // TODO: Handle 'response' of type ActWebApiModelsPreferencesDuplicatesPreferences
}
catch (ApiException<PreferencesPutContactsDuplicatesSettings331Ae30FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PreferencesPutContactsDuplicatesSettings331Ae30FRequest](src/Act/Requests/Preferences/PreferencesPutContactsDuplicatesSettings331Ae30FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsPreferencesDuplicatesPreferences](src/Act/Models/ActWebApiModelsPreferencesDuplicatesPreferences.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesPutContactsDuplicatesSettings331Ae30FError](src/Act/Errors/PreferencesPutContactsDuplicatesSettings331Ae30FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersPreference&gt; PreferencesPutPreferences6Dbb04E0(PreferencesPutPreferences6Dbb04E0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesPutPreferences6Dbb04E0(
        new PreferencesPutPreferences6Dbb04E0Request { IdTemplate = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsUsersPreference
}
catch (ApiException<PreferencesPutPreferences6Dbb04E0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PreferencesPutPreferences6Dbb04E0Request](src/Act/Requests/Preferences/PreferencesPutPreferences6Dbb04E0Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersPreference](src/Act/Models/ActWebApiModelsUsersPreference.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesPutPreferences6Dbb04E0Error](src/Act/Errors/PreferencesPutPreferences6Dbb04E0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsPreferencesTaskPreferences&gt; PreferencesPutTasksPreferences33Bb4F54(PreferencesPutTasksPreferences33Bb4F54Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Preferences.PreferencesPutTasksPreferences33Bb4F54(
        new PreferencesPutTasksPreferences33Bb4F54Request());
    // TODO: Handle 'response' of type ActWebApiModelsPreferencesTaskPreferences
}
catch (ApiException<PreferencesPutTasksPreferences33Bb4F54Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PreferencesPutTasksPreferences33Bb4F54Request](src/Act/Requests/Preferences/PreferencesPutTasksPreferences33Bb4F54Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsPreferencesTaskPreferences](src/Act/Models/ActWebApiModelsPreferencesTaskPreferences.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[PreferencesPutTasksPreferences33Bb4F54Error](src/Act/Errors/PreferencesPutTasksPreferences33Bb4F54Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Products

> Source: [Products](src/Act/Api/Products.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ProductsDelete8Eb4A086(ProductsDelete8Eb4A086Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.ProductsDelete8Eb4A086(new ProductsDelete8Eb4A086Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ProductsDelete8Eb4A086Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProductsDelete8Eb4A086Request](src/Act/Requests/Products/ProductsDelete8Eb4A086Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ProductsDelete8Eb4A086Error](src/Act/Errors/ProductsDelete8Eb4A086Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsProductsProduct&gt; ProductsGet00075A29(ProductsGet00075A29Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.ProductsGet00075A29(new ProductsGet00075A29Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsProductsProduct
}
catch (ApiException<ProductsGet00075A29Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProductsGet00075A29Request](src/Act/Requests/Products/ProductsGet00075A29Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsProductsProduct](src/Act/Models/ActWebApiModelsProductsProduct.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ProductsGet00075A29Error](src/Act/Errors/ProductsGet00075A29Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsProductsProduct&gt;&gt; ProductsGetC9A89283(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.ProductsGetC9A89283();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsProductsProduct>
}
catch (ApiException<ProductsGetC9A89283Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsProductsProduct](src/Act/Models/ActWebApiModelsProductsProduct.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ProductsGetC9A89283Error](src/Act/Errors/ProductsGetC9A89283Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsProductsProduct&gt; ProductsPatch779E4Af5(ProductsPatch779E4Af5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.ProductsPatch779E4Af5(new ProductsPatch779E4Af5Request
    {
        IdTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsProductsProduct
}
catch (ApiException<ProductsPatch779E4Af5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProductsPatch779E4Af5Request](src/Act/Requests/Products/ProductsPatch779E4Af5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsProductsProduct](src/Act/Models/ActWebApiModelsProductsProduct.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ProductsPatch779E4Af5Error](src/Act/Errors/ProductsPatch779E4Af5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsProductsProduct&gt; ProductsPost37Ad3De4(ProductsPost37Ad3De4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.ProductsPost37Ad3De4(new ProductsPost37Ad3De4Request());
    // TODO: Handle 'response' of type ActWebApiModelsProductsProduct
}
catch (ApiException<ProductsPost37Ad3De4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProductsPost37Ad3De4Request](src/Act/Requests/Products/ProductsPost37Ad3De4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsProductsProduct](src/Act/Models/ActWebApiModelsProductsProduct.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ProductsPost37Ad3De4Error](src/Act/Errors/ProductsPost37Ad3De4Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsProductsProduct&gt; ProductsPut90182304(ProductsPut90182304Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Products.ProductsPut90182304(new ProductsPut90182304Request
    {
        IdTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsProductsProduct
}
catch (ApiException<ProductsPut90182304Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProductsPut90182304Request](src/Act/Requests/Products/ProductsPut90182304Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsProductsProduct](src/Act/Models/ActWebApiModelsProductsProduct.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[ProductsPut90182304Error](src/Act/Errors/ProductsPut90182304Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SecondaryContacts

> Source: [SecondaryContacts](src/Act/Api/SecondaryContacts.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SecondaryContactsDelete33369209(SecondaryContactsDelete33369209Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecondaryContacts.SecondaryContactsDelete33369209(
        new SecondaryContactsDelete33369209Request { ContactId = "some example string", Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SecondaryContactsDelete33369209Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SecondaryContactsDelete33369209Request](src/Act/Requests/SecondaryContacts/SecondaryContactsDelete33369209Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SecondaryContactsDelete33369209Error](src/Act/Errors/SecondaryContactsDelete33369209Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt; SecondaryContactsGet5Ae7C09D(SecondaryContactsGet5Ae7C09DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecondaryContacts.SecondaryContactsGet5Ae7C09D(new SecondaryContactsGet5Ae7C09DRequest
    {
        ContactId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsContactsContactActWebApiContactsApi
}
catch (ApiException<SecondaryContactsGet5Ae7C09DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SecondaryContactsGet5Ae7C09DRequest](src/Act/Requests/SecondaryContacts/SecondaryContactsGet5Ae7C09DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SecondaryContactsGet5Ae7C09DError](src/Act/Errors/SecondaryContactsGet5Ae7C09DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt;&gt; SecondaryContactsGetCd9Bb980(SecondaryContactsGetCd9Bb980Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecondaryContacts.SecondaryContactsGetCd9Bb980(new SecondaryContactsGetCd9Bb980Request
    {
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>
}
catch (ApiException<SecondaryContactsGetCd9Bb980Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SecondaryContactsGetCd9Bb980Request](src/Act/Requests/SecondaryContacts/SecondaryContactsGetCd9Bb980Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SecondaryContactsGetCd9Bb980Error](src/Act/Errors/SecondaryContactsGetCd9Bb980Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt; SecondaryContactsPatch29Cc2E85(SecondaryContactsPatch29Cc2E85Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecondaryContacts.SecondaryContactsPatch29Cc2E85(
        new SecondaryContactsPatch29Cc2E85Request
        {
            ContactId = "some example string",
            IdTemplate = "some example string",
        });
    // TODO: Handle 'response' of type ActWebApiModelsContactsContactActWebApiContactsApi
}
catch (ApiException<SecondaryContactsPatch29Cc2E85Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SecondaryContactsPatch29Cc2E85Request](src/Act/Requests/SecondaryContacts/SecondaryContactsPatch29Cc2E85Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SecondaryContactsPatch29Cc2E85Error](src/Act/Errors/SecondaryContactsPatch29Cc2E85Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt; SecondaryContactsPostC7Cbe102(SecondaryContactsPostC7Cbe102Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecondaryContacts.SecondaryContactsPostC7Cbe102(new SecondaryContactsPostC7Cbe102Request
    {
        ContactId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsContactsContactActWebApiContactsApi
}
catch (ApiException<SecondaryContactsPostC7Cbe102Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SecondaryContactsPostC7Cbe102Request](src/Act/Requests/SecondaryContacts/SecondaryContactsPostC7Cbe102Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SecondaryContactsPostC7Cbe102Error](src/Act/Errors/SecondaryContactsPostC7Cbe102Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SecondaryContactsPutPromoteBaf24408(SecondaryContactsPutPromoteBaf24408Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecondaryContacts.SecondaryContactsPutPromoteBaf24408(
        new SecondaryContactsPutPromoteBaf24408Request
        {
            ContactId = "some example string",
            Id = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SecondaryContactsPutPromoteBaf24408Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SecondaryContactsPutPromoteBaf24408Request](src/Act/Requests/SecondaryContacts/SecondaryContactsPutPromoteBaf24408Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SecondaryContactsPutPromoteBaf24408Error](src/Act/Errors/SecondaryContactsPutPromoteBaf24408Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsContactsContactActWebApiContactsApi&gt; SecondaryContactsPut5975Aaf3(SecondaryContactsPut5975Aaf3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SecondaryContacts.SecondaryContactsPut5975Aaf3(new SecondaryContactsPut5975Aaf3Request
    {
        ContactId = "some example string",
        IdTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsContactsContactActWebApiContactsApi
}
catch (ApiException<SecondaryContactsPut5975Aaf3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SecondaryContactsPut5975Aaf3Request](src/Act/Requests/SecondaryContacts/SecondaryContactsPut5975Aaf3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsContactsContactActWebApiContactsApi](src/Act/Models/ActWebApiModelsContactsContactActWebApiContactsApi.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SecondaryContactsPut5975Aaf3Error](src/Act/Errors/SecondaryContactsPut5975Aaf3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SupplementalFiles

> Source: [SupplementalFiles](src/Act/Api/SupplementalFiles.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SupplementalFilesDeleteByActivity6E842025(SupplementalFilesDeleteByActivity6E842025Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesDeleteByActivity6E842025(
        new SupplementalFilesDeleteByActivity6E842025Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SupplementalFilesDeleteByActivity6E842025Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesDeleteByActivity6E842025Request](src/Act/Requests/SupplementalFiles/SupplementalFilesDeleteByActivity6E842025Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesDeleteByActivity6E842025Error](src/Act/Errors/SupplementalFilesDeleteByActivity6E842025Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SupplementalFilesDeleteByDocumentD3D6Ec90(SupplementalFilesDeleteByDocumentD3D6Ec90Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesDeleteByDocumentD3D6Ec90(
        new SupplementalFilesDeleteByDocumentD3D6Ec90Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SupplementalFilesDeleteByDocumentD3D6Ec90Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesDeleteByDocumentD3D6Ec90Request](src/Act/Requests/SupplementalFiles/SupplementalFilesDeleteByDocumentD3D6Ec90Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesDeleteByDocumentD3D6Ec90Error](src/Act/Errors/SupplementalFilesDeleteByDocumentD3D6Ec90Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SupplementalFilesDeleteByHistoryA660565D(SupplementalFilesDeleteByHistoryA660565DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesDeleteByHistoryA660565D(
        new SupplementalFilesDeleteByHistoryA660565DRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SupplementalFilesDeleteByHistoryA660565DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesDeleteByHistoryA660565DRequest](src/Act/Requests/SupplementalFiles/SupplementalFilesDeleteByHistoryA660565DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesDeleteByHistoryA660565DError](src/Act/Errors/SupplementalFilesDeleteByHistoryA660565DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SupplementalFilesDeleteByNote6C96060F(SupplementalFilesDeleteByNote6C96060FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesDeleteByNote6C96060F(
        new SupplementalFilesDeleteByNote6C96060FRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SupplementalFilesDeleteByNote6C96060FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesDeleteByNote6C96060FRequest](src/Act/Requests/SupplementalFiles/SupplementalFilesDeleteByNote6C96060FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesDeleteByNote6C96060FError](src/Act/Errors/SupplementalFilesDeleteByNote6C96060FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SupplementalFilesGetByActivityCf24B225(SupplementalFilesGetByActivityCf24B225Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesGetByActivityCf24B225(
        new SupplementalFilesGetByActivityCf24B225Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SupplementalFilesGetByActivityCf24B225Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesGetByActivityCf24B225Request](src/Act/Requests/SupplementalFiles/SupplementalFilesGetByActivityCf24B225Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesGetByActivityCf24B225Error](src/Act/Errors/SupplementalFilesGetByActivityCf24B225Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SupplementalFilesGetByDocument969374C4(SupplementalFilesGetByDocument969374C4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesGetByDocument969374C4(
        new SupplementalFilesGetByDocument969374C4Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SupplementalFilesGetByDocument969374C4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesGetByDocument969374C4Request](src/Act/Requests/SupplementalFiles/SupplementalFilesGetByDocument969374C4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesGetByDocument969374C4Error](src/Act/Errors/SupplementalFilesGetByDocument969374C4Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SupplementalFilesGetByHistoryC6Fd6D97(SupplementalFilesGetByHistoryC6Fd6D97Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesGetByHistoryC6Fd6D97(
        new SupplementalFilesGetByHistoryC6Fd6D97Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SupplementalFilesGetByHistoryC6Fd6D97Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesGetByHistoryC6Fd6D97Request](src/Act/Requests/SupplementalFiles/SupplementalFilesGetByHistoryC6Fd6D97Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesGetByHistoryC6Fd6D97Error](src/Act/Errors/SupplementalFilesGetByHistoryC6Fd6D97Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SupplementalFilesGetByNoteE6495E1B(SupplementalFilesGetByNoteE6495E1BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesGetByNoteE6495E1B(
        new SupplementalFilesGetByNoteE6495E1BRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SupplementalFilesGetByNoteE6495E1BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesGetByNoteE6495E1BRequest](src/Act/Requests/SupplementalFiles/SupplementalFilesGetByNoteE6495E1BRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesGetByNoteE6495E1BError](src/Act/Errors/SupplementalFilesGetByNoteE6495E1BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SupplementalFilesGetLayoutDefinitionB202Bfc9(SupplementalFilesGetLayoutDefinitionB202Bfc9Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesGetLayoutDefinitionB202Bfc9(
        new SupplementalFilesGetLayoutDefinitionB202Bfc9Request { Filename = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SupplementalFilesGetLayoutDefinitionB202Bfc9Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesGetLayoutDefinitionB202Bfc9Request](src/Act/Requests/SupplementalFiles/SupplementalFilesGetLayoutDefinitionB202Bfc9Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesGetLayoutDefinitionB202Bfc9Error](src/Act/Errors/SupplementalFilesGetLayoutDefinitionB202Bfc9Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsSupplementalFilesLayout&gt;&gt; SupplementalFilesGetLayoutDefinitionsA76A2Fac(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesGetLayoutDefinitionsA76A2Fac();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsSupplementalFilesLayout>
}
catch (ApiException<SupplementalFilesGetLayoutDefinitionsA76A2FacError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsSupplementalFilesLayout](src/Act/Models/ActWebApiModelsSupplementalFilesLayout.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesGetLayoutDefinitionsA76A2FacError](src/Act/Errors/SupplementalFilesGetLayoutDefinitionsA76A2FacError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SupplementalFilesGetUploadStatusA24Af9D4(SupplementalFilesGetUploadStatusA24Af9D4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesGetUploadStatusA24Af9D4(
        new SupplementalFilesGetUploadStatusA24Af9D4Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SupplementalFilesGetUploadStatusA24Af9D4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesGetUploadStatusA24Af9D4Request](src/Act/Requests/SupplementalFiles/SupplementalFilesGetUploadStatusA24Af9D4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesGetUploadStatusA24Af9D4Error](src/Act/Errors/SupplementalFilesGetUploadStatusA24Af9D4Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsAttachmentsAttachment&gt; SupplementalFilesPostActivityAttachment1E201089(SupplementalFilesPostActivityAttachment1E201089Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesPostActivityAttachment1E201089(
        new SupplementalFilesPostActivityAttachment1E201089Request { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsAttachmentsAttachment
}
catch (ApiException<SupplementalFilesPostActivityAttachment1E201089Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesPostActivityAttachment1E201089Request](src/Act/Requests/SupplementalFiles/SupplementalFilesPostActivityAttachment1E201089Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsAttachmentsAttachment](src/Act/Models/ActWebApiModelsAttachmentsAttachment.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesPostActivityAttachment1E201089Error](src/Act/Errors/SupplementalFilesPostActivityAttachment1E201089Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsAttachmentsAttachment&gt; SupplementalFilesPostDocumentAttachments32Fdfb20(SupplementalFilesPostDocumentAttachments32Fdfb20Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesPostDocumentAttachments32Fdfb20(
        new SupplementalFilesPostDocumentAttachments32Fdfb20Request { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsAttachmentsAttachment
}
catch (ApiException<SupplementalFilesPostDocumentAttachments32Fdfb20Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesPostDocumentAttachments32Fdfb20Request](src/Act/Requests/SupplementalFiles/SupplementalFilesPostDocumentAttachments32Fdfb20Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsAttachmentsAttachment](src/Act/Models/ActWebApiModelsAttachmentsAttachment.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesPostDocumentAttachments32Fdfb20Error](src/Act/Errors/SupplementalFilesPostDocumentAttachments32Fdfb20Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsAttachmentsAttachment&gt; SupplementalFilesPostHistoryAttachmentsB509Af9D(SupplementalFilesPostHistoryAttachmentsB509Af9DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesPostHistoryAttachmentsB509Af9D(
        new SupplementalFilesPostHistoryAttachmentsB509Af9DRequest { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsAttachmentsAttachment
}
catch (ApiException<SupplementalFilesPostHistoryAttachmentsB509Af9DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesPostHistoryAttachmentsB509Af9DRequest](src/Act/Requests/SupplementalFiles/SupplementalFilesPostHistoryAttachmentsB509Af9DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsAttachmentsAttachment](src/Act/Models/ActWebApiModelsAttachmentsAttachment.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesPostHistoryAttachmentsB509Af9DError](src/Act/Errors/SupplementalFilesPostHistoryAttachmentsB509Af9DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsAttachmentsAttachment&gt; SupplementalFilesPostNoteAttachmentsAcc89468(SupplementalFilesPostNoteAttachmentsAcc89468Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesPostNoteAttachmentsAcc89468(
        new SupplementalFilesPostNoteAttachmentsAcc89468Request { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsAttachmentsAttachment
}
catch (ApiException<SupplementalFilesPostNoteAttachmentsAcc89468Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SupplementalFilesPostNoteAttachmentsAcc89468Request](src/Act/Requests/SupplementalFiles/SupplementalFilesPostNoteAttachmentsAcc89468Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsAttachmentsAttachment](src/Act/Models/ActWebApiModelsAttachmentsAttachment.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesPostNoteAttachmentsAcc89468Error](src/Act/Errors/SupplementalFilesPostNoteAttachmentsAcc89468Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsAttachmentsAttachment&gt; SupplementalFilesPostTemplatesE92Ab914(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SupplementalFiles.SupplementalFilesPostTemplatesE92Ab914();
    // TODO: Handle 'response' of type ActWebApiModelsAttachmentsAttachment
}
catch (ApiException<SupplementalFilesPostTemplatesE92Ab914Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsAttachmentsAttachment](src/Act/Models/ActWebApiModelsAttachmentsAttachment.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SupplementalFilesPostTemplatesE92Ab914Error](src/Act/Errors/SupplementalFilesPostTemplatesE92Ab914Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SyncData

> Source: [SyncData](src/Act/Api/SyncData.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; SyncDataPostRefreshEmailIntegarionCache480299E9(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SyncData.SyncDataPostRefreshEmailIntegarionCache480299E9();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<SyncDataPostRefreshEmailIntegarionCache480299E9Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SyncDataPostRefreshEmailIntegarionCache480299E9Error](src/Act/Errors/SyncDataPostRefreshEmailIntegarionCache480299E9Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, string&gt;&gt; SyncDataPostSearchContactsByBusinessEmail094Fd90D(SyncDataPostSearchContactsByBusinessEmail094Fd90DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SyncData.SyncDataPostSearchContactsByBusinessEmail094Fd90D(
        new SyncDataPostSearchContactsByBusinessEmail094Fd90DRequest { Body = ["some example string"] });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, string>
}
catch (ApiException<SyncDataPostSearchContactsByBusinessEmail094Fd90DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SyncDataPostSearchContactsByBusinessEmail094Fd90DRequest](src/Act/Requests/SyncData/SyncDataPostSearchContactsByBusinessEmail094Fd90DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, string&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SyncDataPostSearchContactsByBusinessEmail094Fd90DError](src/Act/Errors/SyncDataPostSearchContactsByBusinessEmail094Fd90DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsSyncDataActivitySyncInfo&gt;&gt; SyncDataPostSearchSyncedCalendarUidsAc7119F4(SyncDataPostSearchSyncedCalendarUidsAc7119F4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SyncData.SyncDataPostSearchSyncedCalendarUidsAc7119F4(
        new SyncDataPostSearchSyncedCalendarUidsAc7119F4Request { Body = ["some example string"] });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsSyncDataActivitySyncInfo>
}
catch (ApiException<SyncDataPostSearchSyncedCalendarUidsAc7119F4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SyncDataPostSearchSyncedCalendarUidsAc7119F4Request](src/Act/Requests/SyncData/SyncDataPostSearchSyncedCalendarUidsAc7119F4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsSyncDataActivitySyncInfo](src/Act/Models/ActWebApiModelsSyncDataActivitySyncInfo.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SyncDataPostSearchSyncedCalendarUidsAc7119F4Error](src/Act/Errors/SyncDataPostSearchSyncedCalendarUidsAc7119F4Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;string&gt;&gt; SyncDataPostSearchSyncedExternalId8F2C702D(SyncDataPostSearchSyncedExternalId8F2C702DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SyncData.SyncDataPostSearchSyncedExternalId8F2C702D(
        new SyncDataPostSearchSyncedExternalId8F2C702DRequest { Body = ["some example string"] });
    // TODO: Handle 'response' of type IReadOnlyList<string>
}
catch (ApiException<SyncDataPostSearchSyncedExternalId8F2C702DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SyncDataPostSearchSyncedExternalId8F2C702DRequest](src/Act/Requests/SyncData/SyncDataPostSearchSyncedExternalId8F2C702DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;string&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SyncDataPostSearchSyncedExternalId8F2C702DError](src/Act/Errors/SyncDataPostSearchSyncedExternalId8F2C702DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SystemApi

> Source: [SystemApi](src/Act/Api/SystemApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsDatabaseCurrency&gt;&gt; SystemGetMultilanguageCurrencies56F2B4Ed(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.SystemGetMultilanguageCurrencies56F2B4Ed();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsDatabaseCurrency>
}
catch (ApiException<SystemGetMultilanguageCurrencies56F2B4EdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsDatabaseCurrency](src/Act/Models/ActWebApiModelsDatabaseCurrency.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SystemGetMultilanguageCurrencies56F2B4EdError](src/Act/Errors/SystemGetMultilanguageCurrencies56F2B4EdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsDatabaseCurrency&gt; SystemGetMultilanguageCurrencyDeprecatedF1F71F04(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.SystemGetMultilanguageCurrencyDeprecatedF1F71F04();
    // TODO: Handle 'response' of type ActWebApiModelsDatabaseCurrency
}
catch (ApiException<SystemGetMultilanguageCurrencyDeprecatedF1F71F04Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsDatabaseCurrency](src/Act/Models/ActWebApiModelsDatabaseCurrency.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SystemGetMultilanguageCurrencyDeprecatedF1F71F04Error](src/Act/Errors/SystemGetMultilanguageCurrencyDeprecatedF1F71F04Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsDatabaseCurrency&gt; SystemGetMultilanguageCurrency403C990D(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.SystemGetMultilanguageCurrency403C990D();
    // TODO: Handle 'response' of type ActWebApiModelsDatabaseCurrency
}
catch (ApiException<SystemGetMultilanguageCurrency403C990DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsDatabaseCurrency](src/Act/Models/ActWebApiModelsDatabaseCurrency.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SystemGetMultilanguageCurrency403C990DError](src/Act/Errors/SystemGetMultilanguageCurrency403C990DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUtilitiesLicenseInfo&gt; SystemGetSerialNumberD9Ef7725(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.SystemGetSerialNumberD9Ef7725();
    // TODO: Handle 'response' of type ActWebApiModelsUtilitiesLicenseInfo
}
catch (ApiException<SystemGetSerialNumberD9Ef7725Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUtilitiesLicenseInfo](src/Act/Models/ActWebApiModelsUtilitiesLicenseInfo.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SystemGetSerialNumberD9Ef7725Error](src/Act/Errors/SystemGetSerialNumberD9Ef7725Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUtilitiesSystemInfo&gt; SystemGetVersion2833248C(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.SystemApi.SystemGetVersion2833248C();
    // TODO: Handle 'response' of type ActWebApiModelsUtilitiesSystemInfo
}
catch (ApiException<SystemGetVersion2833248CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUtilitiesSystemInfo](src/Act/Models/ActWebApiModelsUtilitiesSystemInfo.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[SystemGetVersion2833248CError](src/Act/Errors/SystemGetVersion2833248CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TaskTypes

> Source: [TaskTypes](src/Act/Api/TaskTypes.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TaskTypesDeleteAa10E002(TaskTypesDeleteAa10E002Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TaskTypes.TaskTypesDeleteAa10E002(new TaskTypesDeleteAa10E002Request { Id = 1 });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TaskTypesDeleteAa10E002Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TaskTypesDeleteAa10E002Request](src/Act/Requests/TaskTypes/TaskTypesDeleteAa10E002Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TaskTypesDeleteAa10E002Error](src/Act/Errors/TaskTypesDeleteAa10E002Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsTaskTypesTaskType&gt; TaskTypesGetById82B0E217(TaskTypesGetById82B0E217Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TaskTypes.TaskTypesGetById82B0E217(new TaskTypesGetById82B0E217Request { Id = 1 });
    // TODO: Handle 'response' of type ActWebApiModelsTaskTypesTaskType
}
catch (ApiException<TaskTypesGetById82B0E217Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TaskTypesGetById82B0E217Request](src/Act/Requests/TaskTypes/TaskTypesGetById82B0E217Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsTaskTypesTaskType](src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TaskTypesGetById82B0E217Error](src/Act/Errors/TaskTypesGetById82B0E217Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsMetaDataPicklistsDropDownPickListItem&gt;&gt; TaskTypesGetRegardingDropdownList9668D3E9(TaskTypesGetRegardingDropdownList9668D3E9Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TaskTypes.TaskTypesGetRegardingDropdownList9668D3E9(
        new TaskTypesGetRegardingDropdownList9668D3E9Request { TaskTypeId = 1 });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>
}
catch (ApiException<TaskTypesGetRegardingDropdownList9668D3E9Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TaskTypesGetRegardingDropdownList9668D3E9Request](src/Act/Requests/TaskTypes/TaskTypesGetRegardingDropdownList9668D3E9Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsMetaDataPicklistsDropDownPickListItem](src/Act/Models/ActWebApiModelsMetaDataPicklistsDropDownPickListItem.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TaskTypesGetRegardingDropdownList9668D3E9Error](src/Act/Errors/TaskTypesGetRegardingDropdownList9668D3E9Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsTaskTypesTaskType&gt;&gt; TaskTypesGetCa70Dd31(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TaskTypes.TaskTypesGetCa70Dd31();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsTaskTypesTaskType>
}
catch (ApiException<TaskTypesGetCa70Dd31Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsTaskTypesTaskType](src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TaskTypesGetCa70Dd31Error](src/Act/Errors/TaskTypesGetCa70Dd31Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsTaskTypesTaskType&gt;&gt; TaskTypesPatchUpdateBatchOfActivityTasksDe61Ffcd(TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TaskTypes.TaskTypesPatchUpdateBatchOfActivityTasksDe61Ffcd(
        new TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdRequest
        {
            Body = [new ActWebApiModelsTaskTypesTaskType()],
        });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsTaskTypesTaskType>
}
catch (ApiException<TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdRequest](src/Act/Requests/TaskTypes/TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsTaskTypesTaskType](src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdError](src/Act/Errors/TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsTaskTypesTaskType&gt; TaskTypesPatchC3E0417B(TaskTypesPatchC3E0417BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TaskTypes.TaskTypesPatchC3E0417B(new TaskTypesPatchC3E0417BRequest { IdTemplate = 1 });
    // TODO: Handle 'response' of type ActWebApiModelsTaskTypesTaskType
}
catch (ApiException<TaskTypesPatchC3E0417BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TaskTypesPatchC3E0417BRequest](src/Act/Requests/TaskTypes/TaskTypesPatchC3E0417BRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsTaskTypesTaskType](src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TaskTypesPatchC3E0417BError](src/Act/Errors/TaskTypesPatchC3E0417BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsTaskTypesTaskType&gt; TaskTypesPost49D8Fca6(TaskTypesPost49D8Fca6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TaskTypes.TaskTypesPost49D8Fca6(new TaskTypesPost49D8Fca6Request());
    // TODO: Handle 'response' of type ActWebApiModelsTaskTypesTaskType
}
catch (ApiException<TaskTypesPost49D8Fca6Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TaskTypesPost49D8Fca6Request](src/Act/Requests/TaskTypes/TaskTypesPost49D8Fca6Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsTaskTypesTaskType](src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TaskTypesPost49D8Fca6Error](src/Act/Errors/TaskTypesPost49D8Fca6Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsTaskTypesTaskType&gt; TaskTypesPut85Cd258C(TaskTypesPut85Cd258CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.TaskTypes.TaskTypesPut85Cd258C(new TaskTypesPut85Cd258CRequest { IdTemplate = 1 });
    // TODO: Handle 'response' of type ActWebApiModelsTaskTypesTaskType
}
catch (ApiException<TaskTypesPut85Cd258CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TaskTypesPut85Cd258CRequest](src/Act/Requests/TaskTypes/TaskTypesPut85Cd258CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsTaskTypesTaskType](src/Act/Models/ActWebApiModelsTaskTypesTaskType.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TaskTypesPut85Cd258CError](src/Act/Errors/TaskTypesPut85Cd258CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tasks

> Source: [Tasks](src/Act/Api/Tasks.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksDeleteAssociatedTasksFromContactB922C336(TasksDeleteAssociatedTasksFromContactB922C336Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksDeleteAssociatedTasksFromContactB922C336(
        new TasksDeleteAssociatedTasksFromContactB922C336Request
        {
            ContactId = "some example string",
            TaskId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksDeleteAssociatedTasksFromContactB922C336Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksDeleteAssociatedTasksFromContactB922C336Request](src/Act/Requests/Tasks/TasksDeleteAssociatedTasksFromContactB922C336Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksDeleteAssociatedTasksFromContactB922C336Error](src/Act/Errors/TasksDeleteAssociatedTasksFromContactB922C336Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksDeleteClearTask3Dc85A04(TasksDeleteClearTask3Dc85A04Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksDeleteClearTask3Dc85A04(new TasksDeleteClearTask3Dc85A04Request
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksDeleteClearTask3Dc85A04Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksDeleteClearTask3Dc85A04Request](src/Act/Requests/Tasks/TasksDeleteClearTask3Dc85A04Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksDeleteClearTask3Dc85A04Error](src/Act/Errors/TasksDeleteClearTask3Dc85A04Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksDeleteClearTaskE382B558(TasksDeleteClearTaskE382B558Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksDeleteClearTaskE382B558(new TasksDeleteClearTaskE382B558Request());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksDeleteClearTaskE382B558Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksDeleteClearTaskE382B558Request](src/Act/Requests/Tasks/TasksDeleteClearTaskE382B558Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksDeleteClearTaskE382B558Error](src/Act/Errors/TasksDeleteClearTaskE382B558Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksDeleteRecurringTasks82Deae6F(TasksDeleteRecurringTasks82Deae6FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This will not remove activities that were part of the series and were rescheduled.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksDeleteRecurringTasks82Deae6F(new TasksDeleteRecurringTasks82Deae6FRequest
    {
        RecurringId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksDeleteRecurringTasks82Deae6FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksDeleteRecurringTasks82Deae6FRequest](src/Act/Requests/Tasks/TasksDeleteRecurringTasks82Deae6FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksDeleteRecurringTasks82Deae6FError](src/Act/Errors/TasksDeleteRecurringTasks82Deae6FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksDeleteTask79C0B39F(TasksDeleteTask79C0B39FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksDeleteTask79C0B39F(new TasksDeleteTask79C0B39FRequest
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksDeleteTask79C0B39FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksDeleteTask79C0B39FRequest](src/Act/Requests/Tasks/TasksDeleteTask79C0B39FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksDeleteTask79C0B39FError](src/Act/Errors/TasksDeleteTask79C0B39FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksDeleteTasks1Fef77B8(TasksDeleteTasks1Fef77B8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksDeleteTasks1Fef77B8(new TasksDeleteTasks1Fef77B8Request());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksDeleteTasks1Fef77B8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksDeleteTasks1Fef77B8Request](src/Act/Requests/Tasks/TasksDeleteTasks1Fef77B8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksDeleteTasks1Fef77B8Error](src/Act/Errors/TasksDeleteTasks1Fef77B8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesActivityOccurrence&gt;&gt; TasksGetAssociatedTasksFromCompanyEb48D54F(TasksGetAssociatedTasksFromCompanyEb48D54FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetAssociatedTasksFromCompanyEb48D54F(
        new TasksGetAssociatedTasksFromCompanyEb48D54FRequest { CompanyId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>
}
catch (ApiException<TasksGetAssociatedTasksFromCompanyEb48D54FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksGetAssociatedTasksFromCompanyEb48D54FRequest](src/Act/Requests/Tasks/TasksGetAssociatedTasksFromCompanyEb48D54FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetAssociatedTasksFromCompanyEb48D54FError](src/Act/Errors/TasksGetAssociatedTasksFromCompanyEb48D54FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesActivityOccurrence&gt;&gt; TasksGetAssociatedTasksFromContact416Bb7A5(TasksGetAssociatedTasksFromContact416Bb7A5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetAssociatedTasksFromContact416Bb7A5(
        new TasksGetAssociatedTasksFromContact416Bb7A5Request { ContactId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>
}
catch (ApiException<TasksGetAssociatedTasksFromContact416Bb7A5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksGetAssociatedTasksFromContact416Bb7A5Request](src/Act/Requests/Tasks/TasksGetAssociatedTasksFromContact416Bb7A5Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetAssociatedTasksFromContact416Bb7A5Error](src/Act/Errors/TasksGetAssociatedTasksFromContact416Bb7A5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesActivityOccurrence&gt;&gt; TasksGetAssociatedTasksFromGroupDcedde6D(TasksGetAssociatedTasksFromGroupDcedde6DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetAssociatedTasksFromGroupDcedde6D(
        new TasksGetAssociatedTasksFromGroupDcedde6DRequest { GroupId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>
}
catch (ApiException<TasksGetAssociatedTasksFromGroupDcedde6DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksGetAssociatedTasksFromGroupDcedde6DRequest](src/Act/Requests/Tasks/TasksGetAssociatedTasksFromGroupDcedde6DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetAssociatedTasksFromGroupDcedde6DError](src/Act/Errors/TasksGetAssociatedTasksFromGroupDcedde6DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesActivityOccurrence&gt;&gt; TasksGetAssociatedTasksFromOpportunityA2697D87(TasksGetAssociatedTasksFromOpportunityA2697D87Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetAssociatedTasksFromOpportunityA2697D87(
        new TasksGetAssociatedTasksFromOpportunityA2697D87Request { OpportunityId = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>
}
catch (ApiException<TasksGetAssociatedTasksFromOpportunityA2697D87Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksGetAssociatedTasksFromOpportunityA2697D87Request](src/Act/Requests/Tasks/TasksGetAssociatedTasksFromOpportunityA2697D87Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetAssociatedTasksFromOpportunityA2697D87Error](src/Act/Errors/TasksGetAssociatedTasksFromOpportunityA2697D87Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesActivitySeries&gt;&gt; TasksGetRecurringTasks662Bb41B(TasksGetRecurringTasks662Bb41BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetRecurringTasks662Bb41B(new TasksGetRecurringTasks662Bb41BRequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesActivitySeries>
}
catch (ApiException<TasksGetRecurringTasks662Bb41BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksGetRecurringTasks662Bb41BRequest](src/Act/Requests/Tasks/TasksGetRecurringTasks662Bb41BRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesActivitySeries](src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetRecurringTasks662Bb41BError](src/Act/Errors/TasksGetRecurringTasks662Bb41BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivitySeries&gt; TasksGetRecurringTasks6D8Fb44E(TasksGetRecurringTasks6D8Fb44ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetRecurringTasks6D8Fb44E(new TasksGetRecurringTasks6D8Fb44ERequest
    {
        RecurringId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivitySeries
}
catch (ApiException<TasksGetRecurringTasks6D8Fb44EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksGetRecurringTasks6D8Fb44ERequest](src/Act/Requests/Tasks/TasksGetRecurringTasks6D8Fb44ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivitySeries](src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetRecurringTasks6D8Fb44EError](src/Act/Errors/TasksGetRecurringTasks6D8Fb44EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesAlarmedActivityChanges&gt; TasksGetTaskAlarmUpdates31784C81(TasksGetTaskAlarmUpdates31784C81Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetTaskAlarmUpdates31784C81(new TasksGetTaskAlarmUpdates31784C81Request
    {
        ActivityIds = ["some example string"],
    });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesAlarmedActivityChanges
}
catch (ApiException<TasksGetTaskAlarmUpdates31784C81Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksGetTaskAlarmUpdates31784C81Request](src/Act/Requests/Tasks/TasksGetTaskAlarmUpdates31784C81Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesAlarmedActivityChanges](src/Act/Models/ActWebApiModelsActivitiesAlarmedActivityChanges.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetTaskAlarmUpdates31784C81Error](src/Act/Errors/TasksGetTaskAlarmUpdates31784C81Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesAlarmedActivity&gt;&gt; TasksGetTaskAlarmsE7125A25(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetTaskAlarmsE7125A25();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesAlarmedActivity>
}
catch (ApiException<TasksGetTaskAlarmsE7125A25Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesAlarmedActivity](src/Act/Models/ActWebApiModelsActivitiesAlarmedActivity.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetTaskAlarmsE7125A25Error](src/Act/Errors/TasksGetTaskAlarmsE7125A25Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivityPriority&gt; TasksGetTaskPriorities7082F9Ff(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetTaskPriorities7082F9Ff();
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivityPriority
}
catch (ApiException<TasksGetTaskPriorities7082F9FfError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivityPriority](src/Act/Models/ActWebApiModelsActivitiesActivityPriority.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetTaskPriorities7082F9FfError](src/Act/Errors/TasksGetTaskPriorities7082F9FfError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesActivityOccurrence&gt;&gt; TasksGetTasks82532732(TasksGetTasks82532732Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetTasks82532732(new TasksGetTasks82532732Request());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>
}
catch (ApiException<TasksGetTasks82532732Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksGetTasks82532732Request](src/Act/Requests/Tasks/TasksGetTasks82532732Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetTasks82532732Error](src/Act/Errors/TasksGetTasks82532732Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesActivityOccurrence&gt;&gt; TasksGetTasks95690A14(TasksGetTasks95690A14Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetTasks95690A14(new TasksGetTasks95690A14Request
    {
        TaskIds = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>
}
catch (ApiException<TasksGetTasks95690A14Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksGetTasks95690A14Request](src/Act/Requests/Tasks/TasksGetTasks95690A14Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetTasks95690A14Error](src/Act/Errors/TasksGetTasks95690A14Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivityOccurrence&gt; TasksGetTasksA7Ae9362(TasksGetTasksA7Ae9362Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksGetTasksA7Ae9362(new TasksGetTasksA7Ae9362Request
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivityOccurrence
}
catch (ApiException<TasksGetTasksA7Ae9362Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksGetTasksA7Ae9362Request](src/Act/Requests/Tasks/TasksGetTasksA7Ae9362Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksGetTasksA7Ae9362Error](src/Act/Errors/TasksGetTasksA7Ae9362Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivitySeries&gt; TasksPatchRecurringTasksAe95Dd6C(TasksPatchRecurringTasksAe95Dd6CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPatchRecurringTasksAe95Dd6C(new TasksPatchRecurringTasksAe95Dd6CRequest
    {
        RecurringId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivitySeries
}
catch (ApiException<TasksPatchRecurringTasksAe95Dd6CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPatchRecurringTasksAe95Dd6CRequest](src/Act/Requests/Tasks/TasksPatchRecurringTasksAe95Dd6CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivitySeries](src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPatchRecurringTasksAe95Dd6CError](src/Act/Errors/TasksPatchRecurringTasksAe95Dd6CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivityOccurrence&gt; TasksPatchTasks419Eca90(TasksPatchTasks419Eca90Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPatchTasks419Eca90(new TasksPatchTasks419Eca90Request
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivityOccurrence
}
catch (ApiException<TasksPatchTasks419Eca90Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPatchTasks419Eca90Request](src/Act/Requests/Tasks/TasksPatchTasks419Eca90Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPatchTasks419Eca90Error](src/Act/Errors/TasksPatchTasks419Eca90Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivitySeries&gt; TasksPostRecurringTask6D08C5A4(TasksPostRecurringTask6D08C5A4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPostRecurringTask6D08C5A4(new TasksPostRecurringTask6D08C5A4Request());
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivitySeries
}
catch (ApiException<TasksPostRecurringTask6D08C5A4Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPostRecurringTask6D08C5A4Request](src/Act/Requests/Tasks/TasksPostRecurringTask6D08C5A4Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivitySeries](src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPostRecurringTask6D08C5A4Error](src/Act/Errors/TasksPostRecurringTask6D08C5A4Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivityOccurrence&gt; TasksPostScheduledForActivity8C8B84E3(TasksPostScheduledForActivity8C8B84E3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPostScheduledForActivity8C8B84E3(
        new TasksPostScheduledForActivity8C8B84E3Request { UserId = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivityOccurrence
}
catch (ApiException<TasksPostScheduledForActivity8C8B84E3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPostScheduledForActivity8C8B84E3Request](src/Act/Requests/Tasks/TasksPostScheduledForActivity8C8B84E3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPostScheduledForActivity8C8B84E3Error](src/Act/Errors/TasksPostScheduledForActivity8C8B84E3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivityOccurrence&gt; TasksPostTasks87E31868(TasksPostTasks87E31868Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPostTasks87E31868(new TasksPostTasks87E31868Request());
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivityOccurrence
}
catch (ApiException<TasksPostTasks87E31868Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPostTasks87E31868Request](src/Act/Requests/Tasks/TasksPostTasks87E31868Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPostTasks87E31868Error](src/Act/Errors/TasksPostTasks87E31868Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivityOccurrence&gt; TasksPutAssociatedTasksFromContact70092312(TasksPutAssociatedTasksFromContact70092312Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutAssociatedTasksFromContact70092312(
        new TasksPutAssociatedTasksFromContact70092312Request
        {
            ContactId = "some example string",
            TaskId = "some example string",
        });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivityOccurrence
}
catch (ApiException<TasksPutAssociatedTasksFromContact70092312Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutAssociatedTasksFromContact70092312Request](src/Act/Requests/Tasks/TasksPutAssociatedTasksFromContact70092312Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutAssociatedTasksFromContact70092312Error](src/Act/Errors/TasksPutAssociatedTasksFromContact70092312Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksPutClearAllTaskAlarmsBfab9D20(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutClearAllTaskAlarmsBfab9D20();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksPutClearAllTaskAlarmsBfab9D20Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutClearAllTaskAlarmsBfab9D20Error](src/Act/Errors/TasksPutClearAllTaskAlarmsBfab9D20Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksPutClearTaskAlarmsMulti6D1600Dd(TasksPutClearTaskAlarmsMulti6D1600DdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutClearTaskAlarmsMulti6D1600Dd(
        new TasksPutClearTaskAlarmsMulti6D1600DdRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksPutClearTaskAlarmsMulti6D1600DdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutClearTaskAlarmsMulti6D1600DdRequest](src/Act/Requests/Tasks/TasksPutClearTaskAlarmsMulti6D1600DdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutClearTaskAlarmsMulti6D1600DdError](src/Act/Errors/TasksPutClearTaskAlarmsMulti6D1600DdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesClearActivity&gt; TasksPutClearTaskAlarmsA1Bc070F(TasksPutClearTaskAlarmsA1Bc070FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutClearTaskAlarmsA1Bc070F(new TasksPutClearTaskAlarmsA1Bc070FRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesClearActivity
}
catch (ApiException<TasksPutClearTaskAlarmsA1Bc070FError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutClearTaskAlarmsA1Bc070FRequest](src/Act/Requests/Tasks/TasksPutClearTaskAlarmsA1Bc070FRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesClearActivity](src/Act/Models/ActWebApiModelsActivitiesClearActivity.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutClearTaskAlarmsA1Bc070FError](src/Act/Errors/TasksPutClearTaskAlarmsA1Bc070FError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesClearActivity&gt; TasksPutClearTask0212212A(TasksPutClearTask0212212ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutClearTask0212212A(new TasksPutClearTask0212212ARequest());
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesClearActivity
}
catch (ApiException<TasksPutClearTask0212212AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutClearTask0212212ARequest](src/Act/Requests/Tasks/TasksPutClearTask0212212ARequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesClearActivity](src/Act/Models/ActWebApiModelsActivitiesClearActivity.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutClearTask0212212AError](src/Act/Errors/TasksPutClearTask0212212AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesClearActivity&gt; TasksPutClearTask4Bc27298(TasksPutClearTask4Bc27298Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutClearTask4Bc27298(new TasksPutClearTask4Bc27298Request
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesClearActivity
}
catch (ApiException<TasksPutClearTask4Bc27298Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutClearTask4Bc27298Request](src/Act/Requests/Tasks/TasksPutClearTask4Bc27298Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesClearActivity](src/Act/Models/ActWebApiModelsActivitiesClearActivity.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutClearTask4Bc27298Error](src/Act/Errors/TasksPutClearTask4Bc27298Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesActivityOccurrence&gt;&gt; TasksPutDuplicateTasks207483Be(TasksPutDuplicateTasks207483BeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutDuplicateTasks207483Be(new TasksPutDuplicateTasks207483BeRequest());
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>
}
catch (ApiException<TasksPutDuplicateTasks207483BeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutDuplicateTasks207483BeRequest](src/Act/Requests/Tasks/TasksPutDuplicateTasks207483BeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutDuplicateTasks207483BeError](src/Act/Errors/TasksPutDuplicateTasks207483BeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsActivitiesActivityOccurrence&gt;&gt; TasksPutDuplicateTasks315F2Fb1(TasksPutDuplicateTasks315F2Fb1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutDuplicateTasks315F2Fb1(new TasksPutDuplicateTasks315F2Fb1Request
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>
}
catch (ApiException<TasksPutDuplicateTasks315F2Fb1Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutDuplicateTasks315F2Fb1Request](src/Act/Requests/Tasks/TasksPutDuplicateTasks315F2Fb1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutDuplicateTasks315F2Fb1Error](src/Act/Errors/TasksPutDuplicateTasks315F2Fb1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksPutMarkAllTaskSnoozeAlarmsRead25Db106B(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutMarkAllTaskSnoozeAlarmsRead25Db106B();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksPutMarkAllTaskSnoozeAlarmsRead25Db106BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutMarkAllTaskSnoozeAlarmsRead25Db106BError](src/Act/Errors/TasksPutMarkAllTaskSnoozeAlarmsRead25Db106BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86(TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86(
        new TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Request());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Request](src/Act/Requests/Tasks/TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Error](src/Act/Errors/TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivitySeries&gt; TasksPutRecurringTask0777Aa11(TasksPutRecurringTask0777Aa11Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutRecurringTask0777Aa11(new TasksPutRecurringTask0777Aa11Request
    {
        RecurringId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivitySeries
}
catch (ApiException<TasksPutRecurringTask0777Aa11Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutRecurringTask0777Aa11Request](src/Act/Requests/Tasks/TasksPutRecurringTask0777Aa11Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivitySeries](src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutRecurringTask0777Aa11Error](src/Act/Errors/TasksPutRecurringTask0777Aa11Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksPutScheduledForActivity625Fbbdc(TasksPutScheduledForActivity625FbbdcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutScheduledForActivity625Fbbdc(
        new TasksPutScheduledForActivity625FbbdcRequest
        {
            TaskId = "some example string",
            UserId = "some example string",
        });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksPutScheduledForActivity625FbbdcError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutScheduledForActivity625FbbdcRequest](src/Act/Requests/Tasks/TasksPutScheduledForActivity625FbbdcRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutScheduledForActivity625FbbdcError](src/Act/Errors/TasksPutScheduledForActivity625FbbdcError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TasksPutSnoozeTaskAlarms0Badf053(TasksPutSnoozeTaskAlarms0Badf053Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutSnoozeTaskAlarms0Badf053(new TasksPutSnoozeTaskAlarms0Badf053Request());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TasksPutSnoozeTaskAlarms0Badf053Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutSnoozeTaskAlarms0Badf053Request](src/Act/Requests/Tasks/TasksPutSnoozeTaskAlarms0Badf053Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutSnoozeTaskAlarms0Badf053Error](src/Act/Errors/TasksPutSnoozeTaskAlarms0Badf053Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsActivitiesActivityOccurrence&gt; TasksPutTasksF1B2C288(TasksPutTasksF1B2C288Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tasks.TasksPutTasksF1B2C288(new TasksPutTasksF1B2C288Request
    {
        TaskId = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsActivitiesActivityOccurrence
}
catch (ApiException<TasksPutTasksF1B2C288Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TasksPutTasksF1B2C288Request](src/Act/Requests/Tasks/TasksPutTasksF1B2C288Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsActivitiesActivityOccurrence](src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TasksPutTasksF1B2C288Error](src/Act/Errors/TasksPutTasksF1B2C288Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Teams

> Source: [Teams](src/Act/Api/Teams.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TeamsDelete271736Ca(TeamsDelete271736CaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.TeamsDelete271736Ca(new TeamsDelete271736CaRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TeamsDelete271736CaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TeamsDelete271736CaRequest](src/Act/Requests/Teams/TeamsDelete271736CaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TeamsDelete271736CaError](src/Act/Errors/TeamsDelete271736CaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsUsersUserInfo&gt;&gt; TeamsGetTeamRoster7201F6F3(TeamsGetTeamRoster7201F6F3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.TeamsGetTeamRoster7201F6F3(new TeamsGetTeamRoster7201F6F3Request
    {
        TeamNameOrId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsUsersUserInfo>
}
catch (ApiException<TeamsGetTeamRoster7201F6F3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TeamsGetTeamRoster7201F6F3Request](src/Act/Requests/Teams/TeamsGetTeamRoster7201F6F3Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsUsersUserInfo](src/Act/Models/ActWebApiModelsUsersUserInfo.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TeamsGetTeamRoster7201F6F3Error](src/Act/Errors/TeamsGetTeamRoster7201F6F3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsTeamsTeam&gt; TeamsGet0D2F7Cc7(TeamsGet0D2F7Cc7Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.TeamsGet0D2F7Cc7(new TeamsGet0D2F7Cc7Request { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsTeamsTeam
}
catch (ApiException<TeamsGet0D2F7Cc7Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TeamsGet0D2F7Cc7Request](src/Act/Requests/Teams/TeamsGet0D2F7Cc7Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsTeamsTeam](src/Act/Models/ActWebApiModelsTeamsTeam.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TeamsGet0D2F7Cc7Error](src/Act/Errors/TeamsGet0D2F7Cc7Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsTeamsTeam&gt;&gt; TeamsGet97F70E6A(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.TeamsGet97F70E6A();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsTeamsTeam>
}
catch (ApiException<TeamsGet97F70E6AError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsTeamsTeam](src/Act/Models/ActWebApiModelsTeamsTeam.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TeamsGet97F70E6AError](src/Act/Errors/TeamsGet97F70E6AError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsTeamsTeam&gt; TeamsPatch90233207(TeamsPatch90233207Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.TeamsPatch90233207(new TeamsPatch90233207Request
    {
        IdTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsTeamsTeam
}
catch (ApiException<TeamsPatch90233207Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TeamsPatch90233207Request](src/Act/Requests/Teams/TeamsPatch90233207Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsTeamsTeam](src/Act/Models/ActWebApiModelsTeamsTeam.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TeamsPatch90233207Error](src/Act/Errors/TeamsPatch90233207Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsTeamsTeam&gt; TeamsPost80B0D373(TeamsPost80B0D373Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.TeamsPost80B0D373(new TeamsPost80B0D373Request());
    // TODO: Handle 'response' of type ActWebApiModelsTeamsTeam
}
catch (ApiException<TeamsPost80B0D373Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TeamsPost80B0D373Request](src/Act/Requests/Teams/TeamsPost80B0D373Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsTeamsTeam](src/Act/Models/ActWebApiModelsTeamsTeam.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TeamsPost80B0D373Error](src/Act/Errors/TeamsPost80B0D373Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsTeamsTeam&gt; TeamsPutDe1E6972(TeamsPutDe1E6972Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Teams.TeamsPutDe1E6972(new TeamsPutDe1E6972Request
    {
        IdTemplate = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsTeamsTeam
}
catch (ApiException<TeamsPutDe1E6972Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TeamsPutDe1E6972Request](src/Act/Requests/Teams/TeamsPutDe1E6972Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsTeamsTeam](src/Act/Models/ActWebApiModelsTeamsTeam.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[TeamsPutDe1E6972Error](src/Act/Errors/TeamsPutDe1E6972Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Users

> Source: [Users](src/Act/Api/Users.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07(UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07(
        new UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Request { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Request](src/Act/Requests/Users/UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error](src/Act/Errors/UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UsersDeleteAndContact6643F4Aa(UsersDeleteAndContact6643F4AaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersDeleteAndContact6643F4Aa(new UsersDeleteAndContact6643F4AaRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UsersDeleteAndContact6643F4AaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersDeleteAndContact6643F4AaRequest](src/Act/Requests/Users/UsersDeleteAndContact6643F4AaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersDeleteAndContact6643F4AaError](src/Act/Errors/UsersDeleteAndContact6643F4AaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UsersDelete3C7F08Ed(UsersDelete3C7F08EdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersDelete3C7F08Ed(new UsersDelete3C7F08EdRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UsersDelete3C7F08EdError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersDelete3C7F08EdRequest](src/Act/Requests/Users/UsersDelete3C7F08EdRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersDelete3C7F08EdError](src/Act/Errors/UsersDelete3C7F08EdError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsUsersAccessor&gt;&gt; UsersGetAccessors17298Fe5(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersGetAccessors17298Fe5();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsUsersAccessor>
}
catch (ApiException<UsersGetAccessors17298Fe5Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsUsersAccessor](src/Act/Models/ActWebApiModelsUsersAccessor.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersGetAccessors17298Fe5Error](src/Act/Errors/UsersGetAccessors17298Fe5Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsConfigurationConfigurationDefinition&gt; UsersGetAnalyticConfigurationViewDefinitions3800Da22(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersGetAnalyticConfigurationViewDefinitions3800Da22();
    // TODO: Handle 'response' of type ActWebApiModelsConfigurationConfigurationDefinition
}
catch (ApiException<UsersGetAnalyticConfigurationViewDefinitions3800Da22Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsConfigurationConfigurationDefinition](src/Act/Models/ActWebApiModelsConfigurationConfigurationDefinition.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersGetAnalyticConfigurationViewDefinitions3800Da22Error](src/Act/Errors/UsersGetAnalyticConfigurationViewDefinitions3800Da22Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersPermission&gt; UsersGetAvailablePermissions784083Af(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersGetAvailablePermissions784083Af();
    // TODO: Handle 'response' of type ActWebApiModelsUsersPermission
}
catch (ApiException<UsersGetAvailablePermissions784083AfError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersPermission](src/Act/Models/ActWebApiModelsUsersPermission.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersGetAvailablePermissions784083AfError](src/Act/Errors/UsersGetAvailablePermissions784083AfError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersOpportunityPipelineViewSettings&gt; UsersGetOpportunityPipelineViewSettingsC69F11A7(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersGetOpportunityPipelineViewSettingsC69F11A7();
    // TODO: Handle 'response' of type ActWebApiModelsUsersOpportunityPipelineViewSettings
}
catch (ApiException<UsersGetOpportunityPipelineViewSettingsC69F11A7Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersOpportunityPipelineViewSettings](src/Act/Models/ActWebApiModelsUsersOpportunityPipelineViewSettings.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersGetOpportunityPipelineViewSettingsC69F11A7Error](src/Act/Errors/UsersGetOpportunityPipelineViewSettingsC69F11A7Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersFeature&gt; UsersGetPermissionsB71A17B9(UsersGetPermissionsB71A17B9Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersGetPermissionsB71A17B9(new UsersGetPermissionsB71A17B9Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsUsersFeature
}
catch (ApiException<UsersGetPermissionsB71A17B9Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersGetPermissionsB71A17B9Request](src/Act/Requests/Users/UsersGetPermissionsB71A17B9Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersFeature](src/Act/Models/ActWebApiModelsUsersFeature.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersGetPermissionsB71A17B9Error](src/Act/Errors/UsersGetPermissionsB71A17B9Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsUsersFeature&gt;&gt; UsersGetPermissionsBb6D4D6B(UsersGetPermissionsBb6D4D6BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersGetPermissionsBb6D4D6B(new UsersGetPermissionsBb6D4D6BRequest
    {
        UserId = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsUsersFeature>
}
catch (ApiException<UsersGetPermissionsBb6D4D6BError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersGetPermissionsBb6D4D6BRequest](src/Act/Requests/Users/UsersGetPermissionsBb6D4D6BRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsUsersFeature](src/Act/Models/ActWebApiModelsUsersFeature.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersGetPermissionsBb6D4D6BError](src/Act/Errors/UsersGetPermissionsBb6D4D6BError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsUsersFeature&gt;&gt; UsersGetPermissionsDd385B36(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersGetPermissionsDd385B36();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsUsersFeature>
}
catch (ApiException<UsersGetPermissionsDd385B36Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsUsersFeature](src/Act/Models/ActWebApiModelsUsersFeature.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersGetPermissionsDd385B36Error](src/Act/Errors/UsersGetPermissionsDd385B36Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersFeature&gt; UsersGetPermissionsFae9Ef9C(UsersGetPermissionsFae9Ef9CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersGetPermissionsFae9Ef9C(new UsersGetPermissionsFae9Ef9CRequest
    {
        UserId = "some example string",
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsUsersFeature
}
catch (ApiException<UsersGetPermissionsFae9Ef9CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersGetPermissionsFae9Ef9CRequest](src/Act/Requests/Users/UsersGetPermissionsFae9Ef9CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersFeature](src/Act/Models/ActWebApiModelsUsersFeature.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersGetPermissionsFae9Ef9CError](src/Act/Errors/UsersGetPermissionsFae9Ef9CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersUserInfo&gt; UsersGet8564C547(UsersGet8564C547Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersGet8564C547(new UsersGet8564C547Request { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsUsersUserInfo
}
catch (ApiException<UsersGet8564C547Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersGet8564C547Request](src/Act/Requests/Users/UsersGet8564C547Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersUserInfo](src/Act/Models/ActWebApiModelsUsersUserInfo.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersGet8564C547Error](src/Act/Errors/UsersGet8564C547Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsUsersUserInfo&gt;&gt; UsersGetBf8Bffda(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersGetBf8Bffda();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsUsersUserInfo>
}
catch (ApiException<UsersGetBf8BffdaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsUsersUserInfo](src/Act/Models/ActWebApiModelsUsersUserInfo.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersGetBf8BffdaError](src/Act/Errors/UsersGetBf8BffdaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersUserInfo&gt; UsersPost0F04839D(UsersPost0F04839DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersPost0F04839D(new UsersPost0F04839DRequest());
    // TODO: Handle 'response' of type ActWebApiModelsUsersUserInfo
}
catch (ApiException<UsersPost0F04839DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersPost0F04839DRequest](src/Act/Requests/Users/UsersPost0F04839DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersUserInfo](src/Act/Models/ActWebApiModelsUsersUserInfo.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersPost0F04839DError](src/Act/Errors/UsersPost0F04839DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsUsersUserInfo&gt; UsersPost3Cf6457E(UsersPost3Cf6457ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersPost3Cf6457E(new UsersPost3Cf6457ERequest { Id = "some example string" });
    // TODO: Handle 'response' of type ActWebApiModelsUsersUserInfo
}
catch (ApiException<UsersPost3Cf6457EError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersPost3Cf6457ERequest](src/Act/Requests/Users/UsersPost3Cf6457ERequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsUsersUserInfo](src/Act/Models/ActWebApiModelsUsersUserInfo.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersPost3Cf6457EError](src/Act/Errors/UsersPost3Cf6457EError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UsersPutAnalyticConfigurationViewDefinitions676A59Fa(UsersPutAnalyticConfigurationViewDefinitions676A59FaRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersPutAnalyticConfigurationViewDefinitions676A59Fa(
        new UsersPutAnalyticConfigurationViewDefinitions676A59FaRequest { Id = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UsersPutAnalyticConfigurationViewDefinitions676A59FaError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersPutAnalyticConfigurationViewDefinitions676A59FaRequest](src/Act/Requests/Users/UsersPutAnalyticConfigurationViewDefinitions676A59FaRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersPutAnalyticConfigurationViewDefinitions676A59FaError](src/Act/Errors/UsersPutAnalyticConfigurationViewDefinitions676A59FaError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UsersPutOpportunityPipelineViewSettingsCb26E079(UsersPutOpportunityPipelineViewSettingsCb26E079Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Users.UsersPutOpportunityPipelineViewSettingsCb26E079(
        new UsersPutOpportunityPipelineViewSettingsCb26E079Request { UserIdTemplate = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UsersPutOpportunityPipelineViewSettingsCb26E079Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UsersPutOpportunityPipelineViewSettingsCb26E079Request](src/Act/Requests/Users/UsersPutOpportunityPipelineViewSettingsCb26E079Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[UsersPutOpportunityPipelineViewSettingsCb26E079Error](src/Act/Errors/UsersPutOpportunityPipelineViewSettingsCb26E079Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## WebhooksApi

> Source: [WebhooksApi](src/Act/Api/WebhooksApi.cs)

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; WebhooksContinue511537A0(WebhooksContinue511537A0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.WebhooksContinue511537A0(new WebhooksContinue511537A0Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<WebhooksContinue511537A0Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WebhooksContinue511537A0Request](src/Act/Requests/WebhooksApi/WebhooksContinue511537A0Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[WebhooksContinue511537A0Error](src/Act/Errors/WebhooksContinue511537A0Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; WebhooksDelete649F8293(WebhooksDelete649F8293Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.WebhooksDelete649F8293(new WebhooksDelete649F8293Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<WebhooksDelete649F8293Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WebhooksDelete649F8293Request](src/Act/Requests/WebhooksApi/WebhooksDelete649F8293Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[WebhooksDelete649F8293Error](src/Act/Errors/WebhooksDelete649F8293Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyList&lt;ActWebApiModelsWebHooksRegistrationViewModel&gt;&gt; WebhooksGet3F017Bc6(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.WebhooksGet3F017Bc6();
    // TODO: Handle 'response' of type IReadOnlyList<ActWebApiModelsWebHooksRegistrationViewModel>
}
catch (ApiException<WebhooksGet3F017Bc6Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyList&lt;[ActWebApiModelsWebHooksRegistrationViewModel](src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs)&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[WebhooksGet3F017Bc6Error](src/Act/Errors/WebhooksGet3F017Bc6Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsWebHooksRegistrationViewModel&gt; WebhooksGet8857Fc56(WebhooksGet8857Fc56Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.WebhooksGet8857Fc56(new WebhooksGet8857Fc56Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsWebHooksRegistrationViewModel
}
catch (ApiException<WebhooksGet8857Fc56Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WebhooksGet8857Fc56Request](src/Act/Requests/WebhooksApi/WebhooksGet8857Fc56Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsWebHooksRegistrationViewModel](src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[WebhooksGet8857Fc56Error](src/Act/Errors/WebhooksGet8857Fc56Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsWebHooksRegistrationViewModel&gt; WebhooksPatchB8C243E8(WebhooksPatchB8C243E8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.WebhooksPatchB8C243E8(new WebhooksPatchB8C243E8Request
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsWebHooksRegistrationViewModel
}
catch (ApiException<WebhooksPatchB8C243E8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WebhooksPatchB8C243E8Request](src/Act/Requests/WebhooksApi/WebhooksPatchB8C243E8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsWebHooksRegistrationViewModel](src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[WebhooksPatchB8C243E8Error](src/Act/Errors/WebhooksPatchB8C243E8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsWebHooksRegistrationViewModel&gt; WebhooksPostEe3Ccfa8(WebhooksPostEe3Ccfa8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.WebhooksPostEe3Ccfa8(new WebhooksPostEe3Ccfa8Request());
    // TODO: Handle 'response' of type ActWebApiModelsWebHooksRegistrationViewModel
}
catch (ApiException<WebhooksPostEe3Ccfa8Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WebhooksPostEe3Ccfa8Request](src/Act/Requests/WebhooksApi/WebhooksPostEe3Ccfa8Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsWebHooksRegistrationViewModel](src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[WebhooksPostEe3Ccfa8Error](src/Act/Errors/WebhooksPostEe3Ccfa8Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsWebHooksRegistrationViewModel&gt; WebhooksPutTokenResetC1A718D3(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.WebhooksPutTokenResetC1A718D3();
    // TODO: Handle 'response' of type ActWebApiModelsWebHooksRegistrationViewModel
}
catch (ApiException<WebhooksPutTokenResetC1A718D3Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsWebHooksRegistrationViewModel](src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[WebhooksPutTokenResetC1A718D3Error](src/Act/Errors/WebhooksPutTokenResetC1A718D3Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ActWebApiModelsWebHooksRegistrationViewModel&gt; WebhooksPut20B03A3C(WebhooksPut20B03A3CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.WebhooksPut20B03A3C(new WebhooksPut20B03A3CRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type ActWebApiModelsWebHooksRegistrationViewModel
}
catch (ApiException<WebhooksPut20B03A3CError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WebhooksPut20B03A3CRequest](src/Act/Requests/WebhooksApi/WebhooksPut20B03A3CRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ActWebApiModelsWebHooksRegistrationViewModel](src/Act/Models/ActWebApiModelsWebHooksRegistrationViewModel.cs)</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[WebhooksPut20B03A3CError](src/Act/Errors/WebhooksPut20B03A3CError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; WebhooksSuspendA12B132D(WebhooksSuspendA12B132DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.WebhooksApi.WebhooksSuspendA12B132D(new WebhooksSuspendA12B132DRequest
    {
        Id = "some example string",
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<WebhooksSuspendA12B132DError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WebhooksSuspendA12B132DRequest](src/Act/Requests/WebhooksApi/WebhooksSuspendA12B132DRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Act/Core/Exceptions/ApiException.cs)&lt;[WebhooksSuspendA12B132DError](src/Act/Errors/WebhooksSuspendA12B132DError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

