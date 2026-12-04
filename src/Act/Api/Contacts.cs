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
using Act.Requests.Contacts;

namespace Act.Api;

public sealed class Contacts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Contacts(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Dissociate a list of contact from a specific company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsDeleteAssociatedContactsFromCompany01636144Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ContactsDeleteAssociatedContactsFromCompany01636144(ContactsDeleteAssociatedContactsFromCompany01636144Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-contacts"),
            [new TemplateParam("companyId", request.CompanyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("contacts", request.Contacts)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ContactsDeleteAssociatedContactsFromCompany01636144Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a list of contact from a specific company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ContactsDeleteAssociatedContactsFromCompanyBf82Bc0F(ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-contacts/{contactId}"),
            [new TemplateParam("companyId", request.CompanyId), new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ContactsDeleteAssociatedContactsFromCompanyBf82Bc0FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a contact from a specific group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsDeleteAssociatedContactsFromGroup62F8F0FaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ContactsDeleteAssociatedContactsFromGroup62F8F0Fa(ContactsDeleteAssociatedContactsFromGroup62F8F0FaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-contacts/{contactId}"),
            [new TemplateParam("groupId", request.GroupId), new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ContactsDeleteAssociatedContactsFromGroup62F8F0FaError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a list of contact from a specific group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsDeleteAssociatedContactsFromGroupAcb6D180Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ContactsDeleteAssociatedContactsFromGroupAcb6D180(ContactsDeleteAssociatedContactsFromGroupAcb6D180Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-contacts"),
            [new TemplateParam("groupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("contacts", request.Contacts)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ContactsDeleteAssociatedContactsFromGroupAcb6D180Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a list of contacts from a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2(ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-contacts"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("contacts", request.Contacts)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsDeleteAssociatedContactsFromOpportunity1D52Afd2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a contact from a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsDeleteAssociatedContactsFromOpportunity474A1A27Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsDeleteAssociatedContactsFromOpportunity474A1A27(ContactsDeleteAssociatedContactsFromOpportunity474A1A27Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-contacts/{contactId}"),
            [
                new TemplateParam("opportunityId", request.OpportunityId),
                new TemplateParam("contactId", request.ContactId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsDeleteAssociatedContactsFromOpportunity474A1A27Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsDeleteContact59870332Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ContactsDeleteContact59870332(ContactsDeleteContact59870332Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ContactsDeleteContact59870332Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of contacts from a specific company and matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetAssociatedContactsFromCompany34A1C438Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsGetAssociatedContactsFromCompany34A1C438(ContactsGetAssociatedContactsFromCompany34A1C438Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-contacts"),
            [new TemplateParam("companyId", request.CompanyId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsGetAssociatedContactsFromCompany34A1C438Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of contacts from a specific custom entity and matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetAssociatedContactsFromCustomEntity6197F6E7Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsGetAssociatedContactsFromCustomEntity6197F6E7(ContactsGetAssociatedContactsFromCustomEntity6197F6E7Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/{entityName}/{id}/associated-contacts"),
            [new TemplateParam("entityName", request.EntityName), new TemplateParam("id", request.Id)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsGetAssociatedContactsFromCustomEntity6197F6E7Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of contacts from a specific group and matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetAssociatedContactsFromGroup8Fb71684Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsGetAssociatedContactsFromGroup8Fb71684(ContactsGetAssociatedContactsFromGroup8Fb71684Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-contacts"),
            [new TemplateParam("groupId", request.GroupId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsGetAssociatedContactsFromGroup8Fb71684Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of contacts from a specific opportunity and matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetAssociatedContactsFromOpportunity25342Ca2Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsGetAssociatedContactsFromOpportunity25342Ca2(ContactsGetAssociatedContactsFromOpportunity25342Ca2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-contacts"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsGetAssociatedContactsFromOpportunity25342Ca2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all contact access levels matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsAccessLevel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetContactAccessLevel1Fd81CbeError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsAccessLevel> ContactsGetContactAccessLevel1Fd81Cbe(ContactsGetContactAccessLevel1Fd81CbeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/access"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsContactsAccessLevel>(),
            ContactsGetContactAccessLevel1Fd81CbeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contact webinfo hyperlinks matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsUsersWebInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetContactWebInfo52862Aa8Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsUsersWebInfo>> ContactsGetContactWebInfo52862Aa8(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/webinfo"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsUsersWebInfo>>(),
            ContactsGetContactWebInfo52862Aa8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetContactE09Eb702Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsContactActWebApiContactsApi> ContactsGetContactE09Eb702(ContactsGetContactE09Eb702Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}"),
            [new TemplateParam("contactId", request.ContactId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsContactsContactActWebApiContactsApi>(),
            ContactsGetContactE09Eb702Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a distinct list of contact(s) within a comma-delimited group array matching…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetContactsByGroupArray1477F23BError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsGetContactsByGroupArray1477F23B(ContactsGetContactsByGroupArray1477F23BRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/group-contacts"),
            [],
            [new Param("ids", request.Ids), new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsGetContactsByGroupArray1477F23BError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetContactsByIds55F074BdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsGetContactsByIds55F074Bd(ContactsGetContactsByIds55F074BdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/by-ids"),
            [],
            [new Param("ids", request.Ids), new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsGetContactsByIds55F074BdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all contact(s) that are nearby a given latitude and longitude and matching…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetContactsNearby79C9A6E2Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsGetContactsNearby79C9A6E2(ContactsGetContactsNearby79C9A6E2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/nearby"),
            [],
            [
                new Param("latitude", request.Latitude),
                new Param("longitude", request.Longitude),
                new Param("radius", request.Radius),
                new Param("phoneFormat", request.PhoneFormat),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsGetContactsNearby79C9A6E2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all contacts matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetContacts70C5959AError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsGetContacts70C5959A(ContactsGetContacts70C5959ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts"),
            [],
            [new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsGetContacts70C5959AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the current users contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsGetMyRecordA9Bca3EbError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsContactActWebApiContactsApi> ContactsGetMyRecordA9Bca3Eb(ContactsGetMyRecordA9Bca3EbRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/myrecord"),
            [],
            [new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsContactsContactActWebApiContactsApi>(),
            ContactsGetMyRecordA9Bca3EbError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update (partially) an already existing contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPatchContact7296Ff7DError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsContactActWebApiContactsApi> ContactsPatchContact7296Ff7D(ContactsPatchContact7296Ff7DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}"),
            [new TemplateParam("contactId", request.ContactId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("idStatus", request.IdStatus),
                new Param("isUser", request.IsUser),
                new Param("company", request.Company),
                new Param("department", request.Department),
                new Param("companyID", request.CompanyId),
                new Param("contactType", request.ContactType),
                new Param("namePrefix", request.NamePrefix),
                new Param("firstName", request.FirstName),
                new Param("middleName", request.MiddleName),
                new Param("lastName", request.LastName),
                new Param("nameSuffix", request.NameSuffix),
                new Param("fullName", request.FullName),
                new Param("isFavorite", request.IsFavorite),
                new Param("isImported", request.IsImported),
                new Param("importDate", request.ImportDate),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("lastResults", request.LastResults),
                new Param("lastEmail", request.LastEmail),
                new Param("lastAttempt", request.LastAttempt),
                new Param("lastReach", request.LastReach),
                new Param("lastMeeting", request.LastMeeting),
                new Param("lastLetterSent", request.LastLetterSent),
                new Param("messengerID", request.MessengerId),
                new Param("referredBy", request.ReferredBy),
                new Param("salutation", request.Salutation),
                new Param("jobTitle", request.JobTitle),
                new Param("amaScore", request.AmaScore),
                new Param("emailAddress", request.EmailAddress),
                new Param("altEmailAddress", request.AltEmailAddress),
                new Param("personalEmailAddress", request.PersonalEmailAddress),
                new Param("website", request.Website),
                new Param("birthday", request.Birthday),
                new Param("businessAddress", request.BusinessAddress),
                new Param("businessPhone", request.BusinessPhone),
                new Param("businessExtension", request.BusinessExtension),
                new Param("businessCountryCode", request.BusinessCountryCode),
                new Param("businessMaskFormat", request.BusinessMaskFormat),
                new Param("mobilePhone", request.MobilePhone),
                new Param("mobileExtension", request.MobileExtension),
                new Param("mobileCountryCode", request.MobileCountryCode),
                new Param("mobileMaskFormat", request.MobileMaskFormat),
                new Param("faxPhone", request.FaxPhone),
                new Param("faxExtension", request.FaxExtension),
                new Param("faxCountryCode", request.FaxCountryCode),
                new Param("faxMaskFormat", request.FaxMaskFormat),
                new Param("homeAddress", request.HomeAddress),
                new Param("homePhone", request.HomePhone),
                new Param("homeExtension", request.HomeExtension),
                new Param("homeCountryCode", request.HomeCountryCode),
                new Param("homeMaskFormat", request.HomeMaskFormat),
                new Param("alternatePhone", request.AlternatePhone),
                new Param("alternateExtension", request.AlternateExtension),
                new Param("alternateCountryCode", request.AlternateCountryCode),
                new Param("alternateMaskFormat", request.AlternateMaskFormat),
                new Param("pagerPhone", request.PagerPhone),
                new Param("pagerExtension", request.PagerExtension),
                new Param("pagerCountryCode", request.PagerCountryCode),
                new Param("pagerMaskFormat", request.PagerMaskFormat),
                new Param("aemOptOut", request.AemOptOut),
                new Param("aemBounceBack", request.AemBounceBack),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("quickbooksId", request.QuickbooksId),
                new Param("nylasContactId", request.NylasContactId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsContactsContactActWebApiContactsApi>(),
            ContactsPatchContact7296Ff7DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new Contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPostContact03914590Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsContactActWebApiContactsApi> ContactsPostContact03914590(ContactsPostContact03914590Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts"),
            [],
            [new Param("phoneFormat", request.PhoneFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("idStatus", request.IdStatus),
                new Param("isUser", request.IsUser),
                new Param("company", request.Company),
                new Param("department", request.Department),
                new Param("companyID", request.CompanyId),
                new Param("contactType", request.ContactType),
                new Param("namePrefix", request.NamePrefix),
                new Param("firstName", request.FirstName),
                new Param("middleName", request.MiddleName),
                new Param("lastName", request.LastName),
                new Param("nameSuffix", request.NameSuffix),
                new Param("fullName", request.FullName),
                new Param("isFavorite", request.IsFavorite),
                new Param("isImported", request.IsImported),
                new Param("importDate", request.ImportDate),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("lastResults", request.LastResults),
                new Param("lastEmail", request.LastEmail),
                new Param("lastAttempt", request.LastAttempt),
                new Param("lastReach", request.LastReach),
                new Param("lastMeeting", request.LastMeeting),
                new Param("lastLetterSent", request.LastLetterSent),
                new Param("messengerID", request.MessengerId),
                new Param("referredBy", request.ReferredBy),
                new Param("salutation", request.Salutation),
                new Param("jobTitle", request.JobTitle),
                new Param("amaScore", request.AmaScore),
                new Param("emailAddress", request.EmailAddress),
                new Param("altEmailAddress", request.AltEmailAddress),
                new Param("personalEmailAddress", request.PersonalEmailAddress),
                new Param("website", request.Website),
                new Param("birthday", request.Birthday),
                new Param("businessAddress", request.BusinessAddress),
                new Param("businessPhone", request.BusinessPhone),
                new Param("businessExtension", request.BusinessExtension),
                new Param("businessCountryCode", request.BusinessCountryCode),
                new Param("businessMaskFormat", request.BusinessMaskFormat),
                new Param("mobilePhone", request.MobilePhone),
                new Param("mobileExtension", request.MobileExtension),
                new Param("mobileCountryCode", request.MobileCountryCode),
                new Param("mobileMaskFormat", request.MobileMaskFormat),
                new Param("faxPhone", request.FaxPhone),
                new Param("faxExtension", request.FaxExtension),
                new Param("faxCountryCode", request.FaxCountryCode),
                new Param("faxMaskFormat", request.FaxMaskFormat),
                new Param("homeAddress", request.HomeAddress),
                new Param("homePhone", request.HomePhone),
                new Param("homeExtension", request.HomeExtension),
                new Param("homeCountryCode", request.HomeCountryCode),
                new Param("homeMaskFormat", request.HomeMaskFormat),
                new Param("alternatePhone", request.AlternatePhone),
                new Param("alternateExtension", request.AlternateExtension),
                new Param("alternateCountryCode", request.AlternateCountryCode),
                new Param("alternateMaskFormat", request.AlternateMaskFormat),
                new Param("pagerPhone", request.PagerPhone),
                new Param("pagerExtension", request.PagerExtension),
                new Param("pagerCountryCode", request.PagerCountryCode),
                new Param("pagerMaskFormat", request.PagerMaskFormat),
                new Param("aemOptOut", request.AemOptOut),
                new Param("aemBounceBack", request.AemBounceBack),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("quickbooksId", request.QuickbooksId),
                new Param("nylasContactId", request.NylasContactId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsContactsContactActWebApiContactsApi>(),
            ContactsPostContact03914590Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a contact to a specific company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutAssociatedContactsToCompany621Af2E3Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsPutAssociatedContactsToCompany621Af2E3(ContactsPutAssociatedContactsToCompany621Af2E3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-contacts/{contactId}"),
            [new TemplateParam("companyId", request.CompanyId), new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsPutAssociatedContactsToCompany621Af2E3Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a list of contact to a specific company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutAssociatedContactsToCompanyAff2F533Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsPutAssociatedContactsToCompanyAff2F533(ContactsPutAssociatedContactsToCompanyAff2F533Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-contacts"),
            [new TemplateParam("companyId", request.CompanyId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("contacts", request.Contacts)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsPutAssociatedContactsToCompanyAff2F533Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assign the list of contacts to selected group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutAssociatedContactsToGroup4264268CError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsPutAssociatedContactsToGroup4264268C(ContactsPutAssociatedContactsToGroup4264268CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-contacts"),
            [new TemplateParam("groupId", request.GroupId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("contacts", request.Contacts)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsPutAssociatedContactsToGroup4264268CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Assign a contacts to selected group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutAssociatedContactsToGroupF1Ca97F7Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsPutAssociatedContactsToGroupF1Ca97F7(ContactsPutAssociatedContactsToGroupF1Ca97F7Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-contacts/{contactId}"),
            [new TemplateParam("groupId", request.GroupId), new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsPutAssociatedContactsToGroupF1Ca97F7Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a list of contacts to a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutAssociatedContactsToOpportunity098F6405Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsPutAssociatedContactsToOpportunity098F6405(ContactsPutAssociatedContactsToOpportunity098F6405Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-contacts/{contactId}"),
            [
                new TemplateParam("opportunityId", request.OpportunityId),
                new TemplateParam("contactId", request.ContactId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsPutAssociatedContactsToOpportunity098F6405Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a list of contacts to a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutAssociatedContactsToOpportunityC1B26508Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsPutAssociatedContactsToOpportunityC1B26508(ContactsPutAssociatedContactsToOpportunityC1B26508Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-contacts"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("contacts", request.Contacts)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsPutAssociatedContactsToOpportunityC1B26508Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing contact access level accessors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsAccessLevel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutContactAccessors626023E8Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsAccessLevel> ContactsPutContactAccessors626023E8(ContactsPutContactAccessors626023E8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/access"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("type", request.Type), new Param("accessors", request.Accessors)),
            JsonResponse.Create<ActWebApiModelsContactsAccessLevel>(),
            ContactsPutContactAccessors626023E8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutContact9B5285C5Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsContactActWebApiContactsApi> ContactsPutContact9B5285C5(ContactsPutContact9B5285C5Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}"),
            [new TemplateParam("contactId", request.ContactId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("idStatus", request.IdStatus),
                new Param("isUser", request.IsUser),
                new Param("company", request.Company),
                new Param("department", request.Department),
                new Param("companyID", request.CompanyId),
                new Param("contactType", request.ContactType),
                new Param("namePrefix", request.NamePrefix),
                new Param("firstName", request.FirstName),
                new Param("middleName", request.MiddleName),
                new Param("lastName", request.LastName),
                new Param("nameSuffix", request.NameSuffix),
                new Param("fullName", request.FullName),
                new Param("isFavorite", request.IsFavorite),
                new Param("isImported", request.IsImported),
                new Param("importDate", request.ImportDate),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("lastResults", request.LastResults),
                new Param("lastEmail", request.LastEmail),
                new Param("lastAttempt", request.LastAttempt),
                new Param("lastReach", request.LastReach),
                new Param("lastMeeting", request.LastMeeting),
                new Param("lastLetterSent", request.LastLetterSent),
                new Param("messengerID", request.MessengerId),
                new Param("referredBy", request.ReferredBy),
                new Param("salutation", request.Salutation),
                new Param("jobTitle", request.JobTitle),
                new Param("amaScore", request.AmaScore),
                new Param("emailAddress", request.EmailAddress),
                new Param("altEmailAddress", request.AltEmailAddress),
                new Param("personalEmailAddress", request.PersonalEmailAddress),
                new Param("website", request.Website),
                new Param("birthday", request.Birthday),
                new Param("businessAddress", request.BusinessAddress),
                new Param("businessPhone", request.BusinessPhone),
                new Param("businessExtension", request.BusinessExtension),
                new Param("businessCountryCode", request.BusinessCountryCode),
                new Param("businessMaskFormat", request.BusinessMaskFormat),
                new Param("mobilePhone", request.MobilePhone),
                new Param("mobileExtension", request.MobileExtension),
                new Param("mobileCountryCode", request.MobileCountryCode),
                new Param("mobileMaskFormat", request.MobileMaskFormat),
                new Param("faxPhone", request.FaxPhone),
                new Param("faxExtension", request.FaxExtension),
                new Param("faxCountryCode", request.FaxCountryCode),
                new Param("faxMaskFormat", request.FaxMaskFormat),
                new Param("homeAddress", request.HomeAddress),
                new Param("homePhone", request.HomePhone),
                new Param("homeExtension", request.HomeExtension),
                new Param("homeCountryCode", request.HomeCountryCode),
                new Param("homeMaskFormat", request.HomeMaskFormat),
                new Param("alternatePhone", request.AlternatePhone),
                new Param("alternateExtension", request.AlternateExtension),
                new Param("alternateCountryCode", request.AlternateCountryCode),
                new Param("alternateMaskFormat", request.AlternateMaskFormat),
                new Param("pagerPhone", request.PagerPhone),
                new Param("pagerExtension", request.PagerExtension),
                new Param("pagerCountryCode", request.PagerCountryCode),
                new Param("pagerMaskFormat", request.PagerMaskFormat),
                new Param("aemOptOut", request.AemOptOut),
                new Param("aemBounceBack", request.AemBounceBack),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("quickbooksId", request.QuickbooksId),
                new Param("nylasContactId", request.NylasContactId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsContactsContactActWebApiContactsApi>(),
            ContactsPutContact9B5285C5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Duplicate an array of contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutDuplicateContacts5Bfa5E9AError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsPutDuplicateContacts5Bfa5E9A(ContactsPutDuplicateContacts5Bfa5E9ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/duplicate"),
            [],
            [new Param("primaryFields", request.PrimaryFields)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("contacts", request.Contacts)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsPutDuplicateContacts5Bfa5E9AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Duplicate a given contacts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutDuplicateContactsA9B3D92AError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> ContactsPutDuplicateContactsA9B3D92A(ContactsPutDuplicateContactsA9B3D92ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/duplicate"),
            [new TemplateParam("contactId", request.ContactId)],
            [new Param("primaryFields", request.PrimaryFields)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            ContactsPutDuplicateContactsA9B3D92AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutHotLeadSubscription2249F5F4Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsContactActWebApiContactsApi> ContactsPutHotLeadSubscription2249F5F4(ContactsPutHotLeadSubscription2249F5F4Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/hotlead-subscription"),
            [new TemplateParam("contactId", request.ContactId)],
            [new Param("active", request.Active)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsContactsContactActWebApiContactsApi>(),
            ContactsPutHotLeadSubscription2249F5F4Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Contacts put web info 802 BA403
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsAccessLevel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ContactsPutWebInfo802Ba403Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsAccessLevel> ContactsPutWebInfo802Ba403(ContactsPutWebInfo802Ba403Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/webinfo/{id}/HyperLink/{linkId}"),
            [new TemplateParam("id", request.IdTemplate), new TemplateParam("linkId", request.LinkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("href", request.Href)),
            JsonResponse.Create<ActWebApiModelsContactsAccessLevel>(),
            ContactsPutWebInfo802Ba403Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
