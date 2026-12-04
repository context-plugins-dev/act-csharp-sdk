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
using Act.Requests.Database;

namespace Act.Api;

public sealed class Database
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Database(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an existing database backup file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabaseDeleteDatabaseBackup13928FfbError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DatabaseDeleteDatabaseBackup13928Ffb(DatabaseDeleteDatabaseBackup13928FfbRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/backups/{filename}"),
            [new TemplateParam("filename", request.Filename)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DatabaseDeleteDatabaseBackup13928FfbError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete demo data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabaseDeleteDemoDataE0546Cc6Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DatabaseDeleteDemoDataE0546Cc6(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/demo-data"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DatabaseDeleteDemoDataE0546Cc6Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific database backup file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsDatabaseDatabaseBackupInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabaseGetDatabaseBackupA1F60887Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsDatabaseDatabaseBackupInfo> DatabaseGetDatabaseBackupA1F60887(DatabaseGetDatabaseBackupA1F60887Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/backups/{filename}"),
            [new TemplateParam("filename", request.Filename)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsDatabaseDatabaseBackupInfo>(),
            DatabaseGetDatabaseBackupA1F60887Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all database backup file
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsDatabaseDatabaseBackupInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabaseGetDatabaseBackups202Fe0BbError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsDatabaseDatabaseBackupInfo> DatabaseGetDatabaseBackups202Fe0Bb(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/backups"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsDatabaseDatabaseBackupInfo>(),
            DatabaseGetDatabaseBackups202Fe0BbError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Database get demo data status D1CD9D1F
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabaseGetDemoDataStatusD1Cd9D1FError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DatabaseGetDemoDataStatusD1Cd9D1F(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/demo-data-status"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DatabaseGetDemoDataStatusD1Cd9D1FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the database's lock state
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabaseGetLock1B68F9F3Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DatabaseGetLock1B68F9F3(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/maintenance/lock"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DatabaseGetLock1B68F9F3Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all open connections to the database
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabaseGetOpenSessionsE10D6976Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DatabaseGetOpenSessionsE10D6976(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opened/sessions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DatabaseGetOpenSessionsE10D6976Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new database backup file
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsDatabaseDatabaseBackupUser"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabasePostDatabaseBackupC5Ec02BeError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsDatabaseDatabaseBackupUser> DatabasePostDatabaseBackupC5Ec02Be(DatabasePostDatabaseBackupC5Ec02BeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/backups"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("username", request.Username),
                new Param("password", request.Password)),
            JsonResponse.Create<ActWebApiModelsDatabaseDatabaseBackupUser>(),
            DatabasePostDatabaseBackupC5Ec02BeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new database
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabasePostDatabase2Ebcd826Error"/> when the server returns an error response.</exception>
    public Task DatabasePostDatabase2Ebcd826(DatabasePostDatabase2Ebcd826Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("databaseName", request.DatabaseName),
                new Param("username", request.Username),
                new Param("password", request.Password),
                new Param("shared", request.Shared),
                new Param("currency", request.Currency)),
            VoidResponse.Instance,
            DatabasePostDatabase2Ebcd826Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create demo data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabasePostDemoData8Bc3A811Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DatabasePostDemoData8Bc3A811(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/demo-data"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DatabasePostDemoData8Bc3A811Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Lock or apply pending lock to the database
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsDatabaseLockResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabasePostLock59B1C239Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsDatabaseLockResult> DatabasePostLock59B1C239(DatabasePostLock59B1C239Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/maintenance/lock"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("comments", request.Comments),
                new Param("delayUntilLock", request.DelayUntilLock),
                new Param("reason", request.Reason)),
            JsonResponse.Create<ActWebApiModelsDatabaseLockResult>(),
            DatabasePostLock59B1C239Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Unlock the database
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabasePostUnlock2Cd3Dc88Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> DatabasePostUnlock2Cd3Dc88(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/maintenance/unlock"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            DatabasePostUnlock2Cd3Dc88Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upload a database backup file
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsDatabaseDatabaseBackupUser"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DatabasePutDatabaseBackup7E76A423Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsDatabaseDatabaseBackupUser> DatabasePutDatabaseBackup7E76A423(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/database/backups"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsDatabaseDatabaseBackupUser>(),
            DatabasePutDatabaseBackup7E76A423Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
