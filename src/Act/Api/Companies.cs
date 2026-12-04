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
using Act.Requests.Companies;

namespace Act.Api;

public sealed class Companies
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Companies(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Dissociate a list of companies from a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesDeleteAssociatedCompaniesFromContactE46F5427Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> CompaniesDeleteAssociatedCompaniesFromContactE46F5427(CompaniesDeleteAssociatedCompaniesFromContactE46F5427Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-companies"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("companies", request.Companies)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CompaniesDeleteAssociatedCompaniesFromContactE46F5427Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a company from a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> CompaniesDeleteAssociatedCompaniesFromContactF2Baec23(CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-companies/{companyId}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("companyId", request.CompanyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CompaniesDeleteAssociatedCompaniesFromContactF2Baec23Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a company from a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037(CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-companies/{companyId}"),
            [
                new TemplateParam("opportunityId", request.OpportunityId),
                new TemplateParam("companyId", request.CompanyId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CompaniesDeleteAssociatedCompaniesFromOpportunity5A36C037Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Dissociate a list of companies from a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000(CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-companies"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            FormUrlEncodedRequest.Create(new Param("companies", request.Companies)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CompaniesDeleteAssociatedCompaniesFromOpportunityC7536000Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesDeleteCompanyB5D7C6B0Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> CompaniesDeleteCompanyB5D7C6B0(CompaniesDeleteCompanyB5D7C6B0Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}"),
            [new TemplateParam("companyId", request.CompanyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            CompaniesDeleteCompanyB5D7C6B0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of companies from a specific contact and matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsCompaniesCompany"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesGetAssociatedCompaniesByContact87388C7AError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsCompaniesCompany>> CompaniesGetAssociatedCompaniesByContact87388C7A(CompaniesGetAssociatedCompaniesByContact87388C7ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-companies"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsCompaniesCompany>>(),
            CompaniesGetAssociatedCompaniesByContact87388C7AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of companies from a specific activity and matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsCompaniesCompany"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesGetAssociatedCompaniesFromActivity67Cdae40Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsCompaniesCompany>> CompaniesGetAssociatedCompaniesFromActivity67Cdae40(CompaniesGetAssociatedCompaniesFromActivity67Cdae40Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/activities/{activityId}/associated-companies"),
            [new TemplateParam("activityId", request.ActivityId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsCompaniesCompany>>(),
            CompaniesGetAssociatedCompaniesFromActivity67Cdae40Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of companies from a specific custom entity and matching an (optional)…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsCompaniesCompany"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsCompaniesCompany>> CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475(CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/{entityName}/{id}/associated-companies"),
            [new TemplateParam("entityName", request.EntityName), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsCompaniesCompany>>(),
            CompaniesGetAssociatedCompaniesFromCustomEntity86Bb9475Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// List of companies from a specific opportunity and matching an (optional) OData…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsCompaniesCompany"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsCompaniesCompany>> CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85(CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-companies"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsCompaniesCompany>>(),
            CompaniesGetAssociatedCompaniesFromOpportunity2E5B3F85Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all companies matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsCompaniesCompany"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesGetCompaniesBf3259E6Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsCompaniesCompany>> CompaniesGetCompaniesBf3259E6(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsCompaniesCompany>>(),
            CompaniesGetCompaniesBf3259E6Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a company access levels
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsAccessLevel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesGetCompanyAccessLevelBbd21BbeError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsAccessLevel> CompaniesGetCompanyAccessLevelBbd21Bbe(CompaniesGetCompanyAccessLevelBbd21BbeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/access"),
            [new TemplateParam("companyId", request.CompanyId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsContactsAccessLevel>(),
            CompaniesGetCompanyAccessLevelBbd21BbeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Companies get company divisions E369 E41 D
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsCompaniesSubCompany"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesGetCompanyDivisionsE369E41DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsCompaniesSubCompany>> CompaniesGetCompanyDivisionsE369E41D(CompaniesGetCompanyDivisionsE369E41DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/divisions"),
            [new TemplateParam("companyId", request.CompanyId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsCompaniesSubCompany>>(),
            CompaniesGetCompanyDivisionsE369E41DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get company web information hyperlinks matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsUsersWebInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesGetCompanyWebInfo45513234Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsUsersWebInfo>> CompaniesGetCompanyWebInfo45513234(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/webinfo"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsUsersWebInfo>>(),
            CompaniesGetCompanyWebInfo45513234Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCompaniesCompany"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesGetCompanyAc884Df5Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCompaniesCompany> CompaniesGetCompanyAc884Df5(CompaniesGetCompanyAc884Df5Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}"),
            [new TemplateParam("companyId", request.CompanyId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsCompaniesCompany>(),
            CompaniesGetCompanyAc884Df5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update (partially) an already existing company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCompaniesCompany"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesPatchCompany316D8304Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCompaniesCompany> CompaniesPatchCompany316D8304(CompaniesPatchCompany316D8304Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}"),
            [new TemplateParam("companyId", request.CompanyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("address", request.Address),
                new Param("billingAddress", request.BillingAddress),
                new Param("description", request.Description),
                new Param("division", request.Division),
                new Param("fax", request.Fax),
                new Param("faxExtension", request.FaxExtension),
                new Param("hasDivisions", request.HasDivisions),
                new Param("hierarchyLevel", request.HierarchyLevel),
                new Param("idStatus", request.IdStatus),
                new Param("importDate", request.ImportDate),
                new Param("industry", request.Industry),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("numberOfEmployees", request.NumberOfEmployees),
                new Param("rootParentID", request.RootParentId),
                new Param("parentID", request.ParentId),
                new Param("phone", request.Phone),
                new Param("phoneExtension", request.PhoneExtension),
                new Param("referredBy", request.ReferredBy),
                new Param("region", request.Region),
                new Param("revenue", request.Revenue),
                new Param("shippingAddress", request.ShippingAddress),
                new Param("sicCode", request.SicCode),
                new Param("territory", request.Territory),
                new Param("tickerSymbol", request.TickerSymbol),
                new Param("tollFreePhone", request.TollFreePhone),
                new Param("tollFreeExtension", request.TollFreeExtension),
                new Param("website", request.Website),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsCompaniesCompany>(),
            CompaniesPatchCompany316D8304Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCompaniesCompany"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesPostCompany6941Acd1Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCompaniesCompany> CompaniesPostCompany6941Acd1(CompaniesPostCompany6941Acd1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("address", request.Address),
                new Param("billingAddress", request.BillingAddress),
                new Param("description", request.Description),
                new Param("division", request.Division),
                new Param("fax", request.Fax),
                new Param("faxExtension", request.FaxExtension),
                new Param("hasDivisions", request.HasDivisions),
                new Param("hierarchyLevel", request.HierarchyLevel),
                new Param("idStatus", request.IdStatus),
                new Param("importDate", request.ImportDate),
                new Param("industry", request.Industry),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("numberOfEmployees", request.NumberOfEmployees),
                new Param("rootParentID", request.RootParentId),
                new Param("parentID", request.ParentId),
                new Param("phone", request.Phone),
                new Param("phoneExtension", request.PhoneExtension),
                new Param("referredBy", request.ReferredBy),
                new Param("region", request.Region),
                new Param("revenue", request.Revenue),
                new Param("shippingAddress", request.ShippingAddress),
                new Param("sicCode", request.SicCode),
                new Param("territory", request.Territory),
                new Param("tickerSymbol", request.TickerSymbol),
                new Param("tollFreePhone", request.TollFreePhone),
                new Param("tollFreeExtension", request.TollFreeExtension),
                new Param("website", request.Website),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsCompaniesCompany>(),
            CompaniesPostCompany6941Acd1Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a company to a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContact"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesPutAssociatedCompaniesToContact49B35Db0Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContact>> CompaniesPutAssociatedCompaniesToContact49B35Db0(CompaniesPutAssociatedCompaniesToContact49B35Db0Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-companies/{companyId}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("companyId", request.CompanyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContact>>(),
            CompaniesPutAssociatedCompaniesToContact49B35Db0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a list of companies to a specific contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContact"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesPutAssociatedCompaniesToContactB13F22EfError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContact>> CompaniesPutAssociatedCompaniesToContactB13F22Ef(CompaniesPutAssociatedCompaniesToContactB13F22EfRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/associated-companies"),
            [new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("companies", request.Companies)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContact>>(),
            CompaniesPutAssociatedCompaniesToContactB13F22EfError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a list of companies to a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContact"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContact>> CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2(CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-companies"),
            [new TemplateParam("opportunityId", request.OpportunityId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("companies", request.Companies)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContact>>(),
            CompaniesPutAssociatedCompaniesToOpportunityD1Eda1D2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate a company to a specific opportunity
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContact"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContact>> CompaniesPutAssociatedCompaniesToOpportunityD9F284C2(CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{opportunityId}/associated-companies/{companyId}"),
            [
                new TemplateParam("opportunityId", request.OpportunityId),
                new TemplateParam("companyId", request.CompanyId),
            ],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContact>>(),
            CompaniesPutAssociatedCompaniesToOpportunityD9F284C2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing company access levels accessors
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsAccessLevel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesPutCompanyAccessorsF48F95CaError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsAccessLevel> CompaniesPutCompanyAccessorsF48F95Ca(CompaniesPutCompanyAccessorsF48F95CaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}/access"),
            [new TemplateParam("companyId", request.CompanyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("type", request.Type), new Param("accessors", request.Accessors)),
            JsonResponse.Create<ActWebApiModelsContactsAccessLevel>(),
            CompaniesPutCompanyAccessorsF48F95CaError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Companies put company web info 3631 ACF6
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsAccessLevel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesPutCompanyWebInfo3631Acf6Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsAccessLevel> CompaniesPutCompanyWebInfo3631Acf6(CompaniesPutCompanyWebInfo3631Acf6Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/webinfo/{id}/HyperLink/{linkId}"),
            [new TemplateParam("id", request.IdTemplate), new TemplateParam("linkId", request.LinkId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("href", request.Href)),
            JsonResponse.Create<ActWebApiModelsContactsAccessLevel>(),
            CompaniesPutCompanyWebInfo3631Acf6Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsCompaniesCompany"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompaniesPutCompanyA1350C65Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsCompaniesCompany> CompaniesPutCompanyA1350C65(CompaniesPutCompanyA1350C65Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{companyId}"),
            [new TemplateParam("companyId", request.CompanyId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("address", request.Address),
                new Param("billingAddress", request.BillingAddress),
                new Param("description", request.Description),
                new Param("division", request.Division),
                new Param("fax", request.Fax),
                new Param("faxExtension", request.FaxExtension),
                new Param("hasDivisions", request.HasDivisions),
                new Param("hierarchyLevel", request.HierarchyLevel),
                new Param("idStatus", request.IdStatus),
                new Param("importDate", request.ImportDate),
                new Param("industry", request.Industry),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("numberOfEmployees", request.NumberOfEmployees),
                new Param("rootParentID", request.RootParentId),
                new Param("parentID", request.ParentId),
                new Param("phone", request.Phone),
                new Param("phoneExtension", request.PhoneExtension),
                new Param("referredBy", request.ReferredBy),
                new Param("region", request.Region),
                new Param("revenue", request.Revenue),
                new Param("shippingAddress", request.ShippingAddress),
                new Param("sicCode", request.SicCode),
                new Param("territory", request.Territory),
                new Param("tickerSymbol", request.TickerSymbol),
                new Param("tollFreePhone", request.TollFreePhone),
                new Param("tollFreeExtension", request.TollFreeExtension),
                new Param("website", request.Website),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsCompaniesCompany>(),
            CompaniesPutCompanyA1350C65Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
