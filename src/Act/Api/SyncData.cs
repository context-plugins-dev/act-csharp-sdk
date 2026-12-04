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
using Act.Requests.SyncData;

namespace Act.Api;

public sealed class SyncData
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal SyncData(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Refresh email integration cache for current user
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SyncDataPostRefreshEmailIntegarionCache480299E9Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> SyncDataPostRefreshEmailIntegarionCache480299E9(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/email-integration-cache-refresh"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            SyncDataPostRefreshEmailIntegarionCache480299E9Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get contacts identifiers by business emails
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SyncDataPostSearchContactsByBusinessEmail094Fd90DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, string>> SyncDataPostSearchContactsByBusinessEmail094Fd90D(SyncDataPostSearchContactsByBusinessEmail094Fd90DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/sync-data/search-contacts-by-business-email"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyDictionary<string, string>>(),
            SyncDataPostSearchContactsByBusinessEmail094Fd90DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Find existed calendar identifiers with related external ids
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsSyncDataActivitySyncInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SyncDataPostSearchSyncedCalendarUidsAc7119F4Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsSyncDataActivitySyncInfo>> SyncDataPostSearchSyncedCalendarUidsAc7119F4(SyncDataPostSearchSyncedCalendarUidsAc7119F4Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/sync-data/search-synced-calendar-uids"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsSyncDataActivitySyncInfo>>(),
            SyncDataPostSearchSyncedCalendarUidsAc7119F4Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Find existed identifiers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SyncDataPostSearchSyncedExternalId8F2C702DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<string>> SyncDataPostSearchSyncedExternalId8F2C702D(SyncDataPostSearchSyncedExternalId8F2C702DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/sync-data/search-synced-external-ids"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<IReadOnlyList<string>>(),
            SyncDataPostSearchSyncedExternalId8F2C702DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
