using System;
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
using Act.Requests.Geographics;

namespace Act.Api;

public sealed class Geographics
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Geographics(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete the phone number mask
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GeographicsDeletePhoneMask6E1968FcError"/> when the server returns an error response.</exception>
    public Task GeographicsDeletePhoneMask6E1968Fc(GeographicsDeletePhoneMask6E1968FcRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/geographics/phonenumber/masks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GeographicsDeletePhoneMask6E1968FcError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all geolocation codes for a given contact
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsGeographicsContactCountByLocation"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GeographicsGetContactGeolocations88Fa78BaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsGeographicsContactCountByLocation>> GeographicsGetContactGeolocations88Fa78Ba(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/geographics/contact-geolocation"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsGeographicsContactCountByLocation>>(),
            GeographicsGetContactGeolocations88Fa78BaError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all countries with phone format masks matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsGeographicsCountry"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GeographicsGetCountries36346831Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsGeographicsCountry>> GeographicsGetCountries36346831(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/geographics/phonenumber/countries"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsGeographicsCountry>>(),
            GeographicsGetCountries36346831Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all phone format mask matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsGeographicsMask"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GeographicsGetPhoneFormatsDf3Dde31Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsGeographicsMask>> GeographicsGetPhoneFormatsDf3Dde31(GeographicsGetPhoneFormatsDf3Dde31Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/geographics/phonenumber/masks"),
            [],
            [new Param("refresh", request.Refresh)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsGeographicsMask>>(),
            GeographicsGetPhoneFormatsDf3Dde31Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Set the phone number mask to be the default
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsGeographicsMask"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GeographicsPutDefaultPhoneMaskB645F864Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsGeographicsMask> GeographicsPutDefaultPhoneMaskB645F864(GeographicsPutDefaultPhoneMaskB645F864Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/geographics/phonenumber/default-masks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsGeographicsMask>(),
            GeographicsPutDefaultPhoneMaskB645F864Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
