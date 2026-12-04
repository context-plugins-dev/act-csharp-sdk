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
using Act.Requests.Configurations;

namespace Act.Api;

public sealed class Configurations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Configurations(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete current user's insight's analytic view definition data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34FError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34F(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/definitions/insight-views"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ConfigurationsDeleteAnalyticConfigurationInsightViewDefinitions49Fef34FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete current user's insight's analytic view definition data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834EError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834E(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/definitions/myact-views"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ConfigurationsDeleteAnalyticConfigurationMyActViewDefinitions09B0834EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get current user's insight analytic view definition data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsConfigurationConfigurationDefinition"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393BfeddError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsConfigurationConfigurationDefinition> ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393Bfedd(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/definitions/insight-views"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsConfigurationConfigurationDefinition>(),
            ConfigurationsGetAnalyticConfigurationInsightViewDefinitions393BfeddError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get current user's KPI analytic view definition data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsConfigurationConfigurationDefinition"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsConfigurationConfigurationDefinition> ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7(ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/definitions/kpi-views/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsConfigurationConfigurationDefinition>(),
            ConfigurationsGetAnalyticConfigurationKpiViewDefinitions8C0032C7Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get current user's insight analytic view definition data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsConfigurationConfigurationDefinition"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsConfigurationConfigurationDefinition> ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/definitions/myact-views"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsConfigurationConfigurationDefinition>(),
            ConfigurationsGetAnalyticConfigurationMyActViewDefinitions64469Cb9Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get current user's opportunity pipeline analytic view settings data
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersOpportunityPipelineViewSettings"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersOpportunityPipelineViewSettings> ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/settings/opportunity-pipeline"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsUsersOpportunityPipelineViewSettings>(),
            ConfigurationsGetAnalyticConfigurationOpportunityPipelineViewSettings6Aeeaaa0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create/Update current user's insight analytic view definition data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485(ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/definitions/insight-views"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("userId", request.UserId),
                new Param("definition", request.Definition)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ConfigurationsPutAnalyticConfigurationInsightViewDefinitionsD6450485Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create/Update current user's KPI analytic view definition data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8(ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/definitions/kpi-views/{name}"),
            [new TemplateParam("name", request.Name)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("userId", request.UserId),
                new Param("definition", request.Definition)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ConfigurationsPutAnalyticConfigurationKpiViewDefinitions7F2F92D8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create/Update current user's 'MyAct' analytic view definition data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19Dc(ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/definitions/myact-views"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("userId", request.UserId),
                new Param("definition", request.Definition)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ConfigurationsPutAnalyticConfigurationMyActViewDefinitions63Cd19DcError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create/Update current user's opportunity pipeline analytic view settings data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79AError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79A(ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/settings/opportunity-pipeline"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("userId", request.UserId),
                new Param("settingsDefinition", request.SettingsDefinition)),
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            ConfigurationsPutAnalyticConfigurationOpportunityPipelineViewSettings6B0Fe79AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
