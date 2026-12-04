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
using Act.Requests.MetadataInfo;

namespace Act.Api;

public sealed class MetadataInfo
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal MetadataInfo(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an existing drop-down list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoDeleteDropDownList796D9B2DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> MetadataInfoDeleteDropDownList796D9B2D(MetadataInfoDeleteDropDownList796D9B2DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/drop-down/lists/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            MetadataInfoDeleteDropDownList796D9B2DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoDeleteField96Acdbd0Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> MetadataInfoDeleteField96Acdbd0(MetadataInfoDeleteField96Acdbd0Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/{recordType}/fields/{id}"),
            [new TemplateParam("recordType", request.RecordType), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            MetadataInfoDeleteField96Acdbd0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing custom table (custom entity), including any parent-link…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoDeleteTable98A5268EError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> MetadataInfoDeleteTable98A5268E(MetadataInfoDeleteTable98A5268ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/entities/{recordType}"),
            [new TemplateParam("recordType", request.RecordType)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            MetadataInfoDeleteTable98A5268EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all available defined field data types for each Act! record type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataTypeCodesEnumTypes"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetAllowedDataTypesC0Bd5F64Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesEnumTypes>> MetadataInfoGetAllowedDataTypesC0Bd5F64(MetadataInfoGetAllowedDataTypesC0Bd5F64Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/datatypes"),
            [],
            [new Param("recordType", request.RecordType)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataTypeCodesEnumTypes>>(),
            MetadataInfoGetAllowedDataTypesC0Bd5F64Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Refresh metadata cache
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetCacheRefresh2B36A257Error"/> when the server returns an error response.</exception>
    public Task MetadataInfoGetCacheRefresh2B36A257(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/cache-refresh"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            MetadataInfoGetCacheRefresh2B36A257Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get specific drop-down list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataPicklistsDropDownList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetDropDownListE02B587DError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataPicklistsDropDownList> MetadataInfoGetDropDownListE02B587D(MetadataInfoGetDropDownListE02B587DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/drop-down/lists/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsMetaDataPicklistsDropDownList>(),
            MetadataInfoGetDropDownListE02B587DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all drop-down list matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataPicklistsDropDownList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetDropDownLists1C3E17D1Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownList>> MetadataInfoGetDropDownLists1C3E17D1(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/drop-down/lists"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownList>>(),
            MetadataInfoGetDropDownLists1C3E17D1Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets a specific drop-down pick list item
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataPicklistsDropDownPickListItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetDropDownPickListItemC1E8E2A4Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataPicklistsDropDownPickListItem> MetadataInfoGetDropDownPickListItemC1E8E2A4(MetadataInfoGetDropDownPickListItemC1E8E2A4Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/drop-down/lists/{list}/items/{item}"),
            [new TemplateParam("list", request.List), new TemplateParam("item", request.Item)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>(),
            MetadataInfoGetDropDownPickListItemC1E8E2A4Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all drop-down pick list item(s)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataPicklistsDropDownPickListItem"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetDropDownPickListItems452A074FError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>> MetadataInfoGetDropDownPickListItems452A074F(MetadataInfoGetDropDownPickListItems452A074FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/drop-down/lists/{list}/items"),
            [new TemplateParam("list", request.List)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataPicklistsDropDownPickListItem>>(),
            MetadataInfoGetDropDownPickListItems452A074FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all entity matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataSchemaColumn"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetEntities76Edef77Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataSchemaColumn>> MetadataInfoGetEntities76Edef77(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/entities"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataSchemaColumn>>(),
            MetadataInfoGetEntities76Edef77Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataSchemaColumn"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetField43A47Ef1Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataSchemaColumn> MetadataInfoGetField43A47Ef1(MetadataInfoGetField43A47Ef1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/{recordType}/fields/{id}"),
            [new TemplateParam("recordType", request.RecordType), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsMetaDataSchemaColumn>(),
            MetadataInfoGetField43A47Ef1Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all fields matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataSchemaColumn"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetField76332063Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataSchemaColumn> MetadataInfoGetField76332063(MetadataInfoGetField76332063Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/fields"),
            [],
            [new Param("showAll", request.ShowAll)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsMetaDataSchemaColumn>(),
            MetadataInfoGetField76332063Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataSchemaColumn"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetField92E2951AError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataSchemaColumn> MetadataInfoGetField92E2951A(MetadataInfoGetField92E2951ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/fields/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsMetaDataSchemaColumn>(),
            MetadataInfoGetField92E2951AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all fields matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataSchemaColumn"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetFields387Ca408Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataSchemaColumn>> MetadataInfoGetFields387Ca408(MetadataInfoGetFields387Ca408Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/{recordType}/fields"),
            [new TemplateParam("recordType", request.RecordType)],
            [new Param("showAll", request.ShowAll)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataSchemaColumn>>(),
            MetadataInfoGetFields387Ca408Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get specific pick list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataPicklistsPickList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetPicklist0Eaac225Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataPicklistsPickList> MetadataInfoGetPicklist0Eaac225(MetadataInfoGetPicklist0Eaac225Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/{recordType}/picklists/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("recordType", request.RecordType)],
            [new Param("showAll", request.ShowAll)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsMetaDataPicklistsPickList>(),
            MetadataInfoGetPicklist0Eaac225Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all pick list matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMetaDataPicklistsPickList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoGetPicklists8295Bdc6Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMetaDataPicklistsPickList>> MetadataInfoGetPicklists8295Bdc6(MetadataInfoGetPicklists8295Bdc6Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/{recordType}/picklists"),
            [new TemplateParam("recordType", request.RecordType)],
            [new Param("showAll", request.ShowAll)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMetaDataPicklistsPickList>>(),
            MetadataInfoGetPicklists8295Bdc6Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Refresh metadata cache
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoPostCacheRefreshD813A0E2Error"/> when the server returns an error response.</exception>
    public Task MetadataInfoPostCacheRefreshD813A0E2(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/cache-refresh"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            VoidResponse.Instance,
            MetadataInfoPostCacheRefreshD813A0E2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new drop-down list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataPicklistsDropDownList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoPostDropDownList15B36751Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataPicklistsDropDownList> MetadataInfoPostDropDownList15B36751(MetadataInfoPostDropDownList15B36751Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/drop-down/lists"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("name", request.Name),
                new Param("type", request.Type),
                new Param("description", request.Description),
                new Param("isEditable", request.IsEditable),
                new Param("isAutoInsert", request.IsAutoInsert),
                new Param("items", request.Items)),
            JsonResponse.Create<ActWebApiModelsMetaDataPicklistsDropDownList>(),
            MetadataInfoPostDropDownList15B36751Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataSchemaNewColumn"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoPostFieldAd1Fa9C5Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataSchemaNewColumn> MetadataInfoPostFieldAd1Fa9C5(MetadataInfoPostFieldAd1Fa9C5Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/{recordType}/fields"),
            [new TemplateParam("recordType", request.RecordType)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("name", request.Name),
                new Param("type", request.Type),
                new Param("length", request.Length),
                new Param("precision", request.Precision),
                new Param("scale", request.Scale),
                new Param("defaultValue", request.DefaultValue),
                new Param("fieldFormat", request.FieldFormat),
                new Param("isPrimary", request.IsPrimary),
                new Param("isAllowBlank", request.IsAllowBlank),
                new Param("isTracked", request.IsTracked),
                new Param("changeEvent", request.ChangeEvent),
                new Param("enterEvent", request.EnterEvent),
                new Param("leaveEvent", request.LeaveEvent),
                new Param("picklist", request.Picklist),
                new Param("calculated", request.Calculated)),
            JsonResponse.Create<ActWebApiModelsMetaDataSchemaNewColumn>(),
            MetadataInfoPostFieldAd1Fa9C5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new custom table (custom entity), optionally linked to parent entities
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataSchemaEntity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoPostTable6Abdbd3AError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataSchemaEntity> MetadataInfoPostTable6Abdbd3A(MetadataInfoPostTable6Abdbd3ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/entities"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("name", request.Name),
                new Param("displayName", request.DisplayName),
                new Param("description", request.Description),
                new Param("isDefineField", request.IsDefineField),
                new Param("parentEntities", request.ParentEntities)),
            JsonResponse.Create<ActWebApiModelsMetaDataSchemaEntity>(),
            MetadataInfoPostTable6Abdbd3AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing drop-down list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataPicklistsDropDownList"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoPutDropDownList235230B0Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataPicklistsDropDownList> MetadataInfoPutDropDownList235230B0(MetadataInfoPutDropDownList235230B0Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/drop-down/lists/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("type", request.Type),
                new Param("isEditable", request.IsEditable),
                new Param("isAutoInsert", request.IsAutoInsert),
                new Param("description", request.Description),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("items", request.Items)),
            JsonResponse.Create<ActWebApiModelsMetaDataPicklistsDropDownList>(),
            MetadataInfoPutDropDownList235230B0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing field
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMetaDataSchemaColumn"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MetadataInfoPutFieldE8Fc57AbError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMetaDataSchemaColumn> MetadataInfoPutFieldE8Fc57Ab(MetadataInfoPutFieldE8Fc57AbRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/metadata/{recordType}/fields/{id}"),
            [new TemplateParam("id", request.IdTemplate), new TemplateParam("recordType", request.RecordTypeTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("columnName", request.ColumnName),
                new Param("recordType", request.RecordType),
                new Param("aliasName", request.AliasName),
                new Param("columnType", request.ColumnType),
                new Param("displayName", request.DisplayName),
                new Param("tableName", request.TableName),
                new Param("type", request.Type),
                new Param("dataType", request.DataType),
                new Param("virtualId", request.VirtualId),
                new Param("virtualType", request.VirtualType),
                new Param("virtualObject", request.VirtualObject),
                new Param("virtualField", request.VirtualField),
                new Param("length", request.Length),
                new Param("minimumLength", request.MinimumLength),
                new Param("precision", request.Precision),
                new Param("scale", request.Scale),
                new Param("minValue", request.MinValue),
                new Param("maxValue", request.MaxValue),
                new Param("defaultValue", request.DefaultValue),
                new Param("fieldFormat", request.FieldFormat),
                new Param("formula", request.Formula),
                new Param("calcDisplay", request.CalcDisplay),
                new Param("isAllowBlank", request.IsAllowBlank),
                new Param("isCustom", request.IsCustom),
                new Param("isDefinedField", request.IsDefinedField),
                new Param("isDisplayed", request.IsDisplayed),
                new Param("isNullable", request.IsNullable),
                new Param("isPrimary", request.IsPrimary),
                new Param("isProtected", request.IsProtected),
                new Param("isReadOnly", request.IsReadOnly),
                new Param("isTracked", request.IsTracked),
                new Param("isVirtual", request.IsVirtual),
                new Param("createDate", request.CreateDate),
                new Param("editDate", request.EditDate),
                new Param("changeEvent", request.ChangeEvent),
                new Param("enterEvent", request.EnterEvent),
                new Param("leaveEvent", request.LeaveEvent),
                new Param("picklist", request.Picklist)),
            JsonResponse.Create<ActWebApiModelsMetaDataSchemaColumn>(),
            MetadataInfoPutFieldE8Fc57AbError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
