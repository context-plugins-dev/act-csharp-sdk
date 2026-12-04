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
using Act.Requests.MarketingAutomations;

namespace Act.Api;

public sealed class MarketingAutomations
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal MarketingAutomations(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get all Campaign Results matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMarketingAutomationCampaignResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MarketingAutomationsGetCampaignResults2Dd93C76Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMarketingAutomationCampaignResult>> MarketingAutomationsGetCampaignResults2Dd93C76(MarketingAutomationsGetCampaignResults2Dd93C76Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{id}/campaign-results"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMarketingAutomationCampaignResult>>(),
            MarketingAutomationsGetCampaignResults2Dd93C76Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all Campaign matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsMarketingAutomationCampaign"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MarketingAutomationsGetCampaign29De6BdcError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsMarketingAutomationCampaign>> MarketingAutomationsGetCampaign29De6Bdc(MarketingAutomationsGetCampaign29De6BdcRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{id}/campaigns"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsMarketingAutomationCampaign>>(),
            MarketingAutomationsGetCampaign29De6BdcError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new Marketing Automation Email
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsMarketingAutomationMarketingAutomationEmail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MarketingAutomationsPostEmail60Dbc5D7Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsMarketingAutomationMarketingAutomationEmail> MarketingAutomationsPostEmail60Dbc5D7(MarketingAutomationsPostEmail60Dbc5D7Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/MarketingAutomations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("emailId", request.EmailId),
                new Param("campaignId", request.CampaignId),
                new Param("campaignName", request.CampaignName),
                new Param("id", request.Id),
                new Param("contacts", request.Contacts),
                new Param("receiverEmail", request.ReceiverEmail),
                new Param("senderEmail", request.SenderEmail),
                new Param("sendDate", request.SendDate),
                new Param("subject", request.Subject),
                new Param("url", request.Url),
                new Param("jumpUrl", request.JumpUrl),
                new Param("clicks", request.Clicks),
                new Param("clickDate", request.ClickDate),
                new Param("opens", request.Opens),
                new Param("openDate", request.OpenDate),
                new Param("bounced", request.Bounced),
                new Param("unsubscribed", request.Unsubscribed),
                new Param("complained", request.Complained),
                new Param("isPrivate", request.IsPrivate)),
            JsonResponse.Create<ActWebApiModelsMarketingAutomationMarketingAutomationEmail>(),
            MarketingAutomationsPostEmail60Dbc5D7Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
