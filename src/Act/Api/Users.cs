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
using Act.Requests.Users;

namespace Act.Api;

public sealed class Users
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Users(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Deprecated (Please use Configurations: '/api/analytics/definitions/insight-views…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07(UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/analytics/configurations/view-definitions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UsersDeleteAnalyticConfigurationViewDefinitionsBde9Ad07Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deprecated: Delete an existing user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersDeleteAndContact6643F4AaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UsersDeleteAndContact6643F4Aa(UsersDeleteAndContact6643F4AaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/{id}/contact-info"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UsersDeleteAndContact6643F4AaError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersDelete3C7F08EdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UsersDelete3C7F08Ed(UsersDelete3C7F08EdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("reassignTo", request.ReassignTo), new Param("removeContact", request.RemoveContact)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UsersDelete3C7F08EdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all accessors matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsUsersAccessor"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersGetAccessors17298Fe5Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsUsersAccessor>> UsersGetAccessors17298Fe5(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/accessors"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsUsersAccessor>>(),
            UsersGetAccessors17298Fe5Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deprecated (Please use Configurations: '/api/analytics/definitions/insight-views…
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsConfigurationConfigurationDefinition"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersGetAnalyticConfigurationViewDefinitions3800Da22Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsConfigurationConfigurationDefinition> UsersGetAnalyticConfigurationViewDefinitions3800Da22(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/analytics/configurations/view-definitions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsConfigurationConfigurationDefinition>(),
            UsersGetAnalyticConfigurationViewDefinitions3800Da22Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific permission
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersPermission"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersGetAvailablePermissions784083AfError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersPermission> UsersGetAvailablePermissions784083Af(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/permissions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsUsersPermission>(),
            UsersGetAvailablePermissions784083AfError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deprecated (Please use Configurations: '/api/analytics/settings/opportunity-pipe…
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersOpportunityPipelineViewSettings"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersGetOpportunityPipelineViewSettingsC69F11A7Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersOpportunityPipelineViewSettings> UsersGetOpportunityPipelineViewSettingsC69F11A7(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/analytics/configurations/opportunity-pipeline"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsUsersOpportunityPipelineViewSettings>(),
            UsersGetOpportunityPipelineViewSettingsC69F11A7Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific permission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersFeature"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersGetPermissionsB71A17B9Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersFeature> UsersGetPermissionsB71A17B9(UsersGetPermissionsB71A17B9Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/permissions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsUsersFeature>(),
            UsersGetPermissionsB71A17B9Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all user's permissions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsUsersFeature"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersGetPermissionsBb6D4D6BError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsUsersFeature>> UsersGetPermissionsBb6D4D6B(UsersGetPermissionsBb6D4D6BRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/{userId}/permissions"),
            [new TemplateParam("userId", request.UserId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsUsersFeature>>(),
            UsersGetPermissionsBb6D4D6BError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all permissions
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsUsersFeature"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersGetPermissionsDd385B36Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsUsersFeature>> UsersGetPermissionsDd385B36(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/permissions"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsUsersFeature>>(),
            UsersGetPermissionsDd385B36Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific user permission
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersFeature"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersGetPermissionsFae9Ef9CError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersFeature> UsersGetPermissionsFae9Ef9C(UsersGetPermissionsFae9Ef9CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/{userId}/permissions/{id}"),
            [new TemplateParam("userId", request.UserId), new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsUsersFeature>(),
            UsersGetPermissionsFae9Ef9CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersUserInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersGet8564C547Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersUserInfo> UsersGet8564C547(UsersGet8564C547Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsUsersUserInfo>(),
            UsersGet8564C547Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all users
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsUsersUserInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersGetBf8BffdaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsUsersUserInfo>> UsersGetBf8Bffda(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsUsersUserInfo>>(),
            UsersGetBf8BffdaError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersUserInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersPost0F04839DError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersUserInfo> UsersPost0F04839D(UsersPost0F04839DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("username", request.Username),
                new Param("password", request.Password),
                new Param("firstName", request.FirstName),
                new Param("middleName", request.MiddleName),
                new Param("lastName", request.LastName),
                new Param("namePrefix", request.NamePrefix),
                new Param("nameSuffix", request.NameSuffix),
                new Param("fullName", request.FullName),
                new Param("salutation", request.Salutation),
                new Param("roleName", request.RoleName),
                new Param("status", request.Status),
                new Param("mustChangePassword", request.MustChangePassword),
                new Param("canChangePassword", request.CanChangePassword),
                new Param("passwordExpires", request.PasswordExpires),
                new Param("permissions", request.Permissions)),
            JsonResponse.Create<ActWebApiModelsUsersUserInfo>(),
            UsersPost0F04839DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Convert an existing contact to a user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersUserInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersPost3Cf6457EError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersUserInfo> UsersPost3Cf6457E(UsersPost3Cf6457ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{id}/users"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("username", request.Username),
                new Param("password", request.Password),
                new Param("roleName", request.RoleName),
                new Param("status", request.Status),
                new Param("mustChangePassword", request.MustChangePassword),
                new Param("canChangePassword", request.CanChangePassword),
                new Param("passwordExpires", request.PasswordExpires),
                new Param("permissions", request.Permissions)),
            JsonResponse.Create<ActWebApiModelsUsersUserInfo>(),
            UsersPost3Cf6457EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deprecated (Please use Configurations: '/api/analytics/definitions/insight-views…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersPutAnalyticConfigurationViewDefinitions676A59FaError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UsersPutAnalyticConfigurationViewDefinitions676A59Fa(UsersPutAnalyticConfigurationViewDefinitions676A59FaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/analytics/configurations/view-definitions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("userId", request.UserId),
                new Param("definition", request.Definition)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UsersPutAnalyticConfigurationViewDefinitions676A59FaError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Deprecated (Please use Configurations: '/api/analytics/settings/opportunity-pipe…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UsersPutOpportunityPipelineViewSettingsCb26E079Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> UsersPutOpportunityPipelineViewSettingsCb26E079(UsersPutOpportunityPipelineViewSettingsCb26E079Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/users/analytics/configurations/opportunity-pipeline/{userId}"),
            [new TemplateParam("userId", request.UserIdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("userId", request.UserId),
                new Param("settingsDefinition", request.SettingsDefinition)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            UsersPutOpportunityPipelineViewSettingsCb26E079Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
