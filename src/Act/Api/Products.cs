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
using Act.Requests.Products;

namespace Act.Api;

public sealed class Products
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Products(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an existing product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ProductsDelete8Eb4A086Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ProductsDelete8Eb4A086(ProductsDelete8Eb4A086Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Products/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ProductsDelete8Eb4A086Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsProductsProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ProductsGet00075A29Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsProductsProduct> ProductsGet00075A29(ProductsGet00075A29Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Products/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsProductsProduct>(),
            ProductsGet00075A29Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all products matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsProductsProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ProductsGetC9A89283Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsProductsProduct>> ProductsGetC9A89283(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Products"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsProductsProduct>>(),
            ProductsGetC9A89283Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an already existing product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsProductsProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ProductsPatch779E4Af5Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsProductsProduct> ProductsPatch779E4Af5(ProductsPatch779E4Af5Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Products/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("cost", request.Cost),
                new Param("createDate", request.CreateDate),
                new Param("editDate", request.EditDate),
                new Param("itemNumber", request.ItemNumber),
                new Param("price", request.Price)),
            JsonResponse.Create<ActWebApiModelsProductsProduct>(),
            ProductsPatch779E4Af5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsProductsProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ProductsPost37Ad3De4Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsProductsProduct> ProductsPost37Ad3De4(ProductsPost37Ad3De4Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Products"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("cost", request.Cost),
                new Param("createDate", request.CreateDate),
                new Param("editDate", request.EditDate),
                new Param("itemNumber", request.ItemNumber),
                new Param("price", request.Price)),
            JsonResponse.Create<ActWebApiModelsProductsProduct>(),
            ProductsPost37Ad3De4Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsProductsProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ProductsPut90182304Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsProductsProduct> ProductsPut90182304(ProductsPut90182304Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/Products/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("cost", request.Cost),
                new Param("createDate", request.CreateDate),
                new Param("editDate", request.EditDate),
                new Param("itemNumber", request.ItemNumber),
                new Param("price", request.Price)),
            JsonResponse.Create<ActWebApiModelsProductsProduct>(),
            ProductsPut90182304Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
