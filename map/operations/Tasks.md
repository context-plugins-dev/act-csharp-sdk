<!-- Generated file — do not edit; regenerated with the SDK. -->

# Tasks — operations

Accessor: `client.Tasks` · Source: `src/Act/Api/Tasks.cs` · 37 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### TasksDeleteAssociatedTasksFromContactB922C336

- **Signature**: `TasksDeleteAssociatedTasksFromContactB922C336(TasksDeleteAssociatedTasksFromContactB922C336Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksDeleteAssociatedTasksFromContactB922C336Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksDeleteAssociatedTasksFromContactB922C336Request` | `src/Act/Requests/Tasks/TasksDeleteAssociatedTasksFromContactB922C336Request.cs` |
| `TasksDeleteAssociatedTasksFromContactB922C336Error` | `src/Act/Errors/TasksDeleteAssociatedTasksFromContactB922C336Error.cs` |

### TasksDeleteClearTask3Dc85A04

- **Signature**: `TasksDeleteClearTask3Dc85A04(TasksDeleteClearTask3Dc85A04Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksDeleteClearTask3Dc85A04Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksDeleteClearTask3Dc85A04Request` | `src/Act/Requests/Tasks/TasksDeleteClearTask3Dc85A04Request.cs` |
| `TasksDeleteClearTask3Dc85A04Error` | `src/Act/Errors/TasksDeleteClearTask3Dc85A04Error.cs` |

### TasksDeleteClearTaskE382B558

- **Signature**: `TasksDeleteClearTaskE382B558(TasksDeleteClearTaskE382B558Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksDeleteClearTaskE382B558Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksDeleteClearTaskE382B558Request` | `src/Act/Requests/Tasks/TasksDeleteClearTaskE382B558Request.cs` |
| `TasksDeleteClearTaskE382B558Error` | `src/Act/Errors/TasksDeleteClearTaskE382B558Error.cs` |

### TasksDeleteRecurringTasks82Deae6F

- **Signature**: `TasksDeleteRecurringTasks82Deae6F(TasksDeleteRecurringTasks82Deae6FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecurringId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksDeleteRecurringTasks82Deae6FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksDeleteRecurringTasks82Deae6FRequest` | `src/Act/Requests/Tasks/TasksDeleteRecurringTasks82Deae6FRequest.cs` |
| `TasksDeleteRecurringTasks82Deae6FError` | `src/Act/Errors/TasksDeleteRecurringTasks82Deae6FError.cs` |

### TasksDeleteTask79C0B39F

- **Signature**: `TasksDeleteTask79C0B39F(TasksDeleteTask79C0B39FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksDeleteTask79C0B39FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksDeleteTask79C0B39FRequest` | `src/Act/Requests/Tasks/TasksDeleteTask79C0B39FRequest.cs` |
| `TasksDeleteTask79C0B39FError` | `src/Act/Errors/TasksDeleteTask79C0B39FError.cs` |

### TasksDeleteTasks1Fef77B8

- **Signature**: `TasksDeleteTasks1Fef77B8(TasksDeleteTasks1Fef77B8Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksDeleteTasks1Fef77B8Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksDeleteTasks1Fef77B8Request` | `src/Act/Requests/Tasks/TasksDeleteTasks1Fef77B8Request.cs` |
| `TasksDeleteTasks1Fef77B8Error` | `src/Act/Errors/TasksDeleteTasks1Fef77B8Error.cs` |

### TasksGetAssociatedTasksFromCompanyEb48D54F

- **Signature**: `TasksGetAssociatedTasksFromCompanyEb48D54F(TasksGetAssociatedTasksFromCompanyEb48D54FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `CompanyId`
- **Query params (wire ← C#)**: `showFor` ← `ShowFor`, `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>`
- **Error**: `ApiException<TasksGetAssociatedTasksFromCompanyEb48D54FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksGetAssociatedTasksFromCompanyEb48D54FRequest` | `src/Act/Requests/Tasks/TasksGetAssociatedTasksFromCompanyEb48D54FRequest.cs` |
| `ShowFor` | `src/Act/Models/Enums/ShowFor.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksGetAssociatedTasksFromCompanyEb48D54FError` | `src/Act/Errors/TasksGetAssociatedTasksFromCompanyEb48D54FError.cs` |

### TasksGetAssociatedTasksFromContact416Bb7A5

- **Signature**: `TasksGetAssociatedTasksFromContact416Bb7A5(TasksGetAssociatedTasksFromContact416Bb7A5Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>`
- **Error**: `ApiException<TasksGetAssociatedTasksFromContact416Bb7A5Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksGetAssociatedTasksFromContact416Bb7A5Request` | `src/Act/Requests/Tasks/TasksGetAssociatedTasksFromContact416Bb7A5Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksGetAssociatedTasksFromContact416Bb7A5Error` | `src/Act/Errors/TasksGetAssociatedTasksFromContact416Bb7A5Error.cs` |

### TasksGetAssociatedTasksFromGroupDcedde6D

- **Signature**: `TasksGetAssociatedTasksFromGroupDcedde6D(TasksGetAssociatedTasksFromGroupDcedde6DRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `GroupId`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>`
- **Error**: `ApiException<TasksGetAssociatedTasksFromGroupDcedde6DError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksGetAssociatedTasksFromGroupDcedde6DRequest` | `src/Act/Requests/Tasks/TasksGetAssociatedTasksFromGroupDcedde6DRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksGetAssociatedTasksFromGroupDcedde6DError` | `src/Act/Errors/TasksGetAssociatedTasksFromGroupDcedde6DError.cs` |

### TasksGetAssociatedTasksFromOpportunityA2697D87

- **Signature**: `TasksGetAssociatedTasksFromOpportunityA2697D87(TasksGetAssociatedTasksFromOpportunityA2697D87Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `OpportunityId`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>`
- **Error**: `ApiException<TasksGetAssociatedTasksFromOpportunityA2697D87Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksGetAssociatedTasksFromOpportunityA2697D87Request` | `src/Act/Requests/Tasks/TasksGetAssociatedTasksFromOpportunityA2697D87Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksGetAssociatedTasksFromOpportunityA2697D87Error` | `src/Act/Errors/TasksGetAssociatedTasksFromOpportunityA2697D87Error.cs` |

### TasksGetRecurringTasks662Bb41B

- **Signature**: `TasksGetRecurringTasks662Bb41B(TasksGetRecurringTasks662Bb41BRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`, `restriction` ← `Restriction`, `filterBy` ← `FilterBy`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesActivitySeries>`
- **Error**: `ApiException<TasksGetRecurringTasks662Bb41BError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksGetRecurringTasks662Bb41BRequest` | `src/Act/Requests/Tasks/TasksGetRecurringTasks662Bb41BRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `Restriction` | `src/Act/Models/Enums/Restriction.cs` |
| `FilterBy` | `src/Act/Models/Enums/FilterBy.cs` |
| `ActWebApiModelsActivitiesActivitySeries` | `src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs` |
| `TasksGetRecurringTasks662Bb41BError` | `src/Act/Errors/TasksGetRecurringTasks662Bb41BError.cs` |

### TasksGetRecurringTasks6D8Fb44E

- **Signature**: `TasksGetRecurringTasks6D8Fb44E(TasksGetRecurringTasks6D8Fb44ERequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecurringId`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivitySeries`
- **Error**: `ApiException<TasksGetRecurringTasks6D8Fb44EError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksGetRecurringTasks6D8Fb44ERequest` | `src/Act/Requests/Tasks/TasksGetRecurringTasks6D8Fb44ERequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsActivitiesActivitySeries` | `src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs` |
| `TasksGetRecurringTasks6D8Fb44EError` | `src/Act/Errors/TasksGetRecurringTasks6D8Fb44EError.cs` |

### TasksGetTaskAlarmUpdates31784C81

- **Signature**: `TasksGetTaskAlarmUpdates31784C81(TasksGetTaskAlarmUpdates31784C81Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ActivityIds`
- **Query params (wire ← C#)**: `activityIds` ← `ActivityIds`
- **Returns**: `ActWebApiModelsActivitiesAlarmedActivityChanges`
- **Error**: `ApiException<TasksGetTaskAlarmUpdates31784C81Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksGetTaskAlarmUpdates31784C81Request` | `src/Act/Requests/Tasks/TasksGetTaskAlarmUpdates31784C81Request.cs` |
| `ActWebApiModelsActivitiesAlarmedActivityChanges` | `src/Act/Models/ActWebApiModelsActivitiesAlarmedActivityChanges.cs` |
| `TasksGetTaskAlarmUpdates31784C81Error` | `src/Act/Errors/TasksGetTaskAlarmUpdates31784C81Error.cs` |

### TasksGetTaskAlarmsE7125A25

- **Signature**: `TasksGetTaskAlarmsE7125A25(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesAlarmedActivity>`
- **Error**: `ApiException<TasksGetTaskAlarmsE7125A25Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsActivitiesAlarmedActivity` | `src/Act/Models/ActWebApiModelsActivitiesAlarmedActivity.cs` |
| `TasksGetTaskAlarmsE7125A25Error` | `src/Act/Errors/TasksGetTaskAlarmsE7125A25Error.cs` |

### TasksGetTaskPriorities7082F9Ff

- **Signature**: `TasksGetTaskPriorities7082F9Ff(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsActivitiesActivityPriority`
- **Error**: `ApiException<TasksGetTaskPriorities7082F9FfError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActWebApiModelsActivitiesActivityPriority` | `src/Act/Models/ActWebApiModelsActivitiesActivityPriority.cs` |
| `TasksGetTaskPriorities7082F9FfError` | `src/Act/Errors/TasksGetTaskPriorities7082F9FfError.cs` |

### TasksGetTasks82532732

- **Signature**: `TasksGetTasks82532732(TasksGetTasks82532732Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>`
- **Error**: `ApiException<TasksGetTasks82532732Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksGetTasks82532732Request` | `src/Act/Requests/Tasks/TasksGetTasks82532732Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksGetTasks82532732Error` | `src/Act/Errors/TasksGetTasks82532732Error.cs` |

### TasksGetTasks95690A14

- **Signature**: `TasksGetTasks95690A14(TasksGetTasks95690A14Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskIds`
- **Query params (wire ← C#)**: `taskIds` ← `TaskIds`, `format` ← `Format`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>`
- **Error**: `ApiException<TasksGetTasks95690A14Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksGetTasks95690A14Request` | `src/Act/Requests/Tasks/TasksGetTasks95690A14Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksGetTasks95690A14Error` | `src/Act/Errors/TasksGetTasks95690A14Error.cs` |

### TasksGetTasksA7Ae9362

- **Signature**: `TasksGetTasksA7Ae9362(TasksGetTasksA7Ae9362Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivityOccurrence`
- **Error**: `ApiException<TasksGetTasksA7Ae9362Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksGetTasksA7Ae9362Request` | `src/Act/Requests/Tasks/TasksGetTasksA7Ae9362Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksGetTasksA7Ae9362Error` | `src/Act/Errors/TasksGetTasksA7Ae9362Error.cs` |

### TasksPatchRecurringTasksAe95Dd6C

- **Signature**: `TasksPatchRecurringTasksAe95Dd6C(TasksPatchRecurringTasksAe95Dd6CRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecurringId`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivitySeries`
- **Error**: `ApiException<TasksPatchRecurringTasksAe95Dd6CError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPatchRecurringTasksAe95Dd6CRequest` | `src/Act/Requests/Tasks/TasksPatchRecurringTasksAe95Dd6CRequest.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsActivitiesRecurSpecVariantVdwzqe` | `src/Act/Models/ActWebApiModelsActivitiesRecurSpecVariantVdwzqe.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsActivitiesEmbededActivityContact` | `src/Act/Models/ActWebApiModelsActivitiesEmbededActivityContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsActivitiesActivitySeries` | `src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs` |
| `TasksPatchRecurringTasksAe95Dd6CError` | `src/Act/Errors/TasksPatchRecurringTasksAe95Dd6CError.cs` |

### TasksPatchTasks419Eca90

- **Signature**: `TasksPatchTasks419Eca90(TasksPatchTasks419Eca90Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivityOccurrence`
- **Error**: `ApiException<TasksPatchTasks419Eca90Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPatchTasks419Eca90Request` | `src/Act/Requests/Tasks/TasksPatchTasks419Eca90Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsActivitiesRecurSpecVariantVdwzqe` | `src/Act/Models/ActWebApiModelsActivitiesRecurSpecVariantVdwzqe.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsActivitiesEmbededActivityContact` | `src/Act/Models/ActWebApiModelsActivitiesEmbededActivityContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksPatchTasks419Eca90Error` | `src/Act/Errors/TasksPatchTasks419Eca90Error.cs` |

### TasksPostRecurringTask6D08C5A4

- **Signature**: `TasksPostRecurringTask6D08C5A4(TasksPostRecurringTask6D08C5A4Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivitySeries`
- **Error**: `ApiException<TasksPostRecurringTask6D08C5A4Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPostRecurringTask6D08C5A4Request` | `src/Act/Requests/Tasks/TasksPostRecurringTask6D08C5A4Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsActivitiesRecurSpecVariantVdwzqe` | `src/Act/Models/ActWebApiModelsActivitiesRecurSpecVariantVdwzqe.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsActivitiesEmbededActivityContact` | `src/Act/Models/ActWebApiModelsActivitiesEmbededActivityContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsActivitiesActivitySeries` | `src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs` |
| `TasksPostRecurringTask6D08C5A4Error` | `src/Act/Errors/TasksPostRecurringTask6D08C5A4Error.cs` |

### TasksPostScheduledForActivity8C8B84E3

- **Signature**: `TasksPostScheduledForActivity8C8B84E3(TasksPostScheduledForActivity8C8B84E3Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `UserId`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivityOccurrence`
- **Error**: `ApiException<TasksPostScheduledForActivity8C8B84E3Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPostScheduledForActivity8C8B84E3Request` | `src/Act/Requests/Tasks/TasksPostScheduledForActivity8C8B84E3Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsActivitiesRecurSpecVariantVdwzqe` | `src/Act/Models/ActWebApiModelsActivitiesRecurSpecVariantVdwzqe.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsActivitiesEmbededActivityContact` | `src/Act/Models/ActWebApiModelsActivitiesEmbededActivityContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksPostScheduledForActivity8C8B84E3Error` | `src/Act/Errors/TasksPostScheduledForActivity8C8B84E3Error.cs` |

### TasksPostTasks87E31868

- **Signature**: `TasksPostTasks87E31868(TasksPostTasks87E31868Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivityOccurrence`
- **Error**: `ApiException<TasksPostTasks87E31868Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPostTasks87E31868Request` | `src/Act/Requests/Tasks/TasksPostTasks87E31868Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsActivitiesRecurSpecVariantVdwzqe` | `src/Act/Models/ActWebApiModelsActivitiesRecurSpecVariantVdwzqe.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsActivitiesEmbededActivityContact` | `src/Act/Models/ActWebApiModelsActivitiesEmbededActivityContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksPostTasks87E31868Error` | `src/Act/Errors/TasksPostTasks87E31868Error.cs` |

### TasksPutAssociatedTasksFromContact70092312

- **Signature**: `TasksPutAssociatedTasksFromContact70092312(TasksPutAssociatedTasksFromContact70092312Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContactId`, `TaskId`
- **Returns**: `ActWebApiModelsActivitiesActivityOccurrence`
- **Error**: `ApiException<TasksPutAssociatedTasksFromContact70092312Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutAssociatedTasksFromContact70092312Request` | `src/Act/Requests/Tasks/TasksPutAssociatedTasksFromContact70092312Request.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksPutAssociatedTasksFromContact70092312Error` | `src/Act/Errors/TasksPutAssociatedTasksFromContact70092312Error.cs` |

### TasksPutClearAllTaskAlarmsBfab9D20

- **Signature**: `TasksPutClearAllTaskAlarmsBfab9D20(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksPutClearAllTaskAlarmsBfab9D20Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutClearAllTaskAlarmsBfab9D20Error` | `src/Act/Errors/TasksPutClearAllTaskAlarmsBfab9D20Error.cs` |

### TasksPutClearTask0212212A

- **Signature**: `TasksPutClearTask0212212A(TasksPutClearTask0212212ARequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ActWebApiModelsActivitiesClearActivity`
- **Error**: `ApiException<TasksPutClearTask0212212AError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutClearTask0212212ARequest` | `src/Act/Requests/Tasks/TasksPutClearTask0212212ARequest.cs` |
| `ActWebApiModelsTasksClearResultType` | `src/Act/Models/ActWebApiModelsTasksClearResultType.cs` |
| `ActWebApiModelsTasksClearTaskHistory` | `src/Act/Models/ActWebApiModelsTasksClearTaskHistory.cs` |
| `ActWebApiModelsActivitiesClearActivity` | `src/Act/Models/ActWebApiModelsActivitiesClearActivity.cs` |
| `TasksPutClearTask0212212AError` | `src/Act/Errors/TasksPutClearTask0212212AError.cs` |

### TasksPutClearTask4Bc27298

- **Signature**: `TasksPutClearTask4Bc27298(TasksPutClearTask4Bc27298Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `ActWebApiModelsActivitiesClearActivity`
- **Error**: `ApiException<TasksPutClearTask4Bc27298Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutClearTask4Bc27298Request` | `src/Act/Requests/Tasks/TasksPutClearTask4Bc27298Request.cs` |
| `ActWebApiModelsTasksClearResultType` | `src/Act/Models/ActWebApiModelsTasksClearResultType.cs` |
| `ActWebApiModelsTasksClearTaskHistory` | `src/Act/Models/ActWebApiModelsTasksClearTaskHistory.cs` |
| `ActWebApiModelsActivitiesClearActivity` | `src/Act/Models/ActWebApiModelsActivitiesClearActivity.cs` |
| `TasksPutClearTask4Bc27298Error` | `src/Act/Errors/TasksPutClearTask4Bc27298Error.cs` |

### TasksPutClearTaskAlarmsA1Bc070F

- **Signature**: `TasksPutClearTaskAlarmsA1Bc070F(TasksPutClearTaskAlarmsA1Bc070FRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ActWebApiModelsActivitiesClearActivity`
- **Error**: `ApiException<TasksPutClearTaskAlarmsA1Bc070FError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutClearTaskAlarmsA1Bc070FRequest` | `src/Act/Requests/Tasks/TasksPutClearTaskAlarmsA1Bc070FRequest.cs` |
| `ActWebApiModelsActivitiesClearActivity` | `src/Act/Models/ActWebApiModelsActivitiesClearActivity.cs` |
| `TasksPutClearTaskAlarmsA1Bc070FError` | `src/Act/Errors/TasksPutClearTaskAlarmsA1Bc070FError.cs` |

### TasksPutClearTaskAlarmsMulti6D1600Dd

- **Signature**: `TasksPutClearTaskAlarmsMulti6D1600Dd(TasksPutClearTaskAlarmsMulti6D1600DdRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksPutClearTaskAlarmsMulti6D1600DdError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutClearTaskAlarmsMulti6D1600DdRequest` | `src/Act/Requests/Tasks/TasksPutClearTaskAlarmsMulti6D1600DdRequest.cs` |
| `TasksPutClearTaskAlarmsMulti6D1600DdError` | `src/Act/Errors/TasksPutClearTaskAlarmsMulti6D1600DdError.cs` |

### TasksPutDuplicateTasks207483Be

- **Signature**: `TasksPutDuplicateTasks207483Be(TasksPutDuplicateTasks207483BeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>`
- **Error**: `ApiException<TasksPutDuplicateTasks207483BeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutDuplicateTasks207483BeRequest` | `src/Act/Requests/Tasks/TasksPutDuplicateTasks207483BeRequest.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksPutDuplicateTasks207483BeError` | `src/Act/Errors/TasksPutDuplicateTasks207483BeError.cs` |

### TasksPutDuplicateTasks315F2Fb1

- **Signature**: `TasksPutDuplicateTasks315F2Fb1(TasksPutDuplicateTasks315F2Fb1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `IReadOnlyList<ActWebApiModelsActivitiesActivityOccurrence>`
- **Error**: `ApiException<TasksPutDuplicateTasks315F2Fb1Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutDuplicateTasks315F2Fb1Request` | `src/Act/Requests/Tasks/TasksPutDuplicateTasks315F2Fb1Request.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksPutDuplicateTasks315F2Fb1Error` | `src/Act/Errors/TasksPutDuplicateTasks315F2Fb1Error.cs` |

### TasksPutMarkAllTaskSnoozeAlarmsRead25Db106B

- **Signature**: `TasksPutMarkAllTaskSnoozeAlarmsRead25Db106B(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksPutMarkAllTaskSnoozeAlarmsRead25Db106BError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutMarkAllTaskSnoozeAlarmsRead25Db106BError` | `src/Act/Errors/TasksPutMarkAllTaskSnoozeAlarmsRead25Db106BError.cs` |

### TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86

- **Signature**: `TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86(TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Request` | `src/Act/Requests/Tasks/TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Request.cs` |
| `TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Error` | `src/Act/Errors/TasksPutMarkTaskSnoozeAlarmsRead3A2Bcc86Error.cs` |

### TasksPutRecurringTask0777Aa11

- **Signature**: `TasksPutRecurringTask0777Aa11(TasksPutRecurringTask0777Aa11Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `RecurringId`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivitySeries`
- **Error**: `ApiException<TasksPutRecurringTask0777Aa11Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutRecurringTask0777Aa11Request` | `src/Act/Requests/Tasks/TasksPutRecurringTask0777Aa11Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsActivitiesRecurSpecVariantVdwzqe` | `src/Act/Models/ActWebApiModelsActivitiesRecurSpecVariantVdwzqe.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsActivitiesEmbededActivityContact` | `src/Act/Models/ActWebApiModelsActivitiesEmbededActivityContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsActivitiesActivitySeries` | `src/Act/Models/ActWebApiModelsActivitiesActivitySeries.cs` |
| `TasksPutRecurringTask0777Aa11Error` | `src/Act/Errors/TasksPutRecurringTask0777Aa11Error.cs` |

### TasksPutScheduledForActivity625Fbbdc

- **Signature**: `TasksPutScheduledForActivity625Fbbdc(TasksPutScheduledForActivity625FbbdcRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`, `UserId`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksPutScheduledForActivity625FbbdcError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutScheduledForActivity625FbbdcRequest` | `src/Act/Requests/Tasks/TasksPutScheduledForActivity625FbbdcRequest.cs` |
| `TasksPutScheduledForActivity625FbbdcError` | `src/Act/Errors/TasksPutScheduledForActivity625FbbdcError.cs` |

### TasksPutSnoozeTaskAlarms0Badf053

- **Signature**: `TasksPutSnoozeTaskAlarms0Badf053(TasksPutSnoozeTaskAlarms0Badf053Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Error**: `ApiException<TasksPutSnoozeTaskAlarms0Badf053Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutSnoozeTaskAlarms0Badf053Request` | `src/Act/Requests/Tasks/TasksPutSnoozeTaskAlarms0Badf053Request.cs` |
| `TasksPutSnoozeTaskAlarms0Badf053Error` | `src/Act/Errors/TasksPutSnoozeTaskAlarms0Badf053Error.cs` |

### TasksPutTasksF1B2C288

- **Signature**: `TasksPutTasksF1B2C288(TasksPutTasksF1B2C288Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Query params (wire ← C#)**: `format` ← `Format`
- **Returns**: `ActWebApiModelsActivitiesActivityOccurrence`
- **Error**: `ApiException<TasksPutTasksF1B2C288Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TasksPutTasksF1B2C288Request` | `src/Act/Requests/Tasks/TasksPutTasksF1B2C288Request.cs` |
| `Format` | `src/Act/Models/Enums/Format.cs` |
| `ActWebApiModelsAttachmentsAttachmentVariantEvjgva` | `src/Act/Models/ActWebApiModelsAttachmentsAttachmentVariantEvjgva.cs` |
| `ActWebApiModelsActivitiesRecurSpecVariantVdwzqe` | `src/Act/Models/ActWebApiModelsActivitiesRecurSpecVariantVdwzqe.cs` |
| `ActWebApiModelsCompaniesEmbeddedCompany` | `src/Act/Models/ActWebApiModelsCompaniesEmbeddedCompany.cs` |
| `ActWebApiModelsActivitiesEmbededActivityContact` | `src/Act/Models/ActWebApiModelsActivitiesEmbededActivityContact.cs` |
| `ActWebApiModelsGroupsEmbeddedGroup` | `src/Act/Models/ActWebApiModelsGroupsEmbeddedGroup.cs` |
| `ActWebApiModelsOpportunitiesEmbeddedOpportunity` | `src/Act/Models/ActWebApiModelsOpportunitiesEmbeddedOpportunity.cs` |
| `ActWebApiModelsActivitiesActivityOccurrence` | `src/Act/Models/ActWebApiModelsActivitiesActivityOccurrence.cs` |
| `TasksPutTasksF1B2C288Error` | `src/Act/Errors/TasksPutTasksF1B2C288Error.cs` |

