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
using Act.Requests.SecondaryContacts;

namespace Act.Api;

public sealed class SecondaryContacts
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal SecondaryContacts(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an existing secondary contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SecondaryContactsDelete33369209Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> SecondaryContactsDelete33369209(SecondaryContactsDelete33369209Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/secondary-contacts/{id}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            SecondaryContactsDelete33369209Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a specific secondary contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SecondaryContactsGet5Ae7C09DError"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsContactActWebApiContactsApi> SecondaryContactsGet5Ae7C09D(SecondaryContactsGet5Ae7C09DRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/secondary-contacts/{id}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("id", request.Id)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ActWebApiModelsContactsContactActWebApiContactsApi>(),
            SecondaryContactsGet5Ae7C09DError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get all secondary contacts matching an (optional) OData query
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SecondaryContactsGetCd9Bb980Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>> SecondaryContactsGetCd9Bb980(SecondaryContactsGetCd9Bb980Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/secondary-contacts"),
            [new TemplateParam("contactId", request.ContactId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ActWebApiModelsContactsContactActWebApiContactsApi>>(),
            SecondaryContactsGetCd9Bb980Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update (partially) an already existing secondary contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SecondaryContactsPatch29Cc2E85Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsContactActWebApiContactsApi> SecondaryContactsPatch29Cc2E85(SecondaryContactsPatch29Cc2E85Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/secondary-contacts/{id}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("id", request.IdTemplate)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("idStatus", request.IdStatus),
                new Param("isUser", request.IsUser),
                new Param("company", request.Company),
                new Param("department", request.Department),
                new Param("companyID", request.CompanyId),
                new Param("contactType", request.ContactType),
                new Param("namePrefix", request.NamePrefix),
                new Param("firstName", request.FirstName),
                new Param("middleName", request.MiddleName),
                new Param("lastName", request.LastName),
                new Param("nameSuffix", request.NameSuffix),
                new Param("fullName", request.FullName),
                new Param("isFavorite", request.IsFavorite),
                new Param("isImported", request.IsImported),
                new Param("importDate", request.ImportDate),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("lastResults", request.LastResults),
                new Param("lastEmail", request.LastEmail),
                new Param("lastAttempt", request.LastAttempt),
                new Param("lastReach", request.LastReach),
                new Param("lastMeeting", request.LastMeeting),
                new Param("lastLetterSent", request.LastLetterSent),
                new Param("messengerID", request.MessengerId),
                new Param("referredBy", request.ReferredBy),
                new Param("salutation", request.Salutation),
                new Param("jobTitle", request.JobTitle),
                new Param("amaScore", request.AmaScore),
                new Param("emailAddress", request.EmailAddress),
                new Param("altEmailAddress", request.AltEmailAddress),
                new Param("personalEmailAddress", request.PersonalEmailAddress),
                new Param("website", request.Website),
                new Param("birthday", request.Birthday),
                new Param("businessAddress", request.BusinessAddress),
                new Param("businessPhone", request.BusinessPhone),
                new Param("businessExtension", request.BusinessExtension),
                new Param("businessCountryCode", request.BusinessCountryCode),
                new Param("businessMaskFormat", request.BusinessMaskFormat),
                new Param("mobilePhone", request.MobilePhone),
                new Param("mobileExtension", request.MobileExtension),
                new Param("mobileCountryCode", request.MobileCountryCode),
                new Param("mobileMaskFormat", request.MobileMaskFormat),
                new Param("faxPhone", request.FaxPhone),
                new Param("faxExtension", request.FaxExtension),
                new Param("faxCountryCode", request.FaxCountryCode),
                new Param("faxMaskFormat", request.FaxMaskFormat),
                new Param("homeAddress", request.HomeAddress),
                new Param("homePhone", request.HomePhone),
                new Param("homeExtension", request.HomeExtension),
                new Param("homeCountryCode", request.HomeCountryCode),
                new Param("homeMaskFormat", request.HomeMaskFormat),
                new Param("alternatePhone", request.AlternatePhone),
                new Param("alternateExtension", request.AlternateExtension),
                new Param("alternateCountryCode", request.AlternateCountryCode),
                new Param("alternateMaskFormat", request.AlternateMaskFormat),
                new Param("pagerPhone", request.PagerPhone),
                new Param("pagerExtension", request.PagerExtension),
                new Param("pagerCountryCode", request.PagerCountryCode),
                new Param("pagerMaskFormat", request.PagerMaskFormat),
                new Param("aemOptOut", request.AemOptOut),
                new Param("aemBounceBack", request.AemBounceBack),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("quickbooksId", request.QuickbooksId),
                new Param("nylasContactId", request.NylasContactId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsContactsContactActWebApiContactsApi>(),
            SecondaryContactsPatch29Cc2E85Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a new secondary contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SecondaryContactsPostC7Cbe102Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsContactActWebApiContactsApi> SecondaryContactsPostC7Cbe102(SecondaryContactsPostC7Cbe102Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/secondary-contacts"),
            [new TemplateParam("contactId", request.ContactId)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("idStatus", request.IdStatus),
                new Param("isUser", request.IsUser),
                new Param("company", request.Company),
                new Param("department", request.Department),
                new Param("companyID", request.CompanyId),
                new Param("contactType", request.ContactType),
                new Param("namePrefix", request.NamePrefix),
                new Param("firstName", request.FirstName),
                new Param("middleName", request.MiddleName),
                new Param("lastName", request.LastName),
                new Param("nameSuffix", request.NameSuffix),
                new Param("fullName", request.FullName),
                new Param("isFavorite", request.IsFavorite),
                new Param("isImported", request.IsImported),
                new Param("importDate", request.ImportDate),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("lastResults", request.LastResults),
                new Param("lastEmail", request.LastEmail),
                new Param("lastAttempt", request.LastAttempt),
                new Param("lastReach", request.LastReach),
                new Param("lastMeeting", request.LastMeeting),
                new Param("lastLetterSent", request.LastLetterSent),
                new Param("messengerID", request.MessengerId),
                new Param("referredBy", request.ReferredBy),
                new Param("salutation", request.Salutation),
                new Param("jobTitle", request.JobTitle),
                new Param("amaScore", request.AmaScore),
                new Param("emailAddress", request.EmailAddress),
                new Param("altEmailAddress", request.AltEmailAddress),
                new Param("personalEmailAddress", request.PersonalEmailAddress),
                new Param("website", request.Website),
                new Param("birthday", request.Birthday),
                new Param("businessAddress", request.BusinessAddress),
                new Param("businessPhone", request.BusinessPhone),
                new Param("businessExtension", request.BusinessExtension),
                new Param("businessCountryCode", request.BusinessCountryCode),
                new Param("businessMaskFormat", request.BusinessMaskFormat),
                new Param("mobilePhone", request.MobilePhone),
                new Param("mobileExtension", request.MobileExtension),
                new Param("mobileCountryCode", request.MobileCountryCode),
                new Param("mobileMaskFormat", request.MobileMaskFormat),
                new Param("faxPhone", request.FaxPhone),
                new Param("faxExtension", request.FaxExtension),
                new Param("faxCountryCode", request.FaxCountryCode),
                new Param("faxMaskFormat", request.FaxMaskFormat),
                new Param("homeAddress", request.HomeAddress),
                new Param("homePhone", request.HomePhone),
                new Param("homeExtension", request.HomeExtension),
                new Param("homeCountryCode", request.HomeCountryCode),
                new Param("homeMaskFormat", request.HomeMaskFormat),
                new Param("alternatePhone", request.AlternatePhone),
                new Param("alternateExtension", request.AlternateExtension),
                new Param("alternateCountryCode", request.AlternateCountryCode),
                new Param("alternateMaskFormat", request.AlternateMaskFormat),
                new Param("pagerPhone", request.PagerPhone),
                new Param("pagerExtension", request.PagerExtension),
                new Param("pagerCountryCode", request.PagerCountryCode),
                new Param("pagerMaskFormat", request.PagerMaskFormat),
                new Param("aemOptOut", request.AemOptOut),
                new Param("aemBounceBack", request.AemBounceBack),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("quickbooksId", request.QuickbooksId),
                new Param("nylasContactId", request.NylasContactId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsContactsContactActWebApiContactsApi>(),
            SecondaryContactsPostC7Cbe102Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Promote secondary contact to primary
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SecondaryContactsPutPromoteBaf24408Error"/> when the server returns an error response.</exception>
    public Task<IReadOnlyDictionary<string, JsonElement>> SecondaryContactsPutPromoteBaf24408(SecondaryContactsPutPromoteBaf24408Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/secondary-contacts/{id}/promote"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            SecondaryContactsPutPromoteBaf24408Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an already existing secondary contact
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ActWebApiModelsContactsContactActWebApiContactsApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SecondaryContactsPut5975Aaf3Error"/> when the server returns an error response.</exception>
    public Task<ActWebApiModelsContactsContactActWebApiContactsApi> SecondaryContactsPut5975Aaf3(SecondaryContactsPut5975Aaf3Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/contacts/{contactId}/secondary-contacts/{id}"),
            [new TemplateParam("contactId", request.ContactId), new TemplateParam("id", request.IdTemplate)],
            [new Param("phoneFormat", request.PhoneFormat)],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            FormUrlEncodedRequest.Create(
                new Param("id", request.Id),
                new Param("idStatus", request.IdStatus),
                new Param("isUser", request.IsUser),
                new Param("company", request.Company),
                new Param("department", request.Department),
                new Param("companyID", request.CompanyId),
                new Param("contactType", request.ContactType),
                new Param("namePrefix", request.NamePrefix),
                new Param("firstName", request.FirstName),
                new Param("middleName", request.MiddleName),
                new Param("lastName", request.LastName),
                new Param("nameSuffix", request.NameSuffix),
                new Param("fullName", request.FullName),
                new Param("isFavorite", request.IsFavorite),
                new Param("isImported", request.IsImported),
                new Param("importDate", request.ImportDate),
                new Param("isPrivate", request.IsPrivate),
                new Param("acl", request.Acl),
                new Param("lastResults", request.LastResults),
                new Param("lastEmail", request.LastEmail),
                new Param("lastAttempt", request.LastAttempt),
                new Param("lastReach", request.LastReach),
                new Param("lastMeeting", request.LastMeeting),
                new Param("lastLetterSent", request.LastLetterSent),
                new Param("messengerID", request.MessengerId),
                new Param("referredBy", request.ReferredBy),
                new Param("salutation", request.Salutation),
                new Param("jobTitle", request.JobTitle),
                new Param("amaScore", request.AmaScore),
                new Param("emailAddress", request.EmailAddress),
                new Param("altEmailAddress", request.AltEmailAddress),
                new Param("personalEmailAddress", request.PersonalEmailAddress),
                new Param("website", request.Website),
                new Param("birthday", request.Birthday),
                new Param("businessAddress", request.BusinessAddress),
                new Param("businessPhone", request.BusinessPhone),
                new Param("businessExtension", request.BusinessExtension),
                new Param("businessCountryCode", request.BusinessCountryCode),
                new Param("businessMaskFormat", request.BusinessMaskFormat),
                new Param("mobilePhone", request.MobilePhone),
                new Param("mobileExtension", request.MobileExtension),
                new Param("mobileCountryCode", request.MobileCountryCode),
                new Param("mobileMaskFormat", request.MobileMaskFormat),
                new Param("faxPhone", request.FaxPhone),
                new Param("faxExtension", request.FaxExtension),
                new Param("faxCountryCode", request.FaxCountryCode),
                new Param("faxMaskFormat", request.FaxMaskFormat),
                new Param("homeAddress", request.HomeAddress),
                new Param("homePhone", request.HomePhone),
                new Param("homeExtension", request.HomeExtension),
                new Param("homeCountryCode", request.HomeCountryCode),
                new Param("homeMaskFormat", request.HomeMaskFormat),
                new Param("alternatePhone", request.AlternatePhone),
                new Param("alternateExtension", request.AlternateExtension),
                new Param("alternateCountryCode", request.AlternateCountryCode),
                new Param("alternateMaskFormat", request.AlternateMaskFormat),
                new Param("pagerPhone", request.PagerPhone),
                new Param("pagerExtension", request.PagerExtension),
                new Param("pagerCountryCode", request.PagerCountryCode),
                new Param("pagerMaskFormat", request.PagerMaskFormat),
                new Param("aemOptOut", request.AemOptOut),
                new Param("aemBounceBack", request.AemBounceBack),
                new Param("recordManagerID", request.RecordManagerId),
                new Param("quickbooksId", request.QuickbooksId),
                new Param("nylasContactId", request.NylasContactId),
                new Param("customFields", request.CustomFields),
                new Param("created", request.Created),
                new Param("edited", request.Edited),
                new Param("editedBy", request.EditedBy),
                new Param("recordManager", request.RecordManager)),
            JsonResponse.Create<ActWebApiModelsContactsContactActWebApiContactsApi>(),
            SecondaryContactsPut5975Aaf3Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
