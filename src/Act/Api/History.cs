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
using Act.Requests.History;

namespace Act.Api;

public sealed class History
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal History(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Disassociate a contact (if it is present) from history item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryDeleteContact20F52D44Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> HistoryDeleteContact20F52D44(HistoryDeleteContact20F52D44Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/history/{id}/contacts/{contactId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            HistoryDeleteContact20F52D44Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryDeleteBd3B55A2Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> HistoryDeleteBd3B55A2(HistoryDeleteBd3B55A2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/History/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            HistoryDeleteBd3B55A2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history items that are associated with a given activity and matching an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryGetByActivity18775420Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> HistoryGetByActivity18775420(HistoryGetByActivity18775420Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/activities/{id}/history"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            HistoryGetByActivity18775420Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history items for a given company and matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryGetByCompanyD8603D38Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> HistoryGetByCompanyD8603D38(HistoryGetByCompanyD8603D38Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{id}/history"),
            [new TemplateParam("id", request.Id)],
            [new Param("showFor", request.ShowFor), new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            HistoryGetByCompanyD8603D38Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history items for a given contact and matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryGetByContact6664D670Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> HistoryGetByContact6664D670(HistoryGetByContact6664D670Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{id}/history"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            HistoryGetByContact6664D670Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history items for a given group and matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryGetByGroupB093613FError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> HistoryGetByGroupB093613F(HistoryGetByGroupB093613FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{id}/history"),
            [new TemplateParam("id", request.Id)],
            [new Param("showFor", request.ShowFor), new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            HistoryGetByGroupB093613FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history items for a given opportunity and matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryGetByOpportunityBc00064DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> HistoryGetByOpportunityBc00064D(HistoryGetByOpportunityBc00064DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{id}/history"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            HistoryGetByOpportunityBc00064DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific history entry
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryGetE89Efec9Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsHistoriesHistory> HistoryGetE89Efec9(HistoryGetE89Efec9Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/History/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsHistoriesHistory>(),
            HistoryGetE89Efec9Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all history items matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryGetF9Fa0741Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsHistoriesHistory>> HistoryGetF9Fa0741(HistoryGetF9Fa0741Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/History"),
            [],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsHistoriesHistory>>(),
            HistoryGetF9Fa0741Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an already existing history
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryPatchB2B2Dd81Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsHistoriesHistory> HistoryPatchB2B2Dd81(HistoryPatchB2B2Dd81Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/History/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [new Param("format", request.Format)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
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
            HistoryPatchB2B2Dd81Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new history item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryPostE2B6CabdError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsHistoriesHistory> HistoryPostE2B6Cabd(HistoryPostE2B6CabdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/History"),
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
            HistoryPostE2B6CabdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate the contact (if it is not already present) to history item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsHistoriesHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryPutContactInHistory59F6F097Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsHistoriesHistory> HistoryPutContactInHistory59F6F097(HistoryPutContactInHistory59F6F097Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/history/{id}/contacts/{contactId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsHistoriesHistory>(),
            HistoryPutContactInHistory59F6F097Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="HistoryPut5Ef99B3DError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsHistoriesHistory> HistoryPut5Ef99B3D(HistoryPut5Ef99B3DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/History/{id}"),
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
            HistoryPut5Ef99B3DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
