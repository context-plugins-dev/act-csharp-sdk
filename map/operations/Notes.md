<!-- Generated file — do not edit; regenerated with the SDK. -->

# Notes — operations

Accessor: `client.Notes` · Source: `src/Act/Api/Notes.cs` · 16 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### NotesDelete158A8476

- **Signature**: `NotesDelete158A8476(NotesDelete158A8476Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<NotesDelete158A8476Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesDelete158A8476Request` | `src/Act/Requests/Notes/NotesDelete158A8476Request.cs` |
| `NotesDelete158A8476Error` | `src/Act/Errors/NotesDelete158A8476Error.cs` |

### NotesDeleteNoteFromContact285Bfdc0

- **Signature**: `NotesDeleteNoteFromContact285Bfdc0(NotesDeleteNoteFromContact285Bfdc0Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<NotesDeleteNoteFromContact285Bfdc0Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesDeleteNoteFromContact285Bfdc0Request` | `src/Act/Requests/Notes/NotesDeleteNoteFromContact285Bfdc0Request.cs` |
| `NotesDeleteNoteFromContact285Bfdc0Error` | `src/Act/Errors/NotesDeleteNoteFromContact285Bfdc0Error.cs` |

### NotesDeprecateDisassociateNoteFromContactA08A29Ee

- **Signature**: `NotesDeprecateDisassociateNoteFromContactA08A29Ee(NotesDeprecateDisassociateNoteFromContactA08A29EeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<NotesDeprecateDisassociateNoteFromContactA08A29EeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesDeprecateDisassociateNoteFromContactA08A29EeRequest` | `src/Act/Requests/Notes/NotesDeprecateDisassociateNoteFromContactA08A29EeRequest.cs` |
| `NotesDeprecateDisassociateNoteFromContactA08A29EeError` | `src/Act/Errors/NotesDeprecateDisassociateNoteFromContactA08A29EeError.cs` |

### NotesDisassociateNoteFromContact8Feb308D

- **Signature**: `NotesDisassociateNoteFromContact8Feb308D(NotesDisassociateNoteFromContact8Feb308DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ContactId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<NotesDisassociateNoteFromContact8Feb308DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesDisassociateNoteFromContact8Feb308DRequest` | `src/Act/Requests/Notes/NotesDisassociateNoteFromContact8Feb308DRequest.cs` |
| `NotesDisassociateNoteFromContact8Feb308DError` | `src/Act/Errors/NotesDisassociateNoteFromContact8Feb308DError.cs` |

### NotesGet2C9Bcb52

- **Signature**: `NotesGet2C9Bcb52(NotesGet2C9Bcb52Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsNotesNote`
- **Error**: `ApiException<NotesGet2C9Bcb52Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesGet2C9Bcb52Request` | `src/Act/Requests/Notes/NotesGet2C9Bcb52Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesGet2C9Bcb52Error` | `src/Act/Errors/NotesGet2C9Bcb52Error.cs` |

### NotesGet82Ba5566

- **Signature**: `NotesGet82Ba5566(NotesGet82Ba5566Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsNotesNote>`
- **Error**: `ApiException<NotesGet82Ba5566Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesGet82Ba5566Request` | `src/Act/Requests/Notes/NotesGet82Ba5566Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesGet82Ba5566Error` | `src/Act/Errors/NotesGet82Ba5566Error.cs` |

### NotesGetByCompaniesAfa93Dff

- **Signature**: `NotesGetByCompaniesAfa93Dff(NotesGetByCompaniesAfa93DffRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `showFor` ← `ShowFor`, `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsNotesNote>`
- **Error**: `ApiException<NotesGetByCompaniesAfa93DffError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesGetByCompaniesAfa93DffRequest` | `src/Act/Requests/Notes/NotesGetByCompaniesAfa93DffRequest.cs` |
| `ShowFor` | `src/Act/Models/Enums/ShowFor.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesGetByCompaniesAfa93DffError` | `src/Act/Errors/NotesGetByCompaniesAfa93DffError.cs` |

### NotesGetByContact0Ecbdd59

- **Signature**: `NotesGetByContact0Ecbdd59(NotesGetByContact0Ecbdd59Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsNotesNote>`
- **Error**: `ApiException<NotesGetByContact0Ecbdd59Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesGetByContact0Ecbdd59Request` | `src/Act/Requests/Notes/NotesGetByContact0Ecbdd59Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesGetByContact0Ecbdd59Error` | `src/Act/Errors/NotesGetByContact0Ecbdd59Error.cs` |

### NotesGetByGroup032215Ff

- **Signature**: `NotesGetByGroup032215Ff(NotesGetByGroup032215FfRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `showFor` ← `ShowFor`, `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsNotesNote>`
- **Error**: `ApiException<NotesGetByGroup032215FfError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesGetByGroup032215FfRequest` | `src/Act/Requests/Notes/NotesGetByGroup032215FfRequest.cs` |
| `ShowForNotesGetByGroup032215Ff` | `src/Act/Models/Enums/ShowForNotesGetByGroup032215Ff.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesGetByGroup032215FfError` | `src/Act/Errors/NotesGetByGroup032215FfError.cs` |

### NotesGetByGroupDep998Be8Ab

- **Signature**: `NotesGetByGroupDep998Be8Ab(NotesGetByGroupDep998Be8AbRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsNotesNote>`
- **Error**: `ApiException<NotesGetByGroupDep998Be8AbError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesGetByGroupDep998Be8AbRequest` | `src/Act/Requests/Notes/NotesGetByGroupDep998Be8AbRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesGetByGroupDep998Be8AbError` | `src/Act/Errors/NotesGetByGroupDep998Be8AbError.cs` |

### NotesGetByOpportunityDb8Ccf05

- **Signature**: `NotesGetByOpportunityDb8Ccf05(NotesGetByOpportunityDb8Ccf05Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsNotesNote>`
- **Error**: `ApiException<NotesGetByOpportunityDb8Ccf05Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesGetByOpportunityDb8Ccf05Request` | `src/Act/Requests/Notes/NotesGetByOpportunityDb8Ccf05Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesGetByOpportunityDb8Ccf05Error` | `src/Act/Errors/NotesGetByOpportunityDb8Ccf05Error.cs` |

### NotesGetByOpportunityDeprecated8998Bfa6

- **Signature**: `NotesGetByOpportunityDeprecated8998Bfa6(NotesGetByOpportunityDeprecated8998Bfa6Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsNotesNote>`
- **Error**: `ApiException<NotesGetByOpportunityDeprecated8998Bfa6Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesGetByOpportunityDeprecated8998Bfa6Request` | `src/Act/Requests/Notes/NotesGetByOpportunityDeprecated8998Bfa6Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesGetByOpportunityDeprecated8998Bfa6Error` | `src/Act/Errors/NotesGetByOpportunityDeprecated8998Bfa6Error.cs` |

### NotesPatch5F3A0F8F

- **Signature**: `NotesPatch5F3A0F8F(NotesPatch5F3A0F8FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsNotesNote`
- **Error**: `ApiException<NotesPatch5F3A0F8FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesPatch5F3A0F8FRequest` | `src/Act/Requests/Notes/NotesPatch5F3A0F8FRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesPatch5F3A0F8FError` | `src/Act/Errors/NotesPatch5F3A0F8FError.cs` |

### NotesPostDe6D7616

- **Signature**: `NotesPostDe6D7616(NotesPostDe6D7616Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsNotesNote`
- **Error**: `ApiException<NotesPostDe6D7616Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesPostDe6D7616Request` | `src/Act/Requests/Notes/NotesPostDe6D7616Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesPostDe6D7616Error` | `src/Act/Errors/NotesPostDe6D7616Error.cs` |

### NotesPut3281Df1B

- **Signature**: `NotesPut3281Df1B(NotesPut3281Df1BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `IdTemplate`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsNotesNote`
- **Error**: `ApiException<NotesPut3281Df1BError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesPut3281Df1BRequest` | `src/Act/Requests/Notes/NotesPut3281Df1BRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsContactsEmbeddedContact` | `src/Act/Models/ActWebApiModelsContactsEmbeddedContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesPut3281Df1BError` | `src/Act/Errors/NotesPut3281Df1BError.cs` |

### NotesPutContactInNoteE698D4D1

- **Signature**: `NotesPutContactInNoteE698D4D1(NotesPutContactInNoteE698D4D1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`, `ContactId`
- **Returns**: `ActWebApiModelsNotesNote`
- **Error**: `ApiException<NotesPutContactInNoteE698D4D1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `NotesPutContactInNoteE698D4D1Request` | `src/Act/Requests/Notes/NotesPutContactInNoteE698D4D1Request.cs` |
| `ActWebApiModelsNotesNote` | `src/Act/Models/ActWebApiModelsNotesNote.cs` |
| `NotesPutContactInNoteE698D4D1Error` | `src/Act/Errors/NotesPutContactInNoteE698D4D1Error.cs` |

