<!-- Generated file — do not edit; regenerated with the SDK. -->

# SDK map — Act (.NET)

> A generated table of contents for this SDK. Consult this map and its sub-pages to learn signatures, error types, and server/auth wiring **by lookup**. Model shapes and enum values are *not* duplicated here — the map names the file declaring each type; read the shape there. The compiler is the backstop: a wrong name fails to build.

|  |  |
| --- | --- |
| SDK display name | Act |
| Root namespace | `Act` |
| Target frameworks | `net10.0`, `netstandard2.0` (C# `LangVersion 14`, `Nullable enable`) |
| API spec version | `v1` |
| Generator | APIMatic |

Staleness check: the API spec version above changes when the SDK is regenerated from a new spec. If a lookup here fails to compile, trust the compiler and re-read the source file named in the row.

All `Source` paths on this map and its sub-pages are relative to the **SDK root** — the directory holding this file — never to the page that carries them; the project file is `src/Act/Act.csproj`. Open them as-is from the SDK root, from any page; if the SDK sits under a subdirectory of a larger repo, prefix that subdirectory.

---

## Getting a client

```csharp
var httpClient = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
// TODO: configure more client options here
var options = new ActClientOptions { Environment = ServerEnvironment.Production };
var client = new ActClient(httpClient, options);
```

DI alternative (`services.AddActClient`):

```csharp
services.AddActClient(options =>
{
    options.Environment = ServerEnvironment.Production;
    // TODO: configure more client options here
});
```

Every API group is a property on the client (e.g. `client.ActivitySeries`). Source: `src/Act/ActClient.cs`. The only constructor is `ActClient(HttpClient httpClient, ActClientOptions options)`.

All `ActClientOptions` properties (source: `src/Act/ActClientOptions.cs`):

| Property | Type |
| --- | --- |
| `Environment` | `ServerEnvironment` |
| `Retry` | `RetryOptions` |
| `Logging` | `LoggingOptions` |
| `TimeProvider` | `TimeProvider` |
| `Server` | `ServerOptions` |
| `Timeout` | `TimeSpan` |
| `StreamReadTimeout` | `TimeSpan` |
| `Hooks` | `IReadOnlyList<SdkHook>` |

`ServerEnvironment` (source: `src/Act/Servers/ServerEnvironment.cs`, namespace `Act.Servers`)

`RetryOptions` members (namespace `Act.Core.Configuration` — add `using Act.Core.Configuration;`; source: `src/Act/Core/Configuration/RetryOptions.cs`; every member has a default, so set only what you change, and `RetryOptions.Disabled()` turns retries off):

| Member | Type | Default |
| --- | --- | --- |
| `StatusCodesToRetry` | `IReadOnlyList<HttpStatusCode>` | 408, 425, 429, 500, 502, 503, 504 |
| `IdempotentMethods` | `IReadOnlyList<HttpMethod>` | `GET`, `HEAD`, `PUT`, `DELETE`, `OPTIONS` |
| `MaxRetries` | `int` | 3 |
| `Delay` | `TimeSpan` | 1 s |
| `BackoffFactor` | `double` | 2 |
| `MaxJitter` | `TimeSpan` | 500 ms |

---

## Error-handling model (read once — applies to every operation)

Operations are **throw-based**. On an error status the SDK throws `ApiException<TError>` (`src/Act/Core/Exceptions/ApiException.cs`, namespace `Act.Core.Exceptions`) exposing `.Error` of type `TError` beside the `StatusCode`, `Headers` and `ContentType` of the response. There are two cases:

- **Case A — typed error.** `TError` is a generated `…Error : ApiError` class (namespace `Act.Errors`) with status-specific `TryGet…(out …)` accessors (each returns `true` when that shape is present) plus the inherited `TryGetRawError([NotNullWhen(true)] out RawError? error)` fallback, and an exhaustive `Match` pair — `Match<TResult>(Func<T, TResult> on{Arm}…, Func<RawError, TResult> otherwise)` and its `Action` twin — with one `on…` arm per accessor, in the ordinal order of their names, and a required `otherwise` that receives the `RawError` of a status the operation does not declare. The operation blocks name the exact `TryGet…` methods and the HTTP status each maps to.
- **Case B — raw error.** `TError` is `RawError` (`src/Act/Core/ErrorResponse/RawError.cs`, namespace `Act.Core.ErrorResponse`): `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?`.

⚠ Each of the three lives in its own namespace. `src/Act/Core/` holds several namespaces, so a catch block naming `ApiException<T>`, a typed `{Operation}Error` and `RawError` together needs a `using` for each.

`ApiException<TError>` is one leaf of the `SdkException` family (`src/Act/Core/Exceptions/SdkException.cs`): a request that produced no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match its declared type as `ResponseDeserializationException`, and a required credential that is not configured, or one that could not be applied, as `AuthSchemeException`. Every one of them names the failed call. The full table is in [README → Error Handling](README.md#error-handling).

Core error types (`src/Act/Core/ErrorResponse/`) — public members with their **declared types**, verbatim from source:

| Type | Public members | Source |
| --- | --- | --- |
| `ApiError` — abstract base of the 409 typed error classes in `src/Act/Errors/` | `TryGetRawError([NotNullWhen(true)] out RawError? error): bool` | `src/Act/Core/ErrorResponse/ApiError.cs` |
| `RawError` | `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | `src/Act/Core/ErrorResponse/RawError.cs` |

Every accessor over a reference-type payload, on a typed error and on a `OneOf`/`AnyOf` union alike, is `[NotNullWhen(true)] out T?`: read the value inside the `if`, where the compiler has narrowed it; a value-type payload (`long`, `JsonElement`) stays a bare `out`.

Typed-error payload shapes (the `out` types in each operation page's error-accessor cells) are ordinary records/unions — no special handling. The operation's **Type sources** table gives the file that declares each one; read field names, declared types, and JSON wire names there, as for any other model.

```csharp
try
{
    var response = await client.ActivitySeries.ActivitySeriesDeleteDeprecatedFbe2Ffcb(
        new ActivitySeriesDeleteDeprecatedFbe2FfcbRequest { Id = "some example string" });
}
catch (ApiException<ActivitySeriesDeleteDeprecatedFbe2FfcbError> ex)
{
    // Case A — typed error
    if (ex.Error.TryGetNoContent(out var error))
    {
        // Handle 400, 401, 404, 500
    }
    else if (ex.Error.TryGetRawError(out var raw))
    {
        // Any other error status
    }
}
catch (ApiException<RawError> ex)
{
    // Case B — raw error
    // ex.Error.StatusCode, ex.Error.ReadAsString(), ex.Error.ReadAsJson<T>()
}
```

**No-throw (`…Result`) variants: absent across this SDK** — every operation is throw-only. Of **410 operations**, **409 are Case A (typed)** and **1 is Case B (raw)**.

---

## Operations — by controller (31 groups, 410 operations)

Each links to a sub-page with one row per operation: signature, the request record's required members, query-param wire names (with the serialization style where the spec declares one), return type, error Case A/B, and Case A's typed accessors with their statuses. Each operation also carries a **Type sources** table — every type it names, with the file that declares it — so resolving a body, return, or error payload to its source is a lookup, never a search. `RawError` is excluded there (its members and path are above); an operation with no table names nothing but primitives and `RawError`.

**Each row states what is specific to its operation. Everything below holds for EVERY operation unless that operation's row says otherwise, so a row silent on one of these points is telling you the default here applies — take it and move on rather than opening the source to confirm it.**

| Applies to every operation | Stated where | A row appears only when |
| --- | --- | --- |
| **Throw-only** — no `…Result`/no-throw variant exists anywhere in this SDK | this page, Error-handling model | a no-throw sibling exists (none do at this SDK version) |
| **No pagination** — the operation returns a single response, not a `Pageable` | here | pagination is offered — the block carries a **Pagination** bullet naming the posture (page-, offset-, cursor- or link-based, or the `page`-without-page-size case) |
| **Case B error accessors are always these four** — `StatusCode: HttpStatusCode` · `ReadAsBytes(): ReadOnlyMemory<byte>` · `ReadAsString(): string` · `ReadAsJson<T>(): T?` | the `RawError` row above | never — a `Case B` label always implies exactly these four; Case A rows list their own typed accessors |
| **Server group `Default`** — base URL per Servers & auth below | here | the operation is on another group — its block carries a **Server group** bullet |
| **Inputs are one request record** — an operation that takes input takes a single request record as its first parameter; build it with an object initializer, using the property names in the record's source (its file is in the operation's **Type sources**). A member the row does not list as required is optional or already carries the spec's default | here | never — it always holds |

**The HTTP verb and route live on the operation itself**, in the source file named at the top of its operations page. This map is method-first: the C# method is the interface you call. When something wire-level needs the route — reproducing a raw request, pointing the client at a mock, reading a provider-side log — read it from that file; do not reconstruct it from memory or infer it from the method name.

**The endpoint's behavioural prose lives there too**, as the XML `<remarks>` on the method. Rows here give you the contract — names, types, shapes, errors. Where an operation's *semantics* decide what you must pass — a parameter whose value changes server-side behaviour, an ordering or exclusivity rule between fields — that is what `<remarks>` settles; read it there rather than filling it in from memory.

| Controller (`client.X`) | Ops | Page |
| --- | --- | --- |
| `ActivitySeries` | 6 | [map/operations/ActivitySeries.md](map/operations/ActivitySeries.md) |
| `Analytics` | 29 | [map/operations/Analytics.md](map/operations/Analytics.md) |
| `Cors` | 4 | [map/operations/Cors.md](map/operations/Cors.md) |
| `Calendar` | 4 | [map/operations/Calendar.md](map/operations/Calendar.md) |
| `Companies` | 23 | [map/operations/Companies.md](map/operations/Companies.md) |
| `Configurations` | 10 | [map/operations/Configurations.md](map/operations/Configurations.md) |
| `Contacts` | 33 | [map/operations/Contacts.md](map/operations/Contacts.md) |
| `CustomEntities` | 5 | [map/operations/CustomEntities.md](map/operations/CustomEntities.md) |
| `Database` | 13 | [map/operations/Database.md](map/operations/Database.md) |
| `DocumentTypes` | 4 | [map/operations/DocumentTypes.md](map/operations/DocumentTypes.md) |
| `Documents` | 9 | [map/operations/Documents.md](map/operations/Documents.md) |
| `Geographics` | 5 | [map/operations/Geographics.md](map/operations/Geographics.md) |
| `Groups` | 29 | [map/operations/Groups.md](map/operations/Groups.md) |
| `History` | 13 | [map/operations/History.md](map/operations/History.md) |
| `HistoryTypes` | 5 | [map/operations/HistoryTypes.md](map/operations/HistoryTypes.md) |
| `Import` | 4 | [map/operations/Import.md](map/operations/Import.md) |
| `MarketingAutomations` | 3 | [map/operations/MarketingAutomations.md](map/operations/MarketingAutomations.md) |
| `MetadataInfo` | 22 | [map/operations/MetadataInfo.md](map/operations/MetadataInfo.md) |
| `Notes` | 16 | [map/operations/Notes.md](map/operations/Notes.md) |
| `Opportunities` | 45 | [map/operations/Opportunities.md](map/operations/Opportunities.md) |
| `Preferences` | 12 | [map/operations/Preferences.md](map/operations/Preferences.md) |
| `Products` | 6 | [map/operations/Products.md](map/operations/Products.md) |
| `SecondaryContacts` | 7 | [map/operations/SecondaryContacts.md](map/operations/SecondaryContacts.md) |
| `SupplementalFiles` | 16 | [map/operations/SupplementalFiles.md](map/operations/SupplementalFiles.md) |
| `SyncData` | 4 | [map/operations/SyncData.md](map/operations/SyncData.md) |
| `SystemApi` | 5 | [map/operations/SystemApi.md](map/operations/SystemApi.md) |
| `TaskTypes` | 8 | [map/operations/TaskTypes.md](map/operations/TaskTypes.md) |
| `Tasks` | 37 | [map/operations/Tasks.md](map/operations/Tasks.md) |
| `Teams` | 7 | [map/operations/Teams.md](map/operations/Teams.md) |
| `Users` | 17 | [map/operations/Users.md](map/operations/Users.md) |
| `WebhooksApi` | 9 | [map/operations/WebhooksApi.md](map/operations/WebhooksApi.md) |

---

## Models — where they live, how to build them

**Shapes live only in the source.** Every file under `src/Act/Models/`, `src/Act/Errors/` and `src/Act/Requests/` declares exactly one public type, named after the file, and no two share a name — so a type name *is* its path. Take it from the operation's **Type sources** table, or build it from the kind's directory below. Never grep for a type.

| Group | Count | Directory (file = `<TypeName>.cs`) |
| --- | --- | --- |
| Records (plain `record` data models) | 179 | `src/Act/Models/` |
| Enums (`OpenStringEnum<T>` / `OpenIntEnum<T>`) — C# member names + wire values | 46 | `src/Act/Models/Enums/` |
| Typed error classes (`: ApiError`, one per Case A operation) | 409 | `src/Act/Errors/` |
| Request records (one per operation that takes input; never serialized) | 347 | `src/Act/Requests/` — a controller's records sit in a folder named after it (an operation with several tags is filed under the first tag it declares) |

Conventions: records are immutable, `init`-only; `required` properties must be set in the object initializer; `T?` is optional. A field's wire name is its `[JsonPropertyName]` and often differs from the C# name (`AmountInCents` ↔ `amount_in_cents`) — read it off the property, don't derive it. `OneOf`/`AnyOf` unions wrap `Optional<T>` variants — build via static factory or implicit conversion, read one variant via `TryGet…(out …)` or branch over all of them with the generated `Match`, which takes one `on{Variant}` handler per variant in declaration order and then `otherwise`, which receives the raw `JsonElement` of a value the SDK could not place: unions are open on read, so an unrecognised discriminator value or a body no variant accepts lands in `TryGetUnknown(out JsonElement)` and re-serializes verbatim; pass handlers by name, and treat an added or moved variant as a breaking change; `AllOf` compositions are not unions — every constituent is a `required` property, so set them all, and those constituent properties carry no `[JsonPropertyName]` and have no wire name of their own, because the generated converter flattens each constituent's own fields directly into the one parent JSON object. Enums are **not** C# enums — use the static members, whose names are PascalCase even when the wire value isn't (`CollectionMethod.Invoice`, not `.invoice`); there is no public factory, so resolve a raw value with `TryGetKnownValue` and branch with the generated `Match`, whose `otherwise` arm receives any value the SDK does not declare.

Namespaces by content type (add `using` accordingly):

| Contents | Namespace |
| --- | --- |
| Client & options (root) | `Act` |
| Operation controllers (`src/Act/Api/`) | `Act.Api` |
| Records (`src/Act/Models/`) | `Act.Models` |
| Enums (`src/Act/Models/Enums/`) | `Act.Models.Enums` |
| Error classes (`src/Act/Errors/`) | `Act.Errors` |
| Request records (`src/Act/Requests/`) | `Act.Requests` — plus `.<Controller>` for a controller's records (an operation with several tags is filed under the first tag it declares) |

---

## Servers & auth

**Auth — none.** The spec declares no security schemes; the client sends no credentials.

**Environments.** `options.Environment` selects the target environment (`src/Act/Servers/ServerEnvironment.cs`):

| Environment | Value | Hosting |
| --- | --- | --- |
| `ServerEnvironment.Production` *(default)* | `production` | — |

**1 server group.** Base-URL templates and override points (`options.Server.…`):

| Group | `Production` base URL | Override point |
| --- | --- | --- |
| `Default` | `https://apimta.act.com/act.web.api` | `options.Server.Default.Production.BaseUrl` |

Retry/resilience is configurable via `options.Retry` (`RetryOptions`) and `options.Timeout`, the per-attempt timeout.

