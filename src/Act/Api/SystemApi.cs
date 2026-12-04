using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Act.Core;
using Act.Core.Authentication;
using Act.Core.Exceptions;
using Act.Core.Request;
using Act.Core.Response;
using Act.Errors;
using Act.Models;

namespace Act.Api;

public sealed class SystemApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal SystemApi(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get a list of currency symbol from system regional settings
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsDatabaseCurrency"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemGetMultilanguageCurrencies56F2B4EdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsDatabaseCurrency>> SystemGetMultilanguageCurrencies56F2B4Ed(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/multilanguage/currencies"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsDatabaseCurrency>>(),
            SystemGetMultilanguageCurrencies56F2B4EdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deprecated (Please use 'api/multilanguage/currencies/current' instead)
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsDatabaseCurrency"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemGetMultilanguageCurrencyDeprecatedF1F71F04Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsDatabaseCurrency> SystemGetMultilanguageCurrencyDeprecatedF1F71F04(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/multilanguage/currency"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsDatabaseCurrency>(),
            SystemGetMultilanguageCurrencyDeprecatedF1F71F04Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets the configured culture settings for the database
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsDatabaseCurrency"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemGetMultilanguageCurrency403C990DError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsDatabaseCurrency> SystemGetMultilanguageCurrency403C990D(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/multilanguage/currencies/current"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsDatabaseCurrency>(),
            SystemGetMultilanguageCurrency403C990DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets the registered Act!
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUtilitiesLicenseInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemGetSerialNumberD9Ef7725Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUtilitiesLicenseInfo> SystemGetSerialNumberD9Ef7725(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/registration"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsUtilitiesLicenseInfo>(),
            SystemGetSerialNumberD9Ef7725Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets version information for Act! and the Web API
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUtilitiesSystemInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SystemGetVersion2833248CError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUtilitiesSystemInfo> SystemGetVersion2833248C(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/system"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsUtilitiesSystemInfo>(),
            SystemGetVersion2833248CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
