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
using Act.Requests.Documents;

namespace Act.Api;

public sealed class Documents
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Documents(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an existing history document
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentsDelete279427F5Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DocumentsDelete279427F5(DocumentsDelete279427F5Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Documents/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DocumentsDelete279427F5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history documents for a given company matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentsGetByCompanyC720909DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> DocumentsGetByCompanyC720909D(DocumentsGetByCompanyC720909DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{id}/documents"),
            [new TemplateParam("id", request.Id)],
            [new Param("showFor", request.ShowFor), new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            DocumentsGetByCompanyC720909DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history documents for a given contact matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentsGetByContact82B4A666Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> DocumentsGetByContact82B4A666(DocumentsGetByContact82B4A666Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{id}/documents"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            DocumentsGetByContact82B4A666Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history documents for a given group matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentsGetByGroupEe07Fd6EError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> DocumentsGetByGroupEe07Fd6E(DocumentsGetByGroupEe07Fd6ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{id}/documents"),
            [new TemplateParam("id", request.Id)],
            [new Param("showFor", request.ShowFor), new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            DocumentsGetByGroupEe07Fd6EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history documents for a given opportunity matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentsGetByOpportunityFcf404D8Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> DocumentsGetByOpportunityFcf404D8(DocumentsGetByOpportunityFcf404D8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{id}/documents"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            DocumentsGetByOpportunityFcf404D8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific history document
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentsGet7Bf30D0CError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsHistoriesHistory> DocumentsGet7Bf30D0C(DocumentsGet7Bf30D0CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Documents/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsHistoriesHistory>(),
            DocumentsGet7Bf30D0CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history documents matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentsGetB0F423DfError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> DocumentsGetB0F423Df(DocumentsGetB0F423DfRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Documents"),
            [],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            DocumentsGetB0F423DfError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new history document
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentsPostEff22Da1Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsHistoriesHistory> DocumentsPostEff22Da1(DocumentsPostEff22Da1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Documents"),
            [],
            [new Param("format", request.Format)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("recordManager", request.RecordManager),
                new Param("createUserID", request.CreateUserId),
                new Param("createUserName", request.CreateUserName),
                new Param("editUserID", request.EditUserId),
                new Param("editUserName", request.EditUserName),
                new Param("contactEmail", request.ContactEmail),
                new Param("contactPhone", request.ContactPhone),
                new Param("contactPhoneExt", request.ContactPhoneExt),
                new Param("contactCompany", request.ContactCompany),
                new Param("isPrivate", request.IsPrivate),
                new Param("details", request.Details),
                new Param("regarding", request.Regarding),
                new Param("duration", request.Duration),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("outlookID", request.OutlookId),
                new Param("historyTypeID", request.HistoryTypeId),
                new Param("historyType", request.HistoryType),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("companies", request.Companies),
                new Param("contacts", request.Contacts),
                new Param("groups", request.Groups),
                new Param("opportunities", request.Opportunities),
                new Param("attachment", request.Attachment)),
            JsonResponse.Create<ActWebApiModelsHistoriesHistory>(),
            DocumentsPostEff22Da1Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DocumentsPut33A1Cd5BError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsHistoriesHistory> DocumentsPut33A1Cd5B(DocumentsPut33A1Cd5BRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Documents/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [new Param("format", request.Format)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("recordManager", request.RecordManager),
                new Param("createUserID", request.CreateUserId),
                new Param("createUserName", request.CreateUserName),
                new Param("editUserID", request.EditUserId),
                new Param("editUserName", request.EditUserName),
                new Param("contactEmail", request.ContactEmail),
                new Param("contactPhone", request.ContactPhone),
                new Param("contactPhoneExt", request.ContactPhoneExt),
                new Param("contactCompany", request.ContactCompany),
                new Param("isPrivate", request.IsPrivate),
                new Param("details", request.Details),
                new Param("regarding", request.Regarding),
                new Param("duration", request.Duration),
                new Param("startTime", request.StartTime),
                new Param("endTime", request.EndTime),
                new Param("outlookID", request.OutlookId),
                new Param("historyTypeID", request.HistoryTypeId),
                new Param("historyType", request.HistoryType),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("companies", request.Companies),
                new Param("contacts", request.Contacts),
                new Param("groups", request.Groups),
                new Param("opportunities", request.Opportunities),
                new Param("attachment", request.Attachment)),
            JsonResponse.Create<ActWebApiModelsHistoriesHistory>(),
            DocumentsPut33A1Cd5BError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
