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
using Act.Requests.DocumentTypes;

namespace Act.Api;

public sealed class DocumentTypes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal DocumentTypes(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get a specific history document type by name
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataTypeCodesHistoryType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentTypesGetHistoryTypesByDocumentType82E4F41AError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataTypeCodesHistoryType> DocumentTypesGetHistoryTypesByDocumentType82E4F41A(DocumentTypesGetHistoryTypesByDocumentType82E4F41ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/documents/history-types/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsMetaDataTypeCodesHistoryType>(),
            DocumentTypesGetHistoryTypesByDocumentType82E4F41AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all document history types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataTypeCodesHistoryType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentTypesGetHistoryTypesByDocumentTypes9824C3CaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>> DocumentTypesGetHistoryTypesByDocumentTypes9824C3Ca(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/documents/history-types"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>>(),
            DocumentTypesGetHistoryTypesByDocumentTypes9824C3CaError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deprecated (Please use '/api/documents/history-types/{name}' instead)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataTypeCodesActivityType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesActivityType>> DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724(DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/documents/historytypes/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesActivityType>>(),
            DocumentTypesGetLibraryDocumentHistoryTypeByName59C45724Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deprecated (Please use '/api/documents/history-types' instead)
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataTypeCodesHistoryType"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>> DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/documents/historytypes"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesHistoryType>>(),
            DocumentTypesGetLibraryDocumentHistoryTypes51035Bb4Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
