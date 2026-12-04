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
using Act.Requests.TaskTypes;

namespace Act.Api;

public sealed class TaskTypes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal TaskTypes(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an existing custom task type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TaskTypesDeleteAa10E002Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TaskTypesDeleteAa10E002(TaskTypesDeleteAa10E002Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/task-types/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TaskTypesDeleteAa10E002Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get task type by identifier
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsTaskTypesTaskType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TaskTypesGetById82B0E217Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsTaskTypesTaskType> TaskTypesGetById82B0E217(TaskTypesGetById82B0E217Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/task-types/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsTaskTypesTaskType>(),
            TaskTypesGetById82B0E217Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets the regarding dropdown list by task type id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataPicklistsDropDownPickListItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TaskTypesGetRegardingDropdownList9668D3E9Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>> TaskTypesGetRegardingDropdownList9668D3E9(TaskTypesGetRegardingDropdownList9668D3E9Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/task-types/{taskTypeId}/regarding-dropdown"),
            [new TemplateParam("taskTypeId", request.TaskTypeId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>>(),
            TaskTypesGetRegardingDropdownList9668D3E9Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all task types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsTaskTypesTaskType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TaskTypesGetCa70Dd31Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsTaskTypesTaskType>> TaskTypesGetCa70Dd31(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/task-types"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsTaskTypesTaskType>>(),
            TaskTypesGetCa70Dd31Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update for list of already created task types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsTaskTypesTaskType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsTaskTypesTaskType>> TaskTypesPatchUpdateBatchOfActivityTasksDe61Ffcd(TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/task-types/batch"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsTaskTypesTaskType>>(),
            TaskTypesPatchUpdateBatchOfActivityTasksDe61FfcdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an already existing custom task type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsTaskTypesTaskType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TaskTypesPatchC3E0417BError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsTaskTypesTaskType> TaskTypesPatchC3E0417B(TaskTypesPatchC3E0417BRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/task-types/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("isActive", request.IsActive),
                new Param("isCustom", request.IsCustom),
                new Param("isDeletable", request.IsDeletable),
                new Param("taskTypeGuid", request.TaskTypeGuid),
                new Param("historyTypes", request.HistoryTypes),
                new Param("defaultPreferences", request.DefaultPreferences)),
            JsonResponse.Create<ActWebApiModelsTaskTypesTaskType>(),
            TaskTypesPatchC3E0417BError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new custom task types
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsTaskTypesTaskType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TaskTypesPost49D8Fca6Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsTaskTypesTaskType> TaskTypesPost49D8Fca6(TaskTypesPost49D8Fca6Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/task-types"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("isActive", request.IsActive),
                new Param("isCustom", request.IsCustom),
                new Param("isDeletable", request.IsDeletable),
                new Param("taskTypeGuid", request.TaskTypeGuid),
                new Param("historyTypes", request.HistoryTypes),
                new Param("defaultPreferences", request.DefaultPreferences)),
            JsonResponse.Create<ActWebApiModelsTaskTypesTaskType>(),
            TaskTypesPost49D8Fca6Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing custom task type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsTaskTypesTaskType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TaskTypesPut85Cd258CError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsTaskTypesTaskType> TaskTypesPut85Cd258C(TaskTypesPut85Cd258CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/task-types/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("isActive", request.IsActive),
                new Param("isCustom", request.IsCustom),
                new Param("isDeletable", request.IsDeletable),
                new Param("taskTypeGuid", request.TaskTypeGuid),
                new Param("historyTypes", request.HistoryTypes),
                new Param("defaultPreferences", request.DefaultPreferences)),
            JsonResponse.Create<ActWebApiModelsTaskTypesTaskType>(),
            TaskTypesPut85Cd258CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
