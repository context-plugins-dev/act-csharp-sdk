using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Act.Core;
using Act.Core.Authentication;
using Act.Core.Exceptions;
using Act.Core.Models;
using Act.Core.Request;
using Act.Core.Response;
using Act.Errors;
using Act.Models;
using Act.Requests.ActivitySeries;

namespace Act.Api;

public sealed class ActivitySeries
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal ActivitySeries(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an existing series activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ActivitySeriesDeleteDeprecatedFbe2FfcbError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This will not remove activities that were part of the series and were rescheduled.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> ActivitySeriesDeleteDeprecatedFbe2Ffcb(ActivitySeriesDeleteDeprecatedFbe2FfcbRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/ActivitySeries/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ActivitySeriesDeleteDeprecatedFbe2FfcbError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific series activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivitySeries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ActivitySeriesGetDeprecated1026Bb09Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivitySeries> ActivitySeriesGetDeprecated1026Bb09(ActivitySeriesGetDeprecated1026Bb09Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/ActivitySeries/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsActivitiesActivitySeries>(),
            ActivitySeriesGetDeprecated1026Bb09Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all series activities matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesActivitySeries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ActivitySeriesGetDeprecatedFe2F02D8Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesActivitySeries>> ActivitySeriesGetDeprecatedFe2F02D8(ActivitySeriesGetDeprecatedFe2F02D8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/ActivitySeries"),
            [],
            [new Param("format", request.Format), new Param("filterBy", request.FilterBy)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesActivitySeries>>(),
            ActivitySeriesGetDeprecatedFe2F02D8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an already existing series activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivitySeries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ActivitySeriesPatchDeprecated70F1Ee46Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivitySeries> ActivitySeriesPatchDeprecated70F1Ee46(ActivitySeriesPatchDeprecated70F1Ee46Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/ActivitySeries/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [new Param("format", request.Format)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("isCleared", request.IsCleared),
                new Param("isAlarmCleared", request.IsAlarmCleared),
                new Param("isAlarmed", request.IsAlarmed),
                new Param("leadMinutes", request.LeadMinutes),
                new Param("alarmDue", request.AlarmDue),
                new Param("originalTime", request.OriginalTime),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("externalId", request.ExternalId),
                new Param("calendarUid", request.CalendarUid),
                new Param("duration", request.Duration),
                new Param("durationDisplay", request.DurationDisplay),
                new Param("location", request.Location),
                new Param("isTimeless", request.IsTimeless),
                new Param("isAllDay", request.IsAllDay),
                new Param("isPrivate", request.IsPrivate),
                new Param("isRecurring", request.IsRecurring),
                new Param("activityPriorityId", request.ActivityPriorityId),
                new Param("activityPriorityName", request.ActivityPriorityName),
                new Param("activityTypeId", request.ActivityTypeId),
                new Param("activityTypeName", request.ActivityTypeName),
                new Param("attachment", request.Attachment),
                new Param("bannerColor", request.BannerColor),
                new Param("details", request.Details),
                new Param("subject", request.Subject),
                new Param("recurSpec", request.RecurSpec),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("scheduledById", request.ScheduledById),
                new Param("scheduledBy", request.ScheduledBy),
                new Param("scheduledForId", request.ScheduledForId),
                new Param("scheduledFor", request.ScheduledFor),
                new Param("scheduledWithCompany", request.ScheduledWithCompany),
                new Param("scheduledWithEmail", request.ScheduledWithEmail),
                new Param("scheduledWithPhone", request.ScheduledWithPhone),
                new Param("scheduledWithPhoneExt", request.ScheduledWithPhoneExt),
                new Param("companies", request.Companies),
                new Param("contacts", request.Contacts),
                new Param("groups", request.Groups),
                new Param("opportunities", request.Opportunities)),
            JsonResponse.Create<ActWebApiModelsActivitiesActivitySeries>(),
            ActivitySeriesPatchDeprecated70F1Ee46Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new series activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivitySeries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ActivitySeriesPostDeprecated3028Aef2Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivitySeries> ActivitySeriesPostDeprecated3028Aef2(ActivitySeriesPostDeprecated3028Aef2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/ActivitySeries"),
            [],
            [new Param("format", request.Format)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("isCleared", request.IsCleared),
                new Param("isAlarmCleared", request.IsAlarmCleared),
                new Param("isAlarmed", request.IsAlarmed),
                new Param("leadMinutes", request.LeadMinutes),
                new Param("alarmDue", request.AlarmDue),
                new Param("originalTime", request.OriginalTime),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("externalId", request.ExternalId),
                new Param("calendarUid", request.CalendarUid),
                new Param("duration", request.Duration),
                new Param("durationDisplay", request.DurationDisplay),
                new Param("location", request.Location),
                new Param("isTimeless", request.IsTimeless),
                new Param("isAllDay", request.IsAllDay),
                new Param("isPrivate", request.IsPrivate),
                new Param("isRecurring", request.IsRecurring),
                new Param("activityPriorityId", request.ActivityPriorityId),
                new Param("activityPriorityName", request.ActivityPriorityName),
                new Param("activityTypeId", request.ActivityTypeId),
                new Param("activityTypeName", request.ActivityTypeName),
                new Param("attachment", request.Attachment),
                new Param("bannerColor", request.BannerColor),
                new Param("details", request.Details),
                new Param("subject", request.Subject),
                new Param("recurSpec", request.RecurSpec),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("scheduledById", request.ScheduledById),
                new Param("scheduledBy", request.ScheduledBy),
                new Param("scheduledForId", request.ScheduledForId),
                new Param("scheduledFor", request.ScheduledFor),
                new Param("scheduledWithCompany", request.ScheduledWithCompany),
                new Param("scheduledWithEmail", request.ScheduledWithEmail),
                new Param("scheduledWithPhone", request.ScheduledWithPhone),
                new Param("scheduledWithPhoneExt", request.ScheduledWithPhoneExt),
                new Param("companies", request.Companies),
                new Param("contacts", request.Contacts),
                new Param("groups", request.Groups),
                new Param("opportunities", request.Opportunities)),
            JsonResponse.Create<ActWebApiModelsActivitiesActivitySeries>(),
            ActivitySeriesPostDeprecated3028Aef2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing series activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivitySeries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ActivitySeriesPutDeprecatedCda0E3CcError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivitySeries> ActivitySeriesPutDeprecatedCda0E3Cc(ActivitySeriesPutDeprecatedCda0E3CcRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/ActivitySeries/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [new Param("format", request.Format)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("isCleared", request.IsCleared),
                new Param("isAlarmCleared", request.IsAlarmCleared),
                new Param("isAlarmed", request.IsAlarmed),
                new Param("leadMinutes", request.LeadMinutes),
                new Param("alarmDue", request.AlarmDue),
                new Param("originalTime", request.OriginalTime),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("externalId", request.ExternalId),
                new Param("calendarUid", request.CalendarUid),
                new Param("duration", request.Duration),
                new Param("durationDisplay", request.DurationDisplay),
                new Param("location", request.Location),
                new Param("isTimeless", request.IsTimeless),
                new Param("isAllDay", request.IsAllDay),
                new Param("isPrivate", request.IsPrivate),
                new Param("isRecurring", request.IsRecurring),
                new Param("activityPriorityId", request.ActivityPriorityId),
                new Param("activityPriorityName", request.ActivityPriorityName),
                new Param("activityTypeId", request.ActivityTypeId),
                new Param("activityTypeName", request.ActivityTypeName),
                new Param("attachment", request.Attachment),
                new Param("bannerColor", request.BannerColor),
                new Param("details", request.Details),
                new Param("subject", request.Subject),
                new Param("recurSpec", request.RecurSpec),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("scheduledById", request.ScheduledById),
                new Param("scheduledBy", request.ScheduledBy),
                new Param("scheduledForId", request.ScheduledForId),
                new Param("scheduledFor", request.ScheduledFor),
                new Param("scheduledWithCompany", request.ScheduledWithCompany),
                new Param("scheduledWithEmail", request.ScheduledWithEmail),
                new Param("scheduledWithPhone", request.ScheduledWithPhone),
                new Param("scheduledWithPhoneExt", request.ScheduledWithPhoneExt),
                new Param("companies", request.Companies),
                new Param("contacts", request.Contacts),
                new Param("groups", request.Groups),
                new Param("opportunities", request.Opportunities)),
            JsonResponse.Create<ActWebApiModelsActivitiesActivitySeries>(),
            ActivitySeriesPutDeprecatedCda0E3CcError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
