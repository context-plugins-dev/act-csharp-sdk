using System.Collections.Generic;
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
using Act.Requests.HistoryTypes;

namespace Act.Api;

public sealed class HistoryTypes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal HistoryTypes(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Deprecated (Please use '/api/history-types/{name}' instead)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataTypeCodesActivityType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryTypesGetDeprecatedHistoryTypeByName3232927FError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesActivityType>> HistoryTypesGetDeprecatedHistoryTypeByName3232927F(HistoryTypesGetDeprecatedHistoryTypeByName3232927FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/historytypes/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesActivityType>>(),
            HistoryTypesGetDeprecatedHistoryTypeByName3232927FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deprecated (Please use '/api/history-types' instead)
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataTypeCodesHistoryType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryTypesGetDeprecatedHistoryTypes76F493AbError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>> HistoryTypesGetDeprecatedHistoryTypes76F493Ab(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/historytypes"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>>(),
            HistoryTypesGetDeprecatedHistoryTypes76F493AbError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific history type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataTypeCodesHistoryType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryTypesGetHistoryTypeById4E0Af16EError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataTypeCodesHistoryType> HistoryTypesGetHistoryTypeById4E0Af16E(HistoryTypesGetHistoryTypeById4E0Af16ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/history-types/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsMetaDataTypeCodesHistoryType>(),
            HistoryTypesGetHistoryTypeById4E0Af16EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all history types for a specific tasks type by id
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataTypeCodesHistoryType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>> HistoryTypesGetHistoryTypesByTaskTypeIdC004Badf(HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/task-types/{id}/history-types"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>>(),
            HistoryTypesGetHistoryTypesByTaskTypeIdC004BadfError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all history types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataTypeCodesHistoryType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryTypesGetHistoryTypes2691B741Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>> HistoryTypesGetHistoryTypes2691B741(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/history-types"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>>(),
            HistoryTypesGetHistoryTypes2691B741Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
