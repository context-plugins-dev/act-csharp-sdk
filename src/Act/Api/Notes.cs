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
using Act.Requests.Notes;

namespace Act.Api;

public sealed class Notes
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Notes(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// DEPRECATED: DELETE: api/notes/{id}/contacts/{contactID} instead
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesDeprecateDisassociateNoteFromContactA08A29EeError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> NotesDeprecateDisassociateNoteFromContactA08A29Ee(NotesDeprecateDisassociateNoteFromContactA08A29EeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/notes/{id}/contacts/{contactId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            NotesDeprecateDisassociateNoteFromContactA08A29EeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing contact note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesDeleteNoteFromContact285Bfdc0Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> NotesDeleteNoteFromContact285Bfdc0(NotesDeleteNoteFromContact285Bfdc0Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/notes/{id}"),
            [new TemplateParam("id", request.Id), new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            NotesDeleteNoteFromContact285Bfdc0Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Delete an existing note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesDelete158A8476Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> NotesDelete158A8476(NotesDelete158A8476Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/notes/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            NotesDelete158A8476Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Disassociate a contact (if it is present) from a note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesDisassociateNoteFromContact8Feb308DError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> NotesDisassociateNoteFromContact8Feb308D(NotesDisassociateNoteFromContact8Feb308DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/notes/{id}/contacts/{contactId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            NotesDisassociateNoteFromContact8Feb308DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all notes that are associated with a given company and matching an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesGetByCompaniesAfa93DffError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsNotesNote>> NotesGetByCompaniesAfa93Dff(NotesGetByCompaniesAfa93DffRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/companies/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [new Param("showFor", request.ShowFor), new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsNotesNote>>(),
            NotesGetByCompaniesAfa93DffError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all notes that are associated with a given contact and matching an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesGetByContact0Ecbdd59Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsNotesNote>> NotesGetByContact0Ecbdd59(NotesGetByContact0Ecbdd59Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsNotesNote>>(),
            NotesGetByContact0Ecbdd59Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// This route has been deprecated use: api/groups/{id}/notes instead
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesGetByGroupDep998Be8AbError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsNotesNote>> NotesGetByGroupDep998Be8Ab(NotesGetByGroupDep998Be8AbRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/group/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsNotesNote>>(),
            NotesGetByGroupDep998Be8AbError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all notes that are associated with a given group and matching an (optional)…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesGetByGroup032215FfError"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsNotesNote>> NotesGetByGroup032215Ff(NotesGetByGroup032215FfRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/groups/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [new Param("showFor", request.ShowFor), new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsNotesNote>>(),
            NotesGetByGroup032215FfError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// deprecated: use this api/opportunities/{id}/notes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesGetByOpportunityDeprecated8998Bfa6Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsNotesNote>> NotesGetByOpportunityDeprecated8998Bfa6(NotesGetByOpportunityDeprecated8998Bfa6Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunity/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsNotesNote>>(),
            NotesGetByOpportunityDeprecated8998Bfa6Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all notes that are associated with a given opportunity and matching an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesGetByOpportunityDb8Ccf05Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsNotesNote>> NotesGetByOpportunityDb8Ccf05(NotesGetByOpportunityDb8Ccf05Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/opportunities/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsNotesNote>>(),
            NotesGetByOpportunityDb8Ccf05Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all notes matching an (optional) OData query and associated with a contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesGet2C9Bcb52Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsNotesNote> NotesGet2C9Bcb52(NotesGet2C9Bcb52Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/notes/{id}"),
            [new TemplateParam("id", request.Id)],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsNotesNote>(),
            NotesGet2C9Bcb52Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all notes that are associated with a given company and matching an…
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesGet82Ba5566Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsNotesNote>> NotesGet82Ba5566(NotesGet82Ba5566Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/notes"),
            [],
            [new Param("format", request.Format)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsNotesNote>>(),
            NotesGet82Ba5566Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesPatch5F3A0F8FError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// NoteTypeID is optional. If not supplied, the existing note type is preserved.
    /// Passing an invalid NoteTypeID returns HTTP 400.
    /// </remarks>
    public Task<ActWebApiModelsNotesNote> NotesPatch5F3A0F8F(NotesPatch5F3A0F8FRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/notes/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [new Param("format", request.Format)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("recordManager", request.RecordManager),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("createUserID", request.CreateUserId),
                new Param("isPrivate", request.IsPrivate),
                new Param("noteText", request.NoteText),
                new Param("noteTypeID", request.NoteTypeId),
                new Param("displayDate", request.DisplayDate),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("companies", request.Companies),
                new Param("contacts", request.Contacts),
                new Param("groups", request.Groups),
                new Param("opportunities", request.Opportunities),
                new Param("attachment", request.Attachment)),
            JsonResponse.Create<ActWebApiModelsNotesNote>(),
            NotesPatch5F3A0F8FError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesPostDe6D7616Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// NoteTypeID is optional. If not supplied, it defaults to 100 (General).
    /// </remarks>
    public Task<ActWebApiModelsNotesNote> NotesPostDe6D7616(NotesPostDe6D7616Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/notes"),
            [],
            [new Param("format", request.Format)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("recordManager", request.RecordManager),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("createUserID", request.CreateUserId),
                new Param("isPrivate", request.IsPrivate),
                new Param("noteText", request.NoteText),
                new Param("noteTypeID", request.NoteTypeId),
                new Param("displayDate", request.DisplayDate),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("companies", request.Companies),
                new Param("contacts", request.Contacts),
                new Param("groups", request.Groups),
                new Param("opportunities", request.Opportunities),
                new Param("attachment", request.Attachment)),
            JsonResponse.Create<ActWebApiModelsNotesNote>(),
            NotesPostDe6D7616Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Associate the contact (if it is not already present) to a note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesPutContactInNoteE698D4D1Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsNotesNote> NotesPutContactInNoteE698D4D1(NotesPutContactInNoteE698D4D1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/notes/{id}/contacts/{contactId}"),
            [new TemplateParam("id", request.Id), new TemplateParam("contactId", request.ContactId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsNotesNote>(),
            NotesPutContactInNoteE698D4D1Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing note
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsNotesNote"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NotesPut3281Df1BError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsNotesNote> NotesPut3281Df1B(NotesPut3281Df1BRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/notes/{id}"),
            [new TemplateParam("id", request.IdTemplate)],
            [new Param("format", request.Format)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("recordManager", request.RecordManager),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("createUserID", request.CreateUserId),
                new Param("isPrivate", request.IsPrivate),
                new Param("noteText", request.NoteText),
                new Param("noteTypeID", request.NoteTypeId),
                new Param("displayDate", request.DisplayDate),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("companies", request.Companies),
                new Param("contacts", request.Contacts),
                new Param("groups", request.Groups),
                new Param("opportunities", request.Opportunities),
                new Param("attachment", request.Attachment)),
            JsonResponse.Create<ActWebApiModelsNotesNote>(),
            NotesPut3281Df1BError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
