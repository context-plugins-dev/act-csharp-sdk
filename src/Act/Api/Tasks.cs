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
using Act.Requests.Tasks;

namespace Act.Api;

public sealed class Tasks
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Tasks(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Disassociate a task from a contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksDeleteAssociatedTasksFromContactB922C336Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksDeleteAssociatedTasksFromContactB922C336(TasksDeleteAssociatedTasksFromContactB922C336Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-tasks/{taskId}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("taskId", request.TaskId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksDeleteAssociatedTasksFromContactB922C336Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// UnclearTasks an activity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksDeleteClearTask3Dc85A04Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksDeleteClearTask3Dc85A04(TasksDeleteClearTask3Dc85A04Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/{taskId}/clear"),
            [new TemplateParam("taskId", request.TaskId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksDeleteClearTask3Dc85A04Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// UnclearTasks a cleared task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksDeleteClearTaskE382B558Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksDeleteClearTaskE382B558(TasksDeleteClearTaskE382B558Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/clear"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("tasks", request.Tasks)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksDeleteClearTaskE382B558Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing recurring tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksDeleteRecurringTasks82Deae6FError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This will not remove activities that were part of the series and were rescheduled.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksDeleteRecurringTasks82Deae6F(TasksDeleteRecurringTasks82Deae6FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/recurring-tasks/{recurringId}"),
            [new TemplateParam("recurringId", request.RecurringId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksDeleteRecurringTasks82Deae6FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksDeleteTask79C0B39FError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksDeleteTask79C0B39F(TasksDeleteTask79C0B39FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/{taskId}"),
            [new TemplateParam("taskId", request.TaskId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksDeleteTask79C0B39FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksDeleteTasks1Fef77B8Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksDeleteTasks1Fef77B8(TasksDeleteTasks1Fef77B8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("tasks", request.Tasks)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksDeleteTasks1Fef77B8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get tasks associations with a given company…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetAssociatedTasksFromCompanyEb48D54FError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>> TasksGetAssociatedTasksFromCompanyEb48D54F(TasksGetAssociatedTasksFromCompanyEb48D54FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-tasks"),
            [new TemplateParam("companyId", request.CompanyId)],
            [new Param("showFor", request.ShowFor), new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>>(),
            TasksGetAssociatedTasksFromCompanyEb48D54FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all tasks that are associated with a given contact and matching an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetAssociatedTasksFromContact416Bb7A5Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>> TasksGetAssociatedTasksFromContact416Bb7A5(TasksGetAssociatedTasksFromContact416Bb7A5Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-tasks"),
            [new TemplateParam("contactId", request.ContactId)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>>(),
            TasksGetAssociatedTasksFromContact416Bb7A5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all tasks that are associated with a given contact and matching an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetAssociatedTasksFromGroupDcedde6DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>> TasksGetAssociatedTasksFromGroupDcedde6D(TasksGetAssociatedTasksFromGroupDcedde6DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-tasks"),
            [new TemplateParam("groupId", request.GroupId)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>>(),
            TasksGetAssociatedTasksFromGroupDcedde6DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all tasks that are associated with a given opportunity and matching an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetAssociatedTasksFromOpportunityA2697D87Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>> TasksGetAssociatedTasksFromOpportunityA2697D87(TasksGetAssociatedTasksFromOpportunityA2697D87Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-tasks"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>>(),
            TasksGetAssociatedTasksFromOpportunityA2697D87Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all recurring tasks matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesActivitySeries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetRecurringTasks662Bb41BError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesActivitySeries>> TasksGetRecurringTasks662Bb41B(TasksGetRecurringTasks662Bb41BRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/recurring-tasks"),
            [],
            [
                new Param("format", request.Format),
                new Param("restriction", request.Restriction),
                new Param("filterBy", request.FilterBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesActivitySeries>>(),
            TasksGetRecurringTasks662Bb41BError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific recurring tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivitySeries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetRecurringTasks6D8Fb44EError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivitySeries> TasksGetRecurringTasks6D8Fb44E(TasksGetRecurringTasks6D8Fb44ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/recurring-tasks/{recurringId}"),
            [new TemplateParam("recurringId", request.RecurringId)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsActivitiesActivitySeries>(),
            TasksGetRecurringTasks6D8Fb44EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets the current alarm state for a set of activities the client is tracking…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesAlarmedActivityChanges"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetTaskAlarmUpdates31784C81Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesAlarmedActivityChanges> TasksGetTaskAlarmUpdates31784C81(TasksGetTaskAlarmUpdates31784C81Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/alarms/updates"),
            [],
            [new Param("activityIds", request.ActivityIds)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsActivitiesAlarmedActivityChanges>(),
            TasksGetTaskAlarmUpdates31784C81Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all currently alarmed activities for the logged-in user
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesAlarmedActivity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetTaskAlarmsE7125A25Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesAlarmedActivity>> TasksGetTaskAlarmsE7125A25(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/alarms"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesAlarmedActivity>>(),
            TasksGetTaskAlarmsE7125A25Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all activity priorities
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivityPriority"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetTaskPriorities7082F9FfError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivityPriority> TasksGetTaskPriorities7082F9Ff(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/priorities"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsActivitiesActivityPriority>(),
            TasksGetTaskPriorities7082F9FfError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all task matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetTasks82532732Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>> TasksGetTasks82532732(TasksGetTasks82532732Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks"),
            [],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>>(),
            TasksGetTasks82532732Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a a list of task matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetTasks95690A14Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>> TasksGetTasks95690A14(TasksGetTasks95690A14Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks-lists"),
            [],
            [new Param("taskIds", request.TaskIds), new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>>(),
            TasksGetTasks95690A14Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksGetTasksA7Ae9362Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivityOccurrence> TasksGetTasksA7Ae9362(TasksGetTasksA7Ae9362Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/{taskId}"),
            [new TemplateParam("taskId", request.TaskId)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsActivitiesActivityOccurrence>(),
            TasksGetTasksA7Ae9362Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an already existing recurring tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivitySeries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPatchRecurringTasksAe95Dd6CError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivitySeries> TasksPatchRecurringTasksAe95Dd6C(TasksPatchRecurringTasksAe95Dd6CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/recurring-tasks/{recurringId}"),
            [new TemplateParam("recurringId", request.RecurringId)],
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
            TasksPatchRecurringTasksAe95Dd6CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an existing tasks (Recur Spec will be ignored)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPatchTasks419Eca90Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivityOccurrence> TasksPatchTasks419Eca90(TasksPatchTasks419Eca90Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/{taskId}"),
            [new TemplateParam("taskId", request.TaskId)],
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
                new Param("seriesID", request.SeriesId),
                new Param("originalTime", request.OriginalTime),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("duration", request.Duration),
                new Param("externalId", request.ExternalId),
                new Param("calendarUid", request.CalendarUid),
                new Param("accessorId", request.AccessorId),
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
            JsonResponse.Create<ActWebApiModelsActivitiesActivityOccurrence>(),
            TasksPatchTasks419Eca90Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new recurring tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivitySeries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPostRecurringTask6D08C5A4Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivitySeries> TasksPostRecurringTask6D08C5A4(TasksPostRecurringTask6D08C5A4Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/recurring-tasks"),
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
            TasksPostRecurringTask6D08C5A4Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new task on behalf of (ScheduleFor)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPostScheduledForActivity8C8B84E3Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivityOccurrence> TasksPostScheduledForActivity8C8B84E3(TasksPostScheduledForActivity8C8B84E3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/organizers/{userId}/tasks"),
            [new TemplateParam("userId", request.UserId)],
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
                new Param("seriesID", request.SeriesId),
                new Param("originalTime", request.OriginalTime),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("duration", request.Duration),
                new Param("externalId", request.ExternalId),
                new Param("calendarUid", request.CalendarUid),
                new Param("accessorId", request.AccessorId),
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
            JsonResponse.Create<ActWebApiModelsActivitiesActivityOccurrence>(),
            TasksPostScheduledForActivity8C8B84E3Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new tasks (Recur Spec will be ignored)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPostTasks87E31868Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivityOccurrence> TasksPostTasks87E31868(TasksPostTasks87E31868Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks"),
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
                new Param("seriesID", request.SeriesId),
                new Param("originalTime", request.OriginalTime),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("duration", request.Duration),
                new Param("externalId", request.ExternalId),
                new Param("calendarUid", request.CalendarUid),
                new Param("accessorId", request.AccessorId),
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
            JsonResponse.Create<ActWebApiModelsActivitiesActivityOccurrence>(),
            TasksPostTasks87E31868Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate the contact (if it is not already present) to an task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutAssociatedTasksFromContact70092312Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivityOccurrence> TasksPutAssociatedTasksFromContact70092312(TasksPutAssociatedTasksFromContact70092312Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-tasks/{taskId}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("taskId", request.TaskId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsActivitiesActivityOccurrence>(),
            TasksPutAssociatedTasksFromContact70092312Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Clears all alarms for the current user
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutClearAllTaskAlarmsBfab9D20Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksPutClearAllTaskAlarmsBfab9D20(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/clear-all-alarms"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksPutClearAllTaskAlarmsBfab9D20Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Clears alarms for the specified activities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutClearTaskAlarmsMulti6D1600DdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksPutClearTaskAlarmsMulti6D1600Dd(TasksPutClearTaskAlarmsMulti6D1600DdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/clear-alarms"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("ids", request.Ids)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksPutClearTaskAlarmsMulti6D1600DdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Clears the alarm for a single task.
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesClearActivity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutClearTaskAlarmsA1Bc070FError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesClearActivity> TasksPutClearTaskAlarmsA1Bc070F(TasksPutClearTaskAlarmsA1Bc070FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/{id}/clear-alarms"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsActivitiesClearActivity>(),
            TasksPutClearTaskAlarmsA1Bc070FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// History a list of task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesClearActivity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutClearTask0212212AError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesClearActivity> TasksPutClearTask0212212A(TasksPutClearTask0212212ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/clear"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("result", request.Result),
                new Param("history", request.History),
                new Param("tasks", request.Tasks)),
            JsonResponse.Create<ActWebApiModelsActivitiesClearActivity>(),
            TasksPutClearTask0212212AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// History a task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesClearActivity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutClearTask4Bc27298Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesClearActivity> TasksPutClearTask4Bc27298(TasksPutClearTask4Bc27298Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/{taskId}/clear"),
            [new TemplateParam("taskId", request.TaskId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("result", request.Result), new Param("history", request.History)),
            JsonResponse.Create<ActWebApiModelsActivitiesClearActivity>(),
            TasksPutClearTask4Bc27298Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Duplicate a list of task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutDuplicateTasks207483BeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>> TasksPutDuplicateTasks207483Be(TasksPutDuplicateTasks207483BeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/duplicate"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("tasks", request.Tasks)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>>(),
            TasksPutDuplicateTasks207483BeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Duplicate task
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutDuplicateTasks315F2Fb1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>> TasksPutDuplicateTasks315F2Fb1(TasksPutDuplicateTasks315F2Fb1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/{taskId}/duplicate"),
            [new TemplateParam("taskId", request.TaskId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>>(),
            TasksPutDuplicateTasks315F2Fb1Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Marks all active snoozes as read for the current user
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutMarkAllTaskSnoozeAlarmsRead25Db106BError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksPutMarkAllTaskSnoozeAlarmsRead25Db106B(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/alarms/mark-all-snooze-read"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksPutMarkAllTaskSnoozeAlarmsRead25Db106BError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Marks active snoozes as read for the specified activities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86(TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/alarms/mark-snooze-read"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("activityIds", request.ActivityIds)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing recurring tasks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivitySeries"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutRecurringTask0777Aa11Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivitySeries> TasksPutRecurringTask0777Aa11(TasksPutRecurringTask0777Aa11Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/recurring-tasks/{recurringId}"),
            [new TemplateParam("recurringId", request.RecurringId)],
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
            TasksPutRecurringTask0777Aa11Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Modify an existing task on behalf of (ScheduleFor)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutScheduledForActivity625FbbdcError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksPutScheduledForActivity625Fbbdc(TasksPutScheduledForActivity625FbbdcRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/organizers/{userId}/tasks/{taskId}"),
            [new TemplateParam("taskId", request.TaskId), new TemplateParam("userId", request.UserId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksPutScheduledForActivity625FbbdcError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Snoozes the alarms for the specified activities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutSnoozeTaskAlarms0Badf053Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TasksPutSnoozeTaskAlarms0Badf053(TasksPutSnoozeTaskAlarms0Badf053Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/alarms/snooze"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("activityIds", request.ActivityIds),
                new Param("snoozeMinutes", request.SnoozeMinutes)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TasksPutSnoozeTaskAlarms0Badf053Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing task (Recur Spec will be ignored)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsActivitiesActivityOccurrence"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TasksPutTasksF1B2C288Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsActivitiesActivityOccurrence> TasksPutTasksF1B2C288(TasksPutTasksF1B2C288Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/tasks/{taskId}"),
            [new TemplateParam("taskId", request.TaskId)],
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
                new Param("seriesID", request.SeriesId),
                new Param("originalTime", request.OriginalTime),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("duration", request.Duration),
                new Param("externalId", request.ExternalId),
                new Param("calendarUid", request.CalendarUid),
                new Param("accessorId", request.AccessorId),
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
            JsonResponse.Create<ActWebApiModelsActivitiesActivityOccurrence>(),
            TasksPutTasksF1B2C288Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
