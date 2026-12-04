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
using Act.Requests.Teams;

namespace Act.Api;

public sealed class Teams
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Teams(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an existing team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TeamsDelete271736CaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> TeamsDelete271736Ca(TeamsDelete271736CaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/teams/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            TeamsDelete271736CaError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a team roster
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsUsersUserInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TeamsGetTeamRoster7201F6F3Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsUsersUserInfo>> TeamsGetTeamRoster7201F6F3(TeamsGetTeamRoster7201F6F3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/teams/{teamNameOrId}/roster"),
            [new TemplateParam("teamNameOrId", request.TeamNameOrId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsUsersUserInfo>>(),
            TeamsGetTeamRoster7201F6F3Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsTeamsTeam"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TeamsGet0D2F7Cc7Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsTeamsTeam> TeamsGet0D2F7Cc7(TeamsGet0D2F7Cc7Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/teams/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsTeamsTeam>(),
            TeamsGet0D2F7Cc7Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all teams
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsTeamsTeam"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TeamsGet97F70E6AError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsTeamsTeam>> TeamsGet97F70E6A(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/teams"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsTeamsTeam>>(),
            TeamsGet97F70E6AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Partially update an already existing team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsTeamsTeam"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TeamsPatch90233207Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsTeamsTeam> TeamsPatch90233207(TeamsPatch90233207Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/teams/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("roster", request.Roster)),
            JsonResponse.Create<ActWebApiModelsTeamsTeam>(),
            TeamsPatch90233207Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsTeamsTeam"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TeamsPost80B0D373Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsTeamsTeam> TeamsPost80B0D373(TeamsPost80B0D373Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/teams"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("roster", request.Roster)),
            JsonResponse.Create<ActWebApiModelsTeamsTeam>(),
            TeamsPost80B0D373Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsTeamsTeam"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="TeamsPutDe1E6972Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsTeamsTeam> TeamsPutDe1E6972(TeamsPutDe1E6972Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/teams/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("description", request.Description),
                new Param("roster", request.Roster)),
            JsonResponse.Create<ActWebApiModelsTeamsTeam>(),
            TeamsPutDe1E6972Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
