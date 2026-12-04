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
using Act.Requests.CustomEntities;

namespace Act.Api;

public sealed class CustomEntities
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal CustomEntities(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an existing custom entity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CustomEntitiesDeleteB426Ab4BError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> CustomEntitiesDeleteB426Ab4B(CustomEntitiesDeleteB426Ab4BRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/custom/entities/{entityName}/{id}"),
            [new TemplateParam("entityName", request.EntityName), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CustomEntitiesDeleteB426Ab4BError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all custom entity data matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsCustomEntity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CustomEntitiesGet534E3316Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsCustomEntity>> CustomEntitiesGet534E3316(CustomEntitiesGet534E3316Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/custom/entities/{entityName}"),
            [new TemplateParam("entityName", request.EntityName)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsCustomEntity>>(),
            CustomEntitiesGet534E3316Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific custom entity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCustomEntity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CustomEntitiesGetE50407CcError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCustomEntity> CustomEntitiesGetE50407Cc(CustomEntitiesGetE50407CcRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/custom/entities/{entityName}/{id}"),
            [new TemplateParam("entityName", request.EntityName), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsCustomEntity>(),
            CustomEntitiesGetE50407CcError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new custom entity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCustomEntity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CustomEntitiesPost4Be499F1Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCustomEntity> CustomEntitiesPost4Be499F1(CustomEntitiesPost4Be499F1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/custom/entities/{entityName}"),
            [new TemplateParam("entityName", request.EntityName)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ActWebApiModelsCustomEntity>(),
            CustomEntitiesPost4Be499F1Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new custom entity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCustomEntity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CustomEntitiesPutE2Ee1D22Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCustomEntity> CustomEntitiesPutE2Ee1D22(CustomEntitiesPutE2Ee1D22Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/custom/entities/{entityName}/{id}"),
            [new TemplateParam("entityName", request.EntityName), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ActWebApiModelsCustomEntity>(),
            CustomEntitiesPutE2Ee1D22Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
