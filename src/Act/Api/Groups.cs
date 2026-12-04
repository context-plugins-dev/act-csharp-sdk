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
using Act.Requests.Groups;

namespace Act.Api;

public sealed class Groups
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Groups(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Dissociate a list of groups from a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsDeleteAssociatedGroupsFromContactCfef8EdfError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GroupsDeleteAssociatedGroupsFromContactCfef8Edf(GroupsDeleteAssociatedGroupsFromContactCfef8EdfRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-groups"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("groups", request.Groups)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GroupsDeleteAssociatedGroupsFromContactCfef8EdfError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a group from a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsDeleteAssociatedGroupsFromContactD64A54E1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GroupsDeleteAssociatedGroupsFromContactD64A54E1(GroupsDeleteAssociatedGroupsFromContactD64A54E1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-groups/{groupId}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("groupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GroupsDeleteAssociatedGroupsFromContactD64A54E1Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a list of groups from a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsDeleteAssociatedGroupsFromOpportunity4A000B6EError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GroupsDeleteAssociatedGroupsFromOpportunity4A000B6E(GroupsDeleteAssociatedGroupsFromOpportunity4A000B6ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-groups"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("groups", request.Groups)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GroupsDeleteAssociatedGroupsFromOpportunity4A000B6EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a list of groups from a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsDeleteAssociatedGroupsFromOpportunity678469A3Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GroupsDeleteAssociatedGroupsFromOpportunity678469A3(GroupsDeleteAssociatedGroupsFromOpportunity678469A3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-groups/{groupId}"),
            [new TemplateParam("opportunityId", request.OpportunityId), new TemplateParam("groupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GroupsDeleteAssociatedGroupsFromOpportunity678469A3Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsDeleteGroup26D17601Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> GroupsDeleteGroup26D17601(GroupsDeleteGroup26D17601Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}"),
            [new TemplateParam("groupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            GroupsDeleteGroup26D17601Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of groups from a specific contact and matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsGroupsGroup"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsGetAssociatedGroupsFromContact584D5498Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsGroupsGroup>> GroupsGetAssociatedGroupsFromContact584D5498(GroupsGetAssociatedGroupsFromContact584D5498Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-groups"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsGroupsGroup>>(),
            GroupsGetAssociatedGroupsFromContact584D5498Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of groups from a specific custom entity and matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsGroupsGroup"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsGroupsGroup>> GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3(GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/{entityName}/{id}/associated-groups"),
            [new TemplateParam("entityName", request.EntityName), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsGroupsGroup>>(),
            GroupsGetAssociatedGroupsFromCustomEntity2B27D8F3Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of groups from a specific group and matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsGroupsGroup"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsGetAssociatedGroupsFromGroup163D567EError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsGroupsGroup>> GroupsGetAssociatedGroupsFromGroup163D567E(GroupsGetAssociatedGroupsFromGroup163D567ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-groups"),
            [new TemplateParam("groupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsGroupsGroup>>(),
            GroupsGetAssociatedGroupsFromGroup163D567EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of groups from a specific opportunity and matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsGroupsGroup"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsGroupsGroup>> GroupsGetAssociatedGroupsFromOpportunityB7851Ae9(GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-groups"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsGroupsGroup>>(),
            GroupsGetAssociatedGroupsFromOpportunityB7851Ae9Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the dynamic list metadata matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsListsDynamicListMetadata"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsGetDynamicListCriteriaMetadata5F31C879Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsListsDynamicListMetadata>> GroupsGetDynamicListCriteriaMetadata5F31C879(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/dynamic-list/metadata"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsListsDynamicListMetadata>>(),
            GroupsGetDynamicListCriteriaMetadata5F31C879Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the dynamic list operators for a given datatype
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsGetDynamicListCriteriaOperators199Db107Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>> GroupsGetDynamicListCriteriaOperators199Db107(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/dynamic-list/operators"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>>(),
            GroupsGetDynamicListCriteriaOperators199Db107Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the criteria for a dynamic list matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsListsCriteria"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsGetDynamicListCriteria02B7B98DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsListsCriteria>> GroupsGetDynamicListCriteria02B7B98D(GroupsGetDynamicListCriteria02B7B98DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/lists/{listId}/dynamic-criteria"),
            [new TemplateParam("listId", request.ListId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsListsCriteria>>(),
            GroupsGetDynamicListCriteria02B7B98DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all group access levels matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsAccessLevel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsGetGroupAccessLevel907B2362Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsAccessLevel> GroupsGetGroupAccessLevel907B2362(GroupsGetGroupAccessLevel907B2362Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/access"),
            [new TemplateParam("groupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsContactsAccessLevel>(),
            GroupsGetGroupAccessLevel907B2362Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific Group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsGroupsGroup"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsGetGroups99Bf0A48Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsGroupsGroup> GroupsGetGroups99Bf0A48(GroupsGetGroups99Bf0A48Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}"),
            [new TemplateParam("groupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsGroupsGroup>(),
            GroupsGetGroups99Bf0A48Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all groups matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsGroupsGroup"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsGetGroupsDd9B20F4Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsGroupsGroup>> GroupsGetGroupsDd9B20F4(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsGroupsGroup>>(),
            GroupsGetGroupsDd9B20F4Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update (partially) an already existing group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsGroupsGroup"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPatchGroupF19E7730Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsGroupsGroup> GroupsPatchGroupF19E7730(GroupsPatchGroupF19E7730Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}"),
            [new TemplateParam("groupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("contacts", request.Contacts),
                new Param("parentID", request.ParentId),
                new Param("hasSubgroups", request.HasSubgroups),
                new Param("hierarchyLevel", request.HierarchyLevel),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("importDate", request.ImportDate),
                new Param("address", request.Address),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsGroupsGroup>(),
            GroupsPatchGroupF19E7730Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the dynamic list criteria preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsCompaniesCompanyActWebApiGroupsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsCompaniesCompanyActWebApiGroupsApi>> GroupsPostDynamicListCriteriaCompanyPreview192Bfb76(GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/dynamic-list/company-preview"),
            [],
            [new Param("includePrivate", request.IncludePrivate), new Param("dateFormat", request.DateFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsCompaniesCompanyActWebApiGroupsApi>>(),
            GroupsPostDynamicListCriteriaCompanyPreview192Bfb76Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the dynamic list criteria preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiGroupsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPostDynamicListCriteriaContactPreview04388Db5Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>> GroupsPostDynamicListCriteriaContactPreview04388Db5(GroupsPostDynamicListCriteriaContactPreview04388Db5Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/dynamic-list/contact-preview"),
            [],
            [
                new Param("includePrivate", request.IncludePrivate),
                new Param("includeUsers", request.IncludeUsers),
                new Param("dateFormat", request.DateFormat),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>>(),
            GroupsPostDynamicListCriteriaContactPreview04388Db5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the dynamic list criteria preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsGroupsGroup"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsGroupsGroup>> GroupsPostDynamicListCriteriaGroupPreviewC2843Be4(GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/dynamic-list/group-preview"),
            [],
            [new Param("includePrivate", request.IncludePrivate), new Param("dateFormat", request.DateFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsGroupsGroup>>(),
            GroupsPostDynamicListCriteriaGroupPreviewC2843Be4Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the dynamic list criteria preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunity>> GroupsPostDynamicListCriteriaOpportunityPreview29303F6D(GroupsPostDynamicListCriteriaOpportunityPreview29303F6DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/dynamic-list/opportunity-preview"),
            [],
            [new Param("includePrivate", request.IncludePrivate), new Param("dateFormat", request.DateFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunity>>(),
            GroupsPostDynamicListCriteriaOpportunityPreview29303F6DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the dynamic list criteria preview
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiGroupsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPostDynamicListCriteriaPreviewC5992D65Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>> GroupsPostDynamicListCriteriaPreviewC5992D65(GroupsPostDynamicListCriteriaPreviewC5992D65Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/dynamic-list/preview"),
            [],
            [
                new Param("includePrivate", request.IncludePrivate),
                new Param("includeUsers", request.IncludeUsers),
                new Param("dateFormat", request.DateFormat),
            ],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>>(),
            GroupsPostDynamicListCriteriaPreviewC5992D65Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsGroupsGroup"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPostGroup22C1Ba27Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsGroupsGroup> GroupsPostGroup22C1Ba27(GroupsPostGroup22C1Ba27Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("contacts", request.Contacts),
                new Param("parentID", request.ParentId),
                new Param("hasSubgroups", request.HasSubgroups),
                new Param("hierarchyLevel", request.HierarchyLevel),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("importDate", request.ImportDate),
                new Param("address", request.Address),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsGroupsGroup>(),
            GroupsPostGroup22C1Ba27Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a list of groups to a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiGroupsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPutAssociatedGroupsToContactA219AdddError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>> GroupsPutAssociatedGroupsToContactA219Addd(GroupsPutAssociatedGroupsToContactA219AdddRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-groups"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("groups", request.Groups)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>>(),
            GroupsPutAssociatedGroupsToContactA219AdddError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a group to a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiGroupsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPutAssociatedGroupsToContactF74551DaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>> GroupsPutAssociatedGroupsToContactF74551Da(GroupsPutAssociatedGroupsToContactF74551DaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-groups/{groupId}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("groupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>>(),
            GroupsPutAssociatedGroupsToContactF74551DaError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a group to a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiGroupsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6AError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>> GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6A(GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-groups/{groupId}"),
            [new TemplateParam("opportunityId", request.OpportunityId), new TemplateParam("groupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>>(),
            GroupsPutAssociatedGroupsToOpportunity4Ad8Aa6AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a list of groups to a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiGroupsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPutAssociatedGroupsToOpportunity7Bca2FdeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>> GroupsPutAssociatedGroupsToOpportunity7Bca2Fde(GroupsPutAssociatedGroupsToOpportunity7Bca2FdeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-groups"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("groups", request.Groups)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiGroupsApi>>(),
            GroupsPutAssociatedGroupsToOpportunity7Bca2FdeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Edit the criteria for a dynamic list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsListsCriteria"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPutDynamicListCriteria1D93BfebError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsListsCriteria>> GroupsPutDynamicListCriteria1D93Bfeb(GroupsPutDynamicListCriteria1D93BfebRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/lists/{listId}/dynamic-criteria"),
            [new TemplateParam("listId", request.ListId)],
            [new Param("dateFormat", request.DateFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsListsCriteria>>(),
            GroupsPutDynamicListCriteria1D93BfebError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing group access levels accessors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsAccessLevel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPutGroupAccessors2D0Dd7FeError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsAccessLevel> GroupsPutGroupAccessors2D0Dd7Fe(GroupsPutGroupAccessors2D0Dd7FeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/access"),
            [new TemplateParam("groupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("type", request.Type), new Param("accessors", request.Accessors)),
            JsonResponse.Create<ActWebApiModelsContactsAccessLevel>(),
            GroupsPutGroupAccessors2D0Dd7FeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsGroupsGroup"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GroupsPutGroupFeb23D37Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsGroupsGroup> GroupsPutGroupFeb23D37(GroupsPutGroupFeb23D37Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}"),
            [new TemplateParam("groupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("contacts", request.Contacts),
                new Param("parentID", request.ParentId),
                new Param("hasSubgroups", request.HasSubgroups),
                new Param("hierarchyLevel", request.HierarchyLevel),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("importDate", request.ImportDate),
                new Param("address", request.Address),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsGroupsGroup>(),
            GroupsPutGroupFeb23D37Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
