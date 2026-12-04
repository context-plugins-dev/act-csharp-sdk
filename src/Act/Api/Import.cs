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
using Act.Requests.Import;

namespace Act.Api;

public sealed class Import
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Import(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get import results
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsImportImportResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ImportGetImportResult0Bf82A0AError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsImportImportResult> ImportGetImportResult0Bf82A0A(ImportGetImportResult0Bf82A0ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/s3-import/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsImportImportResult>(),
            ImportGetImportResult0Bf82A0AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get list of target fields for mapping
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsImportMappingData"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ImportPostImportMappingC381049DError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsImportMappingData> ImportPostImportMappingC381049D(ImportPostImportMappingC381049DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/import/mapping/{entityType}"),
            [new TemplateParam("entityType", request.EntityType)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(new Param("headers", request.Headers)),
            JsonResponse.Create<ActWebApiModelsImportMappingData>(),
            ImportPostImportMappingC381049DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Start import flow
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsImportGenerateImport"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ImportPostImportFf1F73F5Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsImportGenerateImport> ImportPostImportFf1F73F5(ImportPostImportFf1F73F5Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/s3-import"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("mappings", request.Mappings),
                new Param("hasHeaders", request.HasHeaders),
                new Param("contentType", request.ContentType),
                new Param("entityType", request.EntityType),
                new Param("tempFilePath", request.TempFilePath)),
            JsonResponse.Create<ActWebApiModelsImportGenerateImport>(),
            ImportPostImportFf1F73F5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Imports contact records from .csv file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ImportPostStartImport39Edcfd5Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ImportPostStartImport39Edcfd5(ImportPostStartImport39Edcfd5Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/s3-import/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ImportPostStartImport39Edcfd5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
