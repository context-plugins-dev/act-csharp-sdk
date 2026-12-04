using System;
using System.Net.Http;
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
using Act.Requests.Calendar;

namespace Act.Api;

public sealed class Calendar
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Calendar(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get user's calendar preferences
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCalendarCalendarPreferences"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CalendarGetPreferencesAd38D5BeError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCalendarCalendarPreferences> CalendarGetPreferencesAd38D5Be(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/calendar/preferences"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsCalendarCalendarPreferences>(),
            CalendarGetPreferencesAd38D5BeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get calendar schedule for the current user matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCalendarSchedule"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CalendarGet4342D274Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCalendarSchedule> CalendarGet4342D274(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/calendar"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsCalendarSchedule>(),
            CalendarGet4342D274Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create the user's calendar preferences
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCalendarCalendarPreferences"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CalendarPostPreference4E44150AError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCalendarCalendarPreferences> CalendarPostPreference4E44150A(CalendarPostPreference4E44150ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/calendar/preferences"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("firsDayOfWorkWeek", request.FirsDayOfWorkWeek),
                new Param("numberOfWorkWeekDays", request.NumberOfWorkWeekDays),
                new Param("startTime", request.StartTime),
                new Param("endTme", request.EndTme),
                new Param("dailyCalendarIncrement", request.DailyCalendarIncrement),
                new Param("workWeekCalendarIncrement", request.WorkWeekCalendarIncrement),
                new Param("firsDayOfWeek", request.FirsDayOfWeek),
                new Param("firstWeekOfYearMonth", request.FirstWeekOfYearMonth),
                new Param("firstWeekOfYearDay", request.FirstWeekOfYearDay),
                new Param("calendarShowOn", request.CalendarShowOn),
                new Param("enablePopupsFor", request.EnablePopupsFor),
                new Param("activityDurationBanner", request.ActivityDurationBanner),
                new Param("displayEvents", request.DisplayEvents)),
            JsonResponse.Create<ActWebApiModelsCalendarCalendarPreferences>(),
            CalendarPostPreference4E44150AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update the user's calendar preferences
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCalendarCalendarPreferences"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CalendarPutPreferenceDe71004CError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCalendarCalendarPreferences> CalendarPutPreferenceDe71004C(CalendarPutPreferenceDe71004CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/calendar/preferences"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("firsDayOfWorkWeek", request.FirsDayOfWorkWeek),
                new Param("numberOfWorkWeekDays", request.NumberOfWorkWeekDays),
                new Param("startTime", request.StartTime),
                new Param("endTme", request.EndTme),
                new Param("dailyCalendarIncrement", request.DailyCalendarIncrement),
                new Param("workWeekCalendarIncrement", request.WorkWeekCalendarIncrement),
                new Param("firsDayOfWeek", request.FirsDayOfWeek),
                new Param("firstWeekOfYearMonth", request.FirstWeekOfYearMonth),
                new Param("firstWeekOfYearDay", request.FirstWeekOfYearDay),
                new Param("calendarShowOn", request.CalendarShowOn),
                new Param("enablePopupsFor", request.EnablePopupsFor),
                new Param("activityDurationBanner", request.ActivityDurationBanner),
                new Param("displayEvents", request.DisplayEvents)),
            JsonResponse.Create<ActWebApiModelsCalendarCalendarPreferences>(),
            CalendarPutPreferenceDe71004CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
