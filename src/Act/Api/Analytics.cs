using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Act.Core;
using Act.Core.Authentication;
using Act.Core.Exceptions;
using Act.Core.Extensions;
using Act.Core.Models;
using Act.Core.Request;
using Act.Core.Response;
using Act.Errors;
using Act.Models;
using Act.Requests.Analytics;

namespace Act.Api;

public sealed class Analytics
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Analytics(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Generates activity sales by user detail data for a given user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsUserActivityDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetActivityByUserDetails703Ca4FbError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsUserActivityDetail>> AnalyticsGetActivityByUserDetails703Ca4Fb(AnalyticsGetActivityByUserDetails703Ca4FbRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/activities/analytics/activity-by-user-details"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("typeIds", request.TypeIds),
                new Param("userId", request.UserId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsUserActivityDetail>>(),
            AnalyticsGetActivityByUserDetails703Ca4FbError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates activity sales by user data for given users
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsUserActivityCount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetActivityByUserEe78D56BError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsUserActivityCount>> AnalyticsGetActivityByUserEe78D56B(AnalyticsGetActivityByUserEe78D56BRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/activities/analytics/activity-by-user"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("typeIds", request.TypeIds),
                new Param("userIds", request.UserIds),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsUserActivityCount>>(),
            AnalyticsGetActivityByUserEe78D56BError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets opportunities within a campaign within a specified date range (optional…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsCampaignLeadInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetCampaignLeadInfoE08Ec92CError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsCampaignLeadInfo>> AnalyticsGetCampaignLeadInfoE08Ec92C(AnalyticsGetCampaignLeadInfoE08Ec92CRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/emarketing/analytics/campaign-lead-info"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("statuses", request.Statuses),
                new Param("userIds", request.UserIds),
                new Param("campaignIds", request.CampaignIds),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsCampaignLeadInfo>>(),
            AnalyticsGetCampaignLeadInfoE08Ec92CError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets contacts leads
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsMarketingLead"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetCampaignLeads417Af467Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsMarketingLead>> AnalyticsGetCampaignLeads417Af467(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/emarketing/analytics/campaign-leads"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsMarketingLead>>(),
            AnalyticsGetCampaignLeads417Af467Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets campaign result information
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsCampaignResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetCampaignResults0F89Cfc0Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsCampaignResult>> AnalyticsGetCampaignResults0F89Cfc0(AnalyticsGetCampaignResults0F89Cfc0Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/emarketing/analytics/campaign-results"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("campaignIds", request.CampaignIds),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsCampaignResult>>(),
            AnalyticsGetCampaignResults0F89Cfc0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets campaign sent within a specified date range
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsCampaignInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetCampaignSent4B94D20EError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsCampaignInfo>> AnalyticsGetCampaignSent4B94D20E(AnalyticsGetCampaignSent4B94D20ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/emarketing/analytics/campaign-sent"),
            [],
            [new Param("start", request.Start.ToIso8601()), new Param("end", request.End.ToIso8601())],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsCampaignInfo>>(),
            AnalyticsGetCampaignSent4B94D20EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets a custom analytic query to view specific data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsAnalyticsCustomData"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetCustomDataDetailsAe15B56BError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsAnalyticsCustomData> AnalyticsGetCustomDataDetailsAe15B56B(AnalyticsGetCustomDataDetailsAe15B56BRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/{entityname}/analytics/query-details"),
            [new TemplateParam("entityname", request.Entityname)],
            [
                new Param("field", request.Field),
                new Param("fieldValue", request.FieldValue),
                new Param("start", request.Start?.ToIso8601()),
                new Param("end", request.End?.ToIso8601()),
                new Param("dateType", request.DateType),
                new Param("valueType", request.ValueType),
                new Param("probabilityValue", request.ProbabilityValue),
                new Param("probabilityOperation", request.ProbabilityOperation),
                new Param("amountValue", request.AmountValue),
                new Param("amountOperation", request.AmountOperation),
                new Param("omitPrivate", request.OmitPrivate),
                new Param("typeIds", request.TypeIds),
                new Param("userIds", request.UserIds),
                new Param("stageIds", request.StageIds),
                new Param("pickListItemIds", request.PickListItemIds),
                new Param("statuses", request.Statuses),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsAnalyticsCustomData>(),
            AnalyticsGetCustomDataDetailsAe15B56BError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets a custom analytic query to view specific data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsAnalyticsCustomData"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetCustomDataB83Cb8C8Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsAnalyticsCustomData> AnalyticsGetCustomDataB83Cb8C8(AnalyticsGetCustomDataB83Cb8C8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/{entityname}/analytics/query"),
            [new TemplateParam("entityname", request.Entityname)],
            [
                new Param("field", request.Field),
                new Param("operation", request.Operation),
                new Param("start", request.Start?.ToIso8601()),
                new Param("end", request.End?.ToIso8601()),
                new Param("dateType", request.DateType),
                new Param("valueType", request.ValueType),
                new Param("probabilityValue", request.ProbabilityValue),
                new Param("probabilityOperation", request.ProbabilityOperation),
                new Param("amountValue", request.AmountValue),
                new Param("amountOperation", request.AmountOperation),
                new Param("omitPrivate", request.OmitPrivate),
                new Param("typeIds", request.TypeIds),
                new Param("userIds", request.UserIds),
                new Param("stageIds", request.StageIds),
                new Param("pickListItemIds", request.PickListItemIds),
                new Param("statuses", request.Statuses),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsAnalyticsCustomData>(),
            AnalyticsGetCustomDataB83Cb8C8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets historical e-marketing information for a given date range
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsAnalyticsEmarketingHistory"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetEmarketingHistory1Fecbf61Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsAnalyticsEmarketingHistory> AnalyticsGetEmarketingHistory1Fecbf61(AnalyticsGetEmarketingHistory1Fecbf61Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/emarketing/analytics/history"),
            [],
            [new Param("start", request.Start.ToIso8601()), new Param("end", request.End.ToIso8601())],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsAnalyticsEmarketingHistory>(),
            AnalyticsGetEmarketingHistory1Fecbf61Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets analytic KPI query to view specific data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsAnalyticsKpiData"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetKpiData4Dfff7FbError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsAnalyticsKpiData> AnalyticsGetKpiData4Dfff7Fb(AnalyticsGetKpiData4Dfff7FbRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/analytics/kpi"),
            [],
            [
                new Param("groupName", request.GroupName),
                new Param("start", request.Start?.ToIso8601()),
                new Param("end", request.End?.ToIso8601()),
                new Param("dateType", request.DateType),
                new Param("valueType", request.ValueType),
                new Param("probabilityValue", request.ProbabilityValue),
                new Param("probabilityOperation", request.ProbabilityOperation),
                new Param("amountValue", request.AmountValue),
                new Param("amountOperation", request.AmountOperation),
                new Param("omitPrivate", request.OmitPrivate),
                new Param("typeIds", request.TypeIds),
                new Param("userIds", request.UserIds),
                new Param("stageIds", request.StageIds),
                new Param("pickListItemIds", request.PickListItemIds),
                new Param("statuses", request.Statuses),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsAnalyticsKpiData>(),
            AnalyticsGetKpiData4Dfff7FbError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates the task list activities for analytics task list widget
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsTaskListActivity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetLimitedTaskListActivities65Ecb9F3Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsTaskListActivity>> AnalyticsGetLimitedTaskListActivities65Ecb9F3(AnalyticsGetLimitedTaskListActivities65Ecb9F3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/activities/analytics/task-list"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("max", request.Max),
                new Param("typeIds", request.TypeIds),
                new Param("priorityIds", request.PriorityIds),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsTaskListActivity>>(),
            AnalyticsGetLimitedTaskListActivities65Ecb9F3Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates actual vs predicted opportunity revenue
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue>> AnalyticsGetOpportunityActualVersusPredictedRevenue3Dbfebce(AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/actual-predicted"),
            [],
            [
                new Param("args.interval", request.ArgsInterval),
                new Param("args.start", request.ArgsStart?.ToIso8601()),
                new Param("args.end", request.ArgsEnd?.ToIso8601()),
                new Param("args.fiscalYearStart", request.ArgsFiscalYearStart),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsPeriodicActualAndPredictedRevenue>>(),
            AnalyticsGetOpportunityActualVersusPredictedRevenue3DbfebceError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates opportunity data for the average time in a stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsTimeInStage"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsTimeInStage>> AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3(AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/stage-time"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("stageIds", request.StageIds),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsTimeInStage>>(),
            AnalyticsGetOpportunityAverageTimeInStageDcae7Dc3Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates opportunity data to summerizes how many times a reason has been closed
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsCloseReasonCount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityCloseReasonCountAbe6C32DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsCloseReasonCount>> AnalyticsGetOpportunityCloseReasonCountAbe6C32D(AnalyticsGetOpportunityCloseReasonCountAbe6C32DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/close-reason"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("status", request.Status),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsCloseReasonCount>>(),
            AnalyticsGetOpportunityCloseReasonCountAbe6C32DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates opportunity data that details the reason for being closed
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsCloseReasonDetails"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityCloseReasonDetails6Bba1207Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsCloseReasonDetails>> AnalyticsGetOpportunityCloseReasonDetails6Bba1207(AnalyticsGetOpportunityCloseReasonDetails6Bba1207Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/close-reason-details"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("status", request.Status),
                new Param("closeReason", request.CloseReason),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsCloseReasonDetails>>(),
            AnalyticsGetOpportunityCloseReasonDetails6Bba1207Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates a summary of the total number of opportunities within a stage
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsOpportunityStageCount"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityCountByStagesCd8840AeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsOpportunityStageCount>> AnalyticsGetOpportunityCountByStagesCd8840Ae(AnalyticsGetOpportunityCountByStagesCd8840AeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/stages/analytics/opportunity-count"),
            [],
            [
                new Param("start", request.Start?.ToIso8601()),
                new Param("end", request.End?.ToIso8601()),
                new Param("dateType", request.DateType),
                new Param("valueType", request.ValueType),
                new Param("probabilityValue", request.ProbabilityValue),
                new Param("probabilityOperation", request.ProbabilityOperation),
                new Param("amountValue", request.AmountValue),
                new Param("amountOperation", request.AmountOperation),
                new Param("omitPrivate", request.OmitPrivate),
                new Param("typeIds", request.TypeIds),
                new Param("userIds", request.UserIds),
                new Param("stageIds", request.StageIds),
                new Param("pickListItemIds", request.PickListItemIds),
                new Param("statuses", request.Statuses),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsOpportunityStageCount>>(),
            AnalyticsGetOpportunityCountByStagesCd8840AeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates forecasted opportunity data by a given product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsForecastByProductDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsForecastByProductDetail>> AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8(AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/forecast-by-product-details"),
            [],
            [new Param("productId", request.ProductId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsForecastByProductDetail>>(),
            AnalyticsGetOpportunityForecastByProductDetailsE8Be0Dd8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates forecasted opportunity data by given products
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsForecastByProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityForecastByProduct6A5F800EError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsForecastByProduct>> AnalyticsGetOpportunityForecastByProduct6A5F800E(AnalyticsGetOpportunityForecastByProduct6A5F800ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/forecast-by-product"),
            [],
            [new Param("productIds", request.ProductIds)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsForecastByProduct>>(),
            AnalyticsGetOpportunityForecastByProduct6A5F800EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates forecasted opportunity data by a given user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsForecastByRepDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityForecastByRepDetails987464AeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsForecastByRepDetail>> AnalyticsGetOpportunityForecastByRepDetails987464Ae(AnalyticsGetOpportunityForecastByRepDetails987464AeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/forecast-by-rep-details"),
            [],
            [new Param("userId", request.UserId)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsForecastByRepDetail>>(),
            AnalyticsGetOpportunityForecastByRepDetails987464AeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates forecasted opportunity data by given users
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsForecastByRep"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityForecastByRepF4797D7AError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsForecastByRep>> AnalyticsGetOpportunityForecastByRepF4797D7A(AnalyticsGetOpportunityForecastByRepF4797D7ARequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/forecast-by-rep"),
            [],
            [new Param("userIds", request.UserIds)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsForecastByRep>>(),
            AnalyticsGetOpportunityForecastByRepF4797D7AError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all opportunity matching the custom filter that are currently being worked
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsPipelineOpportunity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityInPipeline139Fd0C7Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>> AnalyticsGetOpportunityInPipeline139Fd0C7(AnalyticsGetOpportunityInPipeline139Fd0C7Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/analytics/pipelines"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("start", request.Start),
                new Param("end", request.End),
                new Param("dateType", request.DateType),
                new Param("valueType", request.ValueType),
                new Param("probabilityValue", request.ProbabilityValue),
                new Param("probabilityOperation", request.ProbabilityOperation),
                new Param("amountValue", request.AmountValue),
                new Param("amountOperation", request.AmountOperation),
                new Param("omitPrivate", request.OmitPrivate),
                new Param("typeIds", request.TypeIds),
                new Param("userIds", request.UserIds),
                new Param("stageIds", request.StageIds),
                new Param("pickListItemIds", request.PickListItemIds),
                new Param("statuses", request.Statuses)),
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>>(),
            AnalyticsGetOpportunityInPipeline139Fd0C7Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all opportunity matching the custom filter that are currently being worked
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsPipelineOpportunity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityInPipeline28599Da0Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>> AnalyticsGetOpportunityInPipeline28599Da0(AnalyticsGetOpportunityInPipeline28599Da0Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/analytics/pipeline"),
            [],
            [
                new Param("start", request.Start?.ToIso8601()),
                new Param("end", request.End?.ToIso8601()),
                new Param("dateType", request.DateType),
                new Param("valueType", request.ValueType),
                new Param("probabilityValue", request.ProbabilityValue),
                new Param("probabilityOperation", request.ProbabilityOperation),
                new Param("amountValue", request.AmountValue),
                new Param("amountOperation", request.AmountOperation),
                new Param("omitPrivate", request.OmitPrivate),
                new Param("typeIds", request.TypeIds),
                new Param("userIds", request.UserIds),
                new Param("stageIds", request.StageIds),
                new Param("pickListItemIds", request.PickListItemIds),
                new Param("statuses", request.Statuses),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>>(),
            AnalyticsGetOpportunityInPipeline28599Da0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates opportunity periodic revenue versus cost data for given products
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsPeriodicRevenueAndCost"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsPeriodicRevenueAndCost>> AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8(AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/cost"),
            [],
            [
                new Param("productIds", request.ProductIds),
                new Param("args.interval", request.ArgsInterval),
                new Param("args.start", request.ArgsStart?.ToIso8601()),
                new Param("args.end", request.ArgsEnd?.ToIso8601()),
                new Param("args.fiscalYearStart", request.ArgsFiscalYearStart),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsPeriodicRevenueAndCost>>(),
            AnalyticsGetOpportunityRevenueVersusCostD5Aa80A8Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates opportunity sales by product detail data for a given product
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsSalesByProductDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunitySalesByProductDetails89Ce77DdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsSalesByProductDetail>> AnalyticsGetOpportunitySalesByProductDetails89Ce77Dd(AnalyticsGetOpportunitySalesByProductDetails89Ce77DdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/sales-by-product-details"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("productId", request.ProductId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsSalesByProductDetail>>(),
            AnalyticsGetOpportunitySalesByProductDetails89Ce77DdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates opportunity sales by product data for given products
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsSalesByProduct"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunitySalesByProductE254Ef71Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsSalesByProduct>> AnalyticsGetOpportunitySalesByProductE254Ef71(AnalyticsGetOpportunitySalesByProductE254Ef71Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/sales-by-product"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("productIds", request.ProductIds),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsSalesByProduct>>(),
            AnalyticsGetOpportunitySalesByProductE254Ef71Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates opportunity sales by user data for a given user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsSalesByRepDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsSalesByRepDetail>> AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32(AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/sales-by-rep-details"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("userId", request.UserId),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsSalesByRepDetail>>(),
            AnalyticsGetOpportunitySalesByRepDetails4Be7Ff32Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates opportunity sales by user data for given users
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsSalesByRep"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunitySalesByRep75Fc5215Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsSalesByRep>> AnalyticsGetOpportunitySalesByRep75Fc5215(AnalyticsGetOpportunitySalesByRep75Fc5215Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/sales-by-rep"),
            [],
            [
                new Param("start", request.Start.ToIso8601()),
                new Param("end", request.End.ToIso8601()),
                new Param("userIds", request.UserIds),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsSalesByRep>>(),
            AnalyticsGetOpportunitySalesByRep75Fc5215Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generates opportunty win versus loss data
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsWonLostMetrics"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetOpportunityWonVersusLost797C4A7FError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsWonLostMetrics>> AnalyticsGetOpportunityWonVersusLost797C4A7F(AnalyticsGetOpportunityWonVersusLost797C4A7FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/analytics/revenue/won-lost"),
            [],
            [new Param("start", request.Start.ToIso8601()), new Param("end", request.End.ToIso8601())],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsWonLostMetrics>>(),
            AnalyticsGetOpportunityWonVersusLost797C4A7FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all opportunity matching the custom filter that are currently being worked
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsAnalyticsPipelineOpportunity"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="AnalyticsGetTopOpenOpportunities19Fbf97EError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>> AnalyticsGetTopOpenOpportunities19Fbf97E(AnalyticsGetTopOpenOpportunities19Fbf97ERequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/analytics/top-open"),
            [],
            [
                new Param("start", request.Start?.ToIso8601()),
                new Param("end", request.End?.ToIso8601()),
                new Param("dateType", request.DateType),
                new Param("valueType", request.ValueType),
                new Param("probabilityValue", request.ProbabilityValue),
                new Param("probabilityOperation", request.ProbabilityOperation),
                new Param("amountValue", request.AmountValue),
                new Param("amountOperation", request.AmountOperation),
                new Param("omitPrivate", request.OmitPrivate),
                new Param("max", request.Max),
                new Param("typeIds", request.TypeIds),
                new Param("userIds", request.UserIds),
                new Param("stageIds", request.StageIds),
                new Param("pickListItemIds", request.PickListItemIds),
                new Param("statuses", request.Statuses),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsAnalyticsPipelineOpportunity>>(),
            AnalyticsGetTopOpenOpportunities19Fbf97EError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
