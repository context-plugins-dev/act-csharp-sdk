using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Act.Core;
using Act.Core.Authentication;
using Act.Core.ErrorResponse;
using Act.Core.Exceptions;
using Act.Core.Models;
using Act.Core.Request;
using Act.Core.Response;
using Act.Errors;
using Act.Models;
using Act.Requests.Opportunities;

namespace Act.Api;

public sealed class Opportunities
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Opportunities(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Dissociate a list of opportunities from a specific company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2(OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-opportunities"),
            [new TemplateParam("companyId", request.CompanyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("opportunities", request.Opportunities)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OpportunitiesDeleteAssociatedOpportunitiesFromCompany041429A2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate an opportunity from a specific company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28F(OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-opportunities/{opportunityId}"),
            [
                new TemplateParam("companyId", request.CompanyId),
                new TemplateParam("opportunityId", request.OpportunityId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OpportunitiesDeleteAssociatedOpportunitiesFromCompanyDbeae28FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate an opportunity from a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219C(OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-opportunities/{opportunityId}"),
            [
                new TemplateParam("contactId", request.ContactId),
                new TemplateParam("opportunityId", request.OpportunityId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OpportunitiesDeleteAssociatedOpportunitiesFromContact5C2F219CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a list of opportunities from a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205(OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-opportunities"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("opportunities", request.Opportunities)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OpportunitiesDeleteAssociatedOpportunitiesFromContact73Bca205Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a list of opportunities from a specific group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409(OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-opportunities"),
            [new TemplateParam("groupId", request.GroupId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("opportunities", request.Opportunities)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesDeleteAssociatedOpportunitiesFromGroup83F48409Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate an opportunity from a specific group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315Ea(OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-opportunities/{opportunityId}"),
            [new TemplateParam("groupId", request.GroupId), new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesDeleteAssociatedOpportunitiesFromGroupFdc315EaError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a specific opportunity process
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesDeleteOpportunityProcess97684F2CError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OpportunitiesDeleteOpportunityProcess97684F2C(OpportunitiesDeleteOpportunityProcess97684F2CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/processes/{processId}"),
            [new TemplateParam("processId", request.ProcessId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OpportunitiesDeleteOpportunityProcess97684F2CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a specific opportunity product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesDeleteOpportunityProduct82B0765DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OpportunitiesDeleteOpportunityProduct82B0765D(OpportunitiesDeleteOpportunityProduct82B0765DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/products/{productId}"),
            [
                new TemplateParam("opportunityId", request.OpportunityId),
                new TemplateParam("productId", request.ProductId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OpportunitiesDeleteOpportunityProduct82B0765DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a specific opportunity stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesDeleteOpportunityStageFbc359AeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OpportunitiesDeleteOpportunityStageFbc359Ae(OpportunitiesDeleteOpportunityStageFbc359AeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/stages/{stageId}"),
            [new TemplateParam("stageId", request.StageId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OpportunitiesDeleteOpportunityStageFbc359AeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesDeleteOpportunityC205C3A0Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OpportunitiesDeleteOpportunityC205C3A0(OpportunitiesDeleteOpportunityC205C3A0Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            OpportunitiesDeleteOpportunityC205C3A0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of opportunities from a specific company and matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4Cf(OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-opportunities"),
            [new TemplateParam("companyId", request.CompanyId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesGetAssociatedOpportunitiesFromCompanyD898E4CfError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of opportunities from a specific contact and matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesGetAssociatedOpportunitiesFromContactDfc33Eae(OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-opportunities"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesGetAssociatedOpportunitiesFromContactDfc33EaeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of opportunities from a specific custom entity and matching an (optional)…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5(OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/{entityName}/{id}/associated-opportunities"),
            [new TemplateParam("entityName", request.EntityName), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesGetAssociatedOpportunitiesFromCustomEntityCaf7B8D5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of opportunities from a specific group and matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8(OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-opportunities"),
            [new TemplateParam("groupId", request.GroupId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesGetAssociatedOpportunitiesFromGroupFdd26Ab8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Converts an OData filter query into criteria JSON for use with dynamic list…
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> OpportunitiesGetLookupBee648B9(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/lookup"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all opportunity matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunitiesDc941A41Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesGetOpportunitiesDc941A41(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesGetOpportunitiesDc941A41Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all opportunity access levels matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsAccessLevel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunityAccessLevel8D67555DError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsAccessLevel> OpportunitiesGetOpportunityAccessLevel8D67555D(OpportunitiesGetOpportunityAccessLevel8D67555DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/access"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsContactsAccessLevel>(),
            OpportunitiesGetOpportunityAccessLevel8D67555DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a list of opportunities matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunityListCda0Cd53Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesGetOpportunityListCda0Cd53(OpportunitiesGetOpportunityListCda0Cd53Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity-lists"),
            [],
            [new Param("ids", request.Ids)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesGetOpportunityListCda0Cd53Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a opportunity process
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunityProcessD2Caf9EeError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi> OpportunitiesGetOpportunityProcessD2Caf9Ee(OpportunitiesGetOpportunityProcessD2Caf9EeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/processes/{processId}"),
            [new TemplateParam("processId", request.ProcessId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi>(),
            OpportunitiesGetOpportunityProcessD2Caf9EeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all processes matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunityProcesses5865E751Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi>> OpportunitiesGetOpportunityProcesses5865E751(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/processes"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi>>(),
            OpportunitiesGetOpportunityProcesses5865E751Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all product(s) that are associated with a given opportunity and matching an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunityProductB07Eb976Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesOpportunityProduct> OpportunitiesGetOpportunityProductB07Eb976(OpportunitiesGetOpportunityProductB07Eb976Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/products/{productId}"),
            [
                new TemplateParam("opportunityId", request.OpportunityId),
                new TemplateParam("productId", request.ProductId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsOpportunitiesOpportunityProduct>(),
            OpportunitiesGetOpportunityProductB07Eb976Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all product(s) that are associated with a given opportunity and matching an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunityProducts8E133CeeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityProduct>> OpportunitiesGetOpportunityProducts8E133Cee(OpportunitiesGetOpportunityProducts8E133CeeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/products"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityProduct>>(),
            OpportunitiesGetOpportunityProducts8E133CeeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets a stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunityStageAcc53B3AError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi> OpportunitiesGetOpportunityStageAcc53B3A(OpportunitiesGetOpportunityStageAcc53B3ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/stages/{stageId}"),
            [new TemplateParam("stageId", request.StageId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>(),
            OpportunitiesGetOpportunityStageAcc53B3AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all stages for a given process and matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunityStagesByProcessB86A73FeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>> OpportunitiesGetOpportunityStagesByProcessB86A73Fe(OpportunitiesGetOpportunityStagesByProcessB86A73FeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/processes/{processId}/stages"),
            [new TemplateParam("processId", request.ProcessId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>>(),
            OpportunitiesGetOpportunityStagesByProcessB86A73FeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all stages matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunityStages6D9C2133Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>> OpportunitiesGetOpportunityStages6D9C2133(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/stages"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>>(),
            OpportunitiesGetOpportunityStages6D9C2133Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesGetOpportunityE0756909Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi> OpportunitiesGetOpportunityE0756909(OpportunitiesGetOpportunityE0756909Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>(),
            OpportunitiesGetOpportunityE0756909Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an already existing process
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPatchOpportunityProcess06A5Ec19Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi> OpportunitiesPatchOpportunityProcess06A5Ec19(OpportunitiesPatchOpportunityProcess06A5Ec19Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/processes/{processId}"),
            [new TemplateParam("processId", request.ProcessId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("status", request.Status),
                new Param("stagesCount", request.StagesCount),
                new Param("stages", request.Stages)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi>(),
            OpportunitiesPatchOpportunityProcess06A5Ec19Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an already existing opportunity product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPatchOpportunityProduct647E55BbError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesOpportunityProduct> OpportunitiesPatchOpportunityProduct647E55Bb(OpportunitiesPatchOpportunityProduct647E55BbRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/products/{productId}"),
            [
                new TemplateParam("opportunityId", request.OpportunityIdTemplate),
                new TemplateParam("productId", request.ProductIdTemplate),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("cost", request.Cost),
                new Param("createDate", request.CreateDate),
                new Param("discount", request.Discount),
                new Param("discountPrice", request.DiscountPrice),
                new Param("editDate", request.EditDate),
                new Param("itemNumber", request.ItemNumber),
                new Param("opportunityID", request.OpportunityId),
                new Param("price", request.Price),
                new Param("productID", request.ProductId),
                new Param("quantity", request.Quantity),
                new Param("type", request.Type),
                new Param("total", request.Total),
                new Param("isQuickbooksProduct", request.IsQuickbooksProduct),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesOpportunityProduct>(),
            OpportunitiesPatchOpportunityProduct647E55BbError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an already existing stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPatchOpportunityStage33Fd1F55Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi> OpportunitiesPatchOpportunityStage33Fd1F55(OpportunitiesPatchOpportunityStage33Fd1F55Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/stages/{stageId}"),
            [new TemplateParam("stageId", request.StageId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("probability", request.Probability),
                new Param("number", request.Number),
                new Param("process", request.Process)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>(),
            OpportunitiesPatchOpportunityStage33Fd1F55Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an already existing opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPatchOpportunity254E3997Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi> OpportunitiesPatchOpportunity254E3997(OpportunitiesPatchOpportunity254E3997Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("actualCloseDate", request.ActualCloseDate),
                new Param("companies", request.Companies),
                new Param("competitor", request.Competitor),
                new Param("contactNames", request.ContactNames),
                new Param("contacts", request.Contacts),
                new Param("creator", request.Creator),
                new Param("daysOpen", request.DaysOpen),
                new Param("daysInStage", request.DaysInStage),
                new Param("estimatedCloseDate", request.EstimatedCloseDate),
                new Param("stageStartDate", request.StageStartDate),
                new Param("grossMargin", request.GrossMargin),
                new Param("groups", request.Groups),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("openDate", request.OpenDate),
                new Param("probability", request.Probability),
                new Param("productTotal", request.ProductTotal),
                new Param("product", request.Product),
                new Param("reason", request.Reason),
                new Param("source", request.Source),
                new Param("sourceId", request.SourceId),
                new Param("stage", request.Stage),
                new Param("status", request.Status),
                new Param("statusName", request.StatusName),
                new Param("importDate", request.ImportDate),
                new Param("totalPerCompany", request.TotalPerCompany),
                new Param("totalPerContact", request.TotalPerContact),
                new Param("totalPerGroup", request.TotalPerGroup),
                new Param("weightedTotal", request.WeightedTotal),
                new Param("quickbooksInvoiceId", request.QuickbooksInvoiceId),
                new Param("relatedEntitiesResolver", request.RelatedEntitiesResolver),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>(),
            OpportunitiesPatchOpportunity254E3997Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new process
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesProcessRequest"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPostOpportunityProcess4F592A0CError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesProcessRequest> OpportunitiesPostOpportunityProcess4F592A0C(OpportunitiesPostOpportunityProcess4F592A0CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/processes"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("name", request.Name),
                new Param("status", request.Status),
                new Param("description", request.Description),
                new Param("stages", request.Stages)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesProcessRequest>(),
            OpportunitiesPostOpportunityProcess4F592A0CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new Opportunity Product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPostOpportunityProduct128Dc173Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesOpportunityProduct> OpportunitiesPostOpportunityProduct128Dc173(OpportunitiesPostOpportunityProduct128Dc173Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/products"),
            [new TemplateParam("opportunityId", request.OpportunityIdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("cost", request.Cost),
                new Param("createDate", request.CreateDate),
                new Param("discount", request.Discount),
                new Param("discountPrice", request.DiscountPrice),
                new Param("editDate", request.EditDate),
                new Param("itemNumber", request.ItemNumber),
                new Param("opportunityID", request.OpportunityId),
                new Param("price", request.Price),
                new Param("productID", request.ProductId),
                new Param("quantity", request.Quantity),
                new Param("type", request.Type),
                new Param("total", request.Total),
                new Param("isQuickbooksProduct", request.IsQuickbooksProduct),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesOpportunityProduct>(),
            OpportunitiesPostOpportunityProduct128Dc173Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new Stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPostOpportunityStageB14F6438Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi> OpportunitiesPostOpportunityStageB14F6438(OpportunitiesPostOpportunityStageB14F6438Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/processes/{processId}/stages"),
            [new TemplateParam("processId", request.ProcessId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("probability", request.Probability),
                new Param("number", request.Number)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>(),
            OpportunitiesPostOpportunityStageB14F6438Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new Opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPostOpportunityA5Efcd6EError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi> OpportunitiesPostOpportunityA5Efcd6E(OpportunitiesPostOpportunityA5Efcd6ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("actualCloseDate", request.ActualCloseDate),
                new Param("companies", request.Companies),
                new Param("competitor", request.Competitor),
                new Param("contactNames", request.ContactNames),
                new Param("contacts", request.Contacts),
                new Param("creator", request.Creator),
                new Param("daysOpen", request.DaysOpen),
                new Param("daysInStage", request.DaysInStage),
                new Param("estimatedCloseDate", request.EstimatedCloseDate),
                new Param("stageStartDate", request.StageStartDate),
                new Param("grossMargin", request.GrossMargin),
                new Param("groups", request.Groups),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("openDate", request.OpenDate),
                new Param("probability", request.Probability),
                new Param("productTotal", request.ProductTotal),
                new Param("product", request.Product),
                new Param("reason", request.Reason),
                new Param("source", request.Source),
                new Param("sourceId", request.SourceId),
                new Param("stage", request.Stage),
                new Param("status", request.Status),
                new Param("statusName", request.StatusName),
                new Param("importDate", request.ImportDate),
                new Param("totalPerCompany", request.TotalPerCompany),
                new Param("totalPerContact", request.TotalPerContact),
                new Param("totalPerGroup", request.TotalPerGroup),
                new Param("weightedTotal", request.WeightedTotal),
                new Param("quickbooksInvoiceId", request.QuickbooksInvoiceId),
                new Param("relatedEntitiesResolver", request.RelatedEntitiesResolver),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>(),
            OpportunitiesPostOpportunityA5Efcd6EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a list of opportunities to a specific company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979(OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-opportunities"),
            [new TemplateParam("companyId", request.CompanyId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("opportunities", request.Opportunities)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesPutAssociatedOpportunitiesToCompany9E6C3979Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate an opportunity to a specific company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2(OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/associated-opportunities/{opportunityId}"),
            [
                new TemplateParam("companyId", request.CompanyId),
                new TemplateParam("opportunityId", request.OpportunityId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesPutAssociatedOpportunitiesToCompanyB42852B2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate an opportunity to a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutAssociatedOpportunitiesToContact11F1253CError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesPutAssociatedOpportunitiesToContact11F1253C(OpportunitiesPutAssociatedOpportunitiesToContact11F1253CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-opportunities/{opportunityId}"),
            [
                new TemplateParam("contactId", request.ContactId),
                new TemplateParam("opportunityId", request.OpportunityId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesPutAssociatedOpportunitiesToContact11F1253CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a list of opportunities to a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutAssociatedOpportunitiesToContactA692E128Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesPutAssociatedOpportunitiesToContactA692E128(OpportunitiesPutAssociatedOpportunitiesToContactA692E128Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-opportunities"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("opportunities", request.Opportunities)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesPutAssociatedOpportunitiesToContactA692E128Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a list of opportunities to a specific group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015(OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-opportunities"),
            [new TemplateParam("groupId", request.GroupId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("opportunities", request.Opportunities)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesPutAssociatedOpportunitiesToGroup1Af6F015Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate an opportunity to a specific group
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>> OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251D(OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{groupId}/associated-opportunities/{opportunityId}"),
            [new TemplateParam("groupId", request.GroupId), new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>>(),
            OpportunitiesPutAssociatedOpportunitiesToGroup5Bc8251DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing opportunity access levels accessors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsAccessLevel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutOpportunityAccessors9206D7E6Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsAccessLevel> OpportunitiesPutOpportunityAccessors9206D7E6(OpportunitiesPutOpportunityAccessors9206D7E6Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/access"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("type", request.Type), new Param("accessors", request.Accessors)),
            JsonResponse.Create<ActWebApiModelsContactsAccessLevel>(),
            OpportunitiesPutOpportunityAccessors9206D7E6Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing process
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutOpportunityProcess2391CbffError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi> OpportunitiesPutOpportunityProcess2391Cbff(OpportunitiesPutOpportunityProcess2391CbffRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/processes/{processId}"),
            [new TemplateParam("processId", request.ProcessId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("status", request.Status),
                new Param("stagesCount", request.StagesCount),
                new Param("stages", request.Stages)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesProcessActWebApiOpportunitiesApi>(),
            OpportunitiesPutOpportunityProcess2391CbffError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutOpportunityProduct9E7Ea7C6Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesOpportunityProduct> OpportunitiesPutOpportunityProduct9E7Ea7C6(OpportunitiesPutOpportunityProduct9E7Ea7C6Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/products/{productId}"),
            [
                new TemplateParam("opportunityId", request.OpportunityIdTemplate),
                new TemplateParam("productId", request.ProductIdTemplate),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("cost", request.Cost),
                new Param("createDate", request.CreateDate),
                new Param("discount", request.Discount),
                new Param("discountPrice", request.DiscountPrice),
                new Param("editDate", request.EditDate),
                new Param("itemNumber", request.ItemNumber),
                new Param("opportunityID", request.OpportunityId),
                new Param("price", request.Price),
                new Param("productID", request.ProductId),
                new Param("quantity", request.Quantity),
                new Param("type", request.Type),
                new Param("total", request.Total),
                new Param("isQuickbooksProduct", request.IsQuickbooksProduct),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesOpportunityProduct>(),
            OpportunitiesPutOpportunityProduct9E7Ea7C6Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutOpportunityStageC1A3196DError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi> OpportunitiesPutOpportunityStageC1A3196D(OpportunitiesPutOpportunityStageC1A3196DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/stages/{stageId}"),
            [new TemplateParam("stageId", request.StageId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("probability", request.Probability),
                new Param("number", request.Number),
                new Param("process", request.Process)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesStageActWebApiOpportunitiesApi>(),
            OpportunitiesPutOpportunityStageC1A3196DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="OpportunitiesPutOpportunityA7A0Ec30Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi> OpportunitiesPutOpportunityA7A0Ec30(OpportunitiesPutOpportunityA7A0Ec30Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("actualCloseDate", request.ActualCloseDate),
                new Param("companies", request.Companies),
                new Param("competitor", request.Competitor),
                new Param("contactNames", request.ContactNames),
                new Param("contacts", request.Contacts),
                new Param("creator", request.Creator),
                new Param("daysOpen", request.DaysOpen),
                new Param("daysInStage", request.DaysInStage),
                new Param("estimatedCloseDate", request.EstimatedCloseDate),
                new Param("stageStartDate", request.StageStartDate),
                new Param("grossMargin", request.GrossMargin),
                new Param("groups", request.Groups),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("openDate", request.OpenDate),
                new Param("probability", request.Probability),
                new Param("productTotal", request.ProductTotal),
                new Param("product", request.Product),
                new Param("reason", request.Reason),
                new Param("source", request.Source),
                new Param("sourceId", request.SourceId),
                new Param("stage", request.Stage),
                new Param("status", request.Status),
                new Param("statusName", request.StatusName),
                new Param("importDate", request.ImportDate),
                new Param("totalPerCompany", request.TotalPerCompany),
                new Param("totalPerContact", request.TotalPerContact),
                new Param("totalPerGroup", request.TotalPerGroup),
                new Param("weightedTotal", request.WeightedTotal),
                new Param("quickbooksInvoiceId", request.QuickbooksInvoiceId),
                new Param("relatedEntitiesResolver", request.RelatedEntitiesResolver),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsOpportunitiesOpportunityActWebApiOpportunitiesApi>(),
            OpportunitiesPutOpportunityA7A0Ec30Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
