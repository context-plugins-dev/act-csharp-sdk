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
using Act.Requests.WebhooksApi;

namespace Act.Api;

public sealed class WebhooksApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal WebhooksApi(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Continue a suspended webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WebhooksContinue511537A0Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> WebhooksContinue511537A0(WebhooksContinue511537A0Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/webhooks/{id}/continue"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            WebhooksContinue511537A0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WebhooksDelete649F8293Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> WebhooksDelete649F8293(WebhooksDelete649F8293Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/webhooks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            WebhooksDelete649F8293Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all webhooks matching an (optional) OData query
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsWebHooksRegistrationViewModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WebhooksGet3F017Bc6Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsWebHooksRegistrationViewModel>> WebhooksGet3F017Bc6(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/webhooks"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsWebHooksRegistrationViewModel>>(),
            WebhooksGet3F017Bc6Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsWebHooksRegistrationViewModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WebhooksGet8857Fc56Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsWebHooksRegistrationViewModel> WebhooksGet8857Fc56(WebhooksGet8857Fc56Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/webhooks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsWebHooksRegistrationViewModel>(),
            WebhooksGet8857Fc56Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update (Partial) an already existing webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsWebHooksRegistrationViewModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WebhooksPatchB8C243E8Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsWebHooksRegistrationViewModel> WebhooksPatchB8C243E8(WebhooksPatchB8C243E8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/webhooks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("monitor", request.Monitor),
                new Param("triggerEvent", request.TriggerEvent),
                new Param("monitorName", request.MonitorName),
                new Param("queryOption", request.QueryOption),
                new Param("callbackUrl", request.CallbackUrl),
                new Param("callbackId", request.CallbackId),
                new Param("callbackToken", request.CallbackToken),
                new Param("certHashString", request.CertHashString),
                new Param("description", request.Description)),
            JsonResponse.Create<ActWebApiModelsWebHooksRegistrationViewModel>(),
            WebhooksPatchB8C243E8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsWebHooksRegistrationViewModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WebhooksPostEe3Ccfa8Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsWebHooksRegistrationViewModel> WebhooksPostEe3Ccfa8(WebhooksPostEe3Ccfa8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/webhooks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("monitor", request.Monitor),
                new Param("triggerEvent", request.TriggerEvent),
                new Param("monitorName", request.MonitorName),
                new Param("queryOption", request.QueryOption),
                new Param("callbackUrl", request.CallbackUrl),
                new Param("callbackId", request.CallbackId),
                new Param("callbackToken", request.CallbackToken),
                new Param("certHashString", request.CertHashString),
                new Param("description", request.Description)),
            JsonResponse.Create<ActWebApiModelsWebHooksRegistrationViewModel>(),
            WebhooksPostEe3Ccfa8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update the current user's registrations with a new token
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsWebHooksRegistrationViewModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WebhooksPutTokenResetC1A718D3Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsWebHooksRegistrationViewModel> WebhooksPutTokenResetC1A718D3(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/webhooks/reset-token"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsWebHooksRegistrationViewModel>(),
            WebhooksPutTokenResetC1A718D3Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsWebHooksRegistrationViewModel"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WebhooksPut20B03A3CError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsWebHooksRegistrationViewModel> WebhooksPut20B03A3C(WebhooksPut20B03A3CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/webhooks/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("monitor", request.Monitor),
                new Param("triggerEvent", request.TriggerEvent),
                new Param("monitorName", request.MonitorName),
                new Param("queryOption", request.QueryOption),
                new Param("callbackUrl", request.CallbackUrl),
                new Param("callbackId", request.CallbackId),
                new Param("callbackToken", request.CallbackToken),
                new Param("certHashString", request.CertHashString),
                new Param("description", request.Description)),
            JsonResponse.Create<ActWebApiModelsWebHooksRegistrationViewModel>(),
            WebhooksPut20B03A3CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Suspend webhook
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WebhooksSuspendA12B132DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> WebhooksSuspendA12B132D(WebhooksSuspendA12B132DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/webhooks/{id}/suspend"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            WebhooksSuspendA12B132DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
