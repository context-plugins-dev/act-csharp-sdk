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
using Act.Requests.Preferences;

namespace Act.Api;

public sealed class Preferences
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Preferences(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an existing user
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesDeletePreferencesDac20CcdError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> PreferencesDeletePreferencesDac20Ccd(PreferencesDeletePreferencesDac20CcdRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            PreferencesDeletePreferencesDac20CcdError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets all task types
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsPreferencesCalendarColorPalette"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesGetColorPaletteCd5A7DacError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsPreferencesCalendarColorPalette>> PreferencesGetColorPaletteCd5A7Dac(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences/tasks/color-palette"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsPreferencesCalendarColorPalette>>(),
            PreferencesGetColorPaletteCd5A7DacError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get salutation and name affixes settings
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsPreferencesSalutationNamePreferences"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesGetContactSalutationPreferences2C8E9C92Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsPreferencesSalutationNamePreferences> PreferencesGetContactSalutationPreferences2C8E9C92(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences/contact/salutation-and-names"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsPreferencesSalutationNamePreferences>(),
            PreferencesGetContactSalutationPreferences2C8E9C92Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get selected dup-checking options for selected record type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsPreferencesDuplicatesPreferences"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesGetContactsDuplicatesSettings35C0Db85Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsPreferencesDuplicatesPreferences> PreferencesGetContactsDuplicatesSettings35C0Db85(PreferencesGetContactsDuplicatesSettings35C0Db85Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences/duplicates-checking/{recordType}"),
            [new TemplateParam("recordType", request.RecordType)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsPreferencesDuplicatesPreferences>(),
            PreferencesGetContactsDuplicatesSettings35C0Db85Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get list of fields for selected record type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsPreferencesDuplicatesField"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesGetDuplicateFieldsD08C6E56Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsPreferencesDuplicatesField>> PreferencesGetDuplicateFieldsD08C6E56(PreferencesGetDuplicateFieldsD08C6E56Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences/duplicates-checking/{recordType}/fields"),
            [new TemplateParam("recordType", request.RecordType)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsPreferencesDuplicatesField>>(),
            PreferencesGetDuplicateFieldsD08C6E56Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the current user's preferences
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersPreference"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesGetPreferences1Be4A240Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersPreference> PreferencesGetPreferences1Be4A240(PreferencesGetPreferences1Be4A240Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences"),
            [],
            [new Param("search", request.Search)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsUsersPreference>(),
            PreferencesGetPreferences1Be4A240Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get task preferences
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsPreferencesTaskPreferences"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesGetTasksPreferences0D5D4992Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsPreferencesTaskPreferences> PreferencesGetTasksPreferences0D5D4992(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences/tasks"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsPreferencesTaskPreferences>(),
            PreferencesGetTasksPreferences0D5D4992Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create or modify user preferences
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersPreference"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesPostPreferencesAc8Ae5E2Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersPreference> PreferencesPostPreferencesAc8Ae5E2(PreferencesPostPreferencesAc8Ae5E2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("value", request.Value),
                new Param("isAdmin", request.IsAdmin)),
            JsonResponse.Create<ActWebApiModelsUsersPreference>(),
            PreferencesPostPreferencesAc8Ae5E2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update salutations and name affixes preferences
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsPreferencesSalutationNamePreferences"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesPutContactSalutationPreferences610E1A3FError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsPreferencesSalutationNamePreferences> PreferencesPutContactSalutationPreferences610E1A3F(PreferencesPutContactSalutationPreferences610E1A3FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences/contact/salutation-and-names"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("nameAffixSettings", request.NameAffixSettings),
                new Param("salutationSettings", request.SalutationSettings),
                new Param("autoShowDialog", request.AutoShowDialog)),
            JsonResponse.Create<ActWebApiModelsPreferencesSalutationNamePreferences>(),
            PreferencesPutContactSalutationPreferences610E1A3FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update or create indexes info for selected record type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsPreferencesDuplicatesPreferences"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesPutContactsDuplicatesSettings331Ae30FError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsPreferencesDuplicatesPreferences> PreferencesPutContactsDuplicatesSettings331Ae30F(PreferencesPutContactsDuplicatesSettings331Ae30FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences/duplicates-checking/{recordType}"),
            [new TemplateParam("recordType", request.RecordType)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(new Param("fields", request.Fields)),
            JsonResponse.Create<ActWebApiModelsPreferencesDuplicatesPreferences>(),
            PreferencesPutContactsDuplicatesSettings331Ae30FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create or modify user preferences
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsUsersPreference"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesPutPreferences6Dbb04E0Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsUsersPreference> PreferencesPutPreferences6Dbb04E0(PreferencesPutPreferences6Dbb04E0Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("name", request.Name),
                new Param("value", request.Value),
                new Param("isAdmin", request.IsAdmin)),
            JsonResponse.Create<ActWebApiModelsUsersPreference>(),
            PreferencesPutPreferences6Dbb04E0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update task preferences
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsPreferencesTaskPreferences"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PreferencesPutTasksPreferences33Bb4F54Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsPreferencesTaskPreferences> PreferencesPutTasksPreferences33Bb4F54(PreferencesPutTasksPreferences33Bb4F54Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/preferences/tasks"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("clearingTasks", request.ClearingTasks),
                new Param("taskConflictChecking", request.TaskConflictChecking),
                new Param("makeNewTaskPublic", request.MakeNewTaskPublic),
                new Param("schedulingSeparateTasks", request.SchedulingSeparateTasks),
                new Param("scheduleTaskForNewContact", request.ScheduleTaskForNewContact)),
            JsonResponse.Create<ActWebApiModelsPreferencesTaskPreferences>(),
            PreferencesPutTasksPreferences33Bb4F54Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
