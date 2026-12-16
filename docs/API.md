# RagGuard API reference

Namespace `DataFence.RagGuard`. Dependency injection helpers are included in `DataFence.RagGuard.dll` and remain in the `DataFence.RagGuard.DependencyInjection` namespace. Their `IServiceCollection` types come from the external `Microsoft.Extensions.DependencyInjection.Abstractions` package; Microsoft assemblies are not bundled into RagGuard.

## Options are fixed at construction

RagGuard copies its options when you create it and rejects a null options object. It does not otherwise validate option values at construction. Changing the options object afterwards has no effect on a component that already exists, and no error or warning is raised. This is deliberate: a setting can never change while an async call is running. To apply a change, create a new RagGuard from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data is not part of the options and is unaffected.

## RagGuard

The built-in checks are rule-based and in-process. RagGuard keeps no per-request state between evaluations; customer-provided hooks must be safe for their intended concurrent use.

### Constructors

| Constructor | Parameters | Description |
|---|---|---|
| `RagGuard()` | none | Creates a guard with default options. |
| `RagGuard(...)` | `RagGuardOptions options`, `IAuditLog? auditLog = null`, `IEnumerable<IChunkInspector>? inspectors = null`, `IEnumerable<IChunkPolicy>? policies = null` | Creates a guard with your settings and optional hooks. The guard keeps its own copy of the options, so later changes to the options object do not affect it. |

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Options` | `RagGuardOptions` | a copy of the options passed in | The settings in use. Changing this copy does not affect the guard. |

### Methods

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Evaluate` | `IEnumerable<DocumentChunk> chunks`, `ClaimsPrincipal user`, `string? correlationId = null` | `RagEvaluationResult` | `ArgumentNullException`, `InvalidOperationException` (an inspector or policy has no synchronous implementation), `RagGuardSecurityException` (only with `QuarantineAndThrow`) | Runs the pipeline for one caller on the calling thread. Use `EvaluateAsync` for an asynchronous-only inspector or policy. |
| `Evaluate` | `IEnumerable<DocumentChunk> chunks` | `RagEvaluationResult` | `ArgumentNullException`, `InvalidOperationException` (an inspector or policy has no synchronous implementation), `RagGuardSecurityException` (only with `QuarantineAndThrow`) | Runs the pipeline without a signed-in user; user-based access checks are skipped. |
| `EvaluateAsync` | `IEnumerable<DocumentChunk> chunks`, `ClaimsPrincipal user`, `CancellationToken cancellationToken = default`, `string? correlationId = null` | `ValueTask<RagEvaluationResult>` | `ArgumentNullException`, `OperationCanceledException` (caller cancelled), `RagGuardSecurityException` (only with `QuarantineAndThrow`) | Runs the pipeline asynchronously for one caller. |
| `EvaluateAsync` | `IEnumerable<DocumentChunk> chunks`, `CancellationToken cancellationToken = default` | `ValueTask<RagEvaluationResult>` | `ArgumentNullException`, `OperationCanceledException` (caller cancelled), `RagGuardSecurityException` (only with `QuarantineAndThrow`) | Runs the pipeline asynchronously without a signed-in user; user-based access checks are skipped. |

Failing chunks are returned in `BlockedChunks`. A timeout detected during the pipeline (SYS001) or an unexpected pipeline error (SYS002) blocks every chunk. Timeouts are cooperative: RagGuard checks cancellation between stages and after inspectors return, and passes a cancellation token to asynchronous hooks. A synchronous or non-cooperative hook can run past the configured timeout or hang; RagGuard cannot forcibly stop it. When a nonblank `correlationId` is supplied, audit events use it; otherwise RagGuard uses the current activity trace identifier or generates one.

Passing an anonymous `ClaimsPrincipal` still runs user-based access checks and policies. To skip those checks and policies, use the overload without a user; the enabled missing-tenant check still runs.

## IRagGuardEvaluator

`IRagGuardEvaluator` exposes the same four evaluation methods as `RagGuard`. The `RagGuard` implementation has the behavior and exceptions described above.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Evaluate` | `IEnumerable<DocumentChunk> chunks`, `ClaimsPrincipal user`, `string? correlationId = null` | `RagEvaluationResult` | `ArgumentNullException`, `InvalidOperationException`, `RagGuardSecurityException` | Evaluates chunks for a caller on the calling thread. |
| `Evaluate` | `IEnumerable<DocumentChunk> chunks` | `RagEvaluationResult` | `ArgumentNullException`, `InvalidOperationException`, `RagGuardSecurityException` | Evaluates chunks without a signed-in user. |
| `EvaluateAsync` | `IEnumerable<DocumentChunk> chunks`, `ClaimsPrincipal user`, `CancellationToken cancellationToken = default`, `string? correlationId = null` | `ValueTask<RagEvaluationResult>` | `ArgumentNullException`, `OperationCanceledException`, `RagGuardSecurityException` | Evaluates chunks for a caller asynchronously. |
| `EvaluateAsync` | `IEnumerable<DocumentChunk> chunks`, `CancellationToken cancellationToken = default` | `ValueTask<RagEvaluationResult>` | `ArgumentNullException`, `OperationCanceledException`, `RagGuardSecurityException` | Evaluates chunks without a signed-in user asynchronously. |

## DocumentChunk

`DocumentChunk` is the RagGuard object for one chunk returned by your search. A chunk is a piece of a document, created when the document was broken up for searching, and returned because it relates to the user's question. RagGuard cannot read your search tool's own chunk type. You create one `DocumentChunk` for each returned chunk and copy the id, source, text, tenant and classification onto it. RagGuard works only on these in-memory objects. It never reads files, databases or search indexes.

The constructor is `DocumentChunk(string chunkId, string source, string content, double relevanceScore = 1.0)`. The other values are set as properties.

| Property | Type | Default | Description |
|---|---|---|---|
| `ChunkId` | `string` | required | Your identifier for the chunk. |
| `Source` | `string` | required | A label for where the chunk came from, for example a file name. RagGuard never opens it. Compared with `AllowedSourcePrefixes` and written to the audit log. |
| `Content` | `string` | required | The chunk text. |
| `RelevanceScore` | `double` | `1.0` | The retriever's score. Below `MinimumRelevanceScore` the chunk is dropped (SRC002). |
| `TenantId` | `string` | empty | The owning tenant, a string chosen by your system. Must equal the caller's `TenantId` claim exactly, including case (ACC001). Missing passes unless `BlockChunksWithoutTenant` is true (ACC004). |
| `Classification` | `DataClassification` | `Public` | The sensitivity label. Blocked (ACC003) when above the caller's ceiling. |
| `ExpiresAt` | `DateTimeOffset?` | `null` | When the chunk stops being valid. Null means it does not expire. |
| `OwnerId` | `string?` | `null` | The owner of the source document. For your own policies. |
| `RequiredRoles` | `IReadOnlyList<string>` | empty | The caller must hold at least one. Role names are chosen by you, and case is ignored. Empty means no role is required. |
| `TrustScore` | `double?` | `null` | A trust score from your ingestion pipeline. |
| `Metadata` | `IReadOnlyDictionary<string, string>` | empty | Extra values for your own policies. |

## RagEvaluationResult

| Property | Type | Default | Description |
|---|---|---|---|
| `ApprovedChunks` | `IReadOnlyList<ApprovedChunk>` | none | Chunks that passed every stage, in sanitized form. |
| `BlockedChunks` | `IReadOnlyList<BlockedChunk>` | none | Chunks that were removed. |
| `Findings` | `IReadOnlyList<RagFinding>` | none | Every rule match. |
| `EvaluationDuration` | `TimeSpan` | none | How long the evaluation took. |

## ApprovedChunk

| Property | Type | Default | Description |
|---|---|---|---|
| `ChunkId` | `string` | none | The chunk identifier. |
| `Source` | `string` | none | The chunk source. |
| `Content` | `string` | none | The text after the configured checks. It is unchanged when no redaction or removal was applied. |
| `RelevanceScore` | `double` | none | The score passed in. |
| `WasRedacted` | `bool` | none | True when text was removed or replaced. |

## BlockedChunk

| Property | Type | Default | Description |
|---|---|---|---|
| `ChunkId` | `string` | none | The chunk identifier. |
| `Source` | `string` | none | The chunk source. |
| `RuleIds` | `IReadOnlyList<string>` | none | The rule codes that removed the chunk. |
| `Reason` | `string` | none | A short reason. It never carries the chunk text. |

## RagFinding

| Property | Type | Default | Description |
|---|---|---|---|
| `ChunkId` | `string` | none | The chunk the rule matched. |
| `RuleId` | `string` | none | The rule code. |
| `Severity` | `RuleSeverity` | none | The severity label. RagGuard applies overrides to built-in findings; inspector-supplied findings retain their supplied severity. |
| `Outcome` | `ChunkOutcome` | none | `Allowed`, `Blocked` or `Redacted`. |
| `SpanStart` | `int` | `-1` | Start of the match. `-1` means the whole chunk. |
| `SpanLength` | `int` | `0` | Length of the match. A finding never carries the matched value. |

## RagGuardOptions

| Property | Type | Default | Description |
|---|---|---|---|
| `BlockChunksWithoutTenant` | `bool` | `false` | Drop a chunk that has no tenant (ACC004). Turn it on if you use tenants. |
| `TenantClaimType` | `string` | `TenantId` (`RagGuardClaims.TenantId`) | The caller claim that holds the tenant id. A caller without it has an empty tenant, so every labeled chunk is blocked (ACC001). |
| `RoleClaimType` | `string` | `ClaimTypes.Role` | The caller claim type that holds roles. |
| `ClassificationClaimType` | `string` | `Classification` (`RagGuardClaims.Classification`) | The caller claim that holds the highest classification the caller may see, as a `DataClassification` name. Case is ignored; numeric enum values are also accepted. |
| `DefaultMaximumClassification` | `DataClassification` | `Public` | The ceiling used when the caller has no classification claim or its value cannot be parsed as a `DataClassification`. |
| `AllowedSourcePrefixes` | `IList<string>` | empty | Allowed `Source` prefixes, for example `policies/`. Matching is by text prefix and ignores case. Empty means every source is allowed. |
| `MinimumRelevanceScore` | `double` | `0` | Chunks below this relevance are dropped (SRC002). |
| `MinimumTrustScore` | `double` | `0` | Chunks below this trust, or without a trust score when this is above 0, are dropped (SRC002). |
| `OnPromptInjection` | `InjectionAction` | `BlockChunk` | What happens when a known injection pattern is found. |
| `SensitiveDataAction` | `RedactionMode` | `TokenReplace` | How sensitive data is redacted. |
| `EvaluationTimeout` | `TimeSpan` | 2 seconds | How long one evaluation may run before it fails closed (SYS001). |
| `OnAuditError` | `Action<Exception>?` | `null` | Called when the audit log throws. The result is never changed. |
| `AuditCallerIdMode` | `AuditCallerIdMode` | `Hashed` | How the caller id is written to audit events. |
| `AuditCallerIdKey` | `string?` | `null` | Optional key for hashed caller ids. Without it a plain SHA-256 hash is used. |

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `SetSeverity` | `string ruleCode`, `RuleSeverity severity` | `void` | `ArgumentException` for an unknown code | Changes the severity label of a rule. |
| `GetSeverity` | `string ruleCode` | `RuleSeverity` | `ArgumentException` for an unknown code | The override when set, otherwise the default. |
| `DisableRule` | `string ruleCode` | `void` | `ArgumentException` for an unknown code | Disables an applicable rule. Timeouts and errors still fail closed. |
| `EnableRule` | `string ruleCode` | `void` | `ArgumentException` for an unknown code | Turns a disabled rule back on. |
| `IsRuleDisabled` | `string ruleCode` | `bool` | `ArgumentException` for an unknown code | True when the rule has been disabled in the options. |

Disabling SYS001 or SYS002 suppresses their findings, not the blocked chunks or failure event. Disabling RGL001 does not prevent it from blocking chunks. RGL001 produces no finding, so a severity override does not change its result.

## RagGuardClaims

The default claim types RagGuard reads from a caller's `ClaimsPrincipal`.

| Constant | Value | Description |
|---|---|---|
| `RagGuardClaims.TenantId` | `TenantId` | The claim type that holds the caller's tenant. |
| `RagGuardClaims.Classification` | `Classification` | The claim type that holds the caller's maximum permitted data classification. |

## Enums

| Enum | Values |
|---|---|
| `InjectionAction` | `BlockChunk`, `StripSpan`, `QuarantineAndThrow`, `ReportOnly` |
| `RedactionMode` | `TokenReplace`, `PartialMask`, `SuppressChunk` |
| `DataClassification` | `Public`, `Internal`, `Confidential`, `Restricted` |
| `RuleSeverity` | `Info`, `Low`, `Medium`, `High`, `Critical` |
| `ChunkOutcome` | `Allowed`, `Blocked`, `Redacted` |
| `AuditEventType` | `Unknown`, `ChunkAllowed`, `ChunkRedacted`, `ChunkBlocked`, `BatchCompleted`, `EvaluationFailed` |

## Extension points

Policies run after the built-in access rules and receive the original chunk; they should not change it. Inspectors receive a chunk with the text after the built-in sanitization. Implement the synchronous method for a quick check; the asynchronous method calls it by default. A hook implemented only asynchronously causes `RagGuard.Evaluate` to throw `InvalidOperationException` if that hook is reached. Customer implementations can throw their own exceptions.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `IChunkPolicy.Evaluate` | `DocumentChunk chunk`, `ClaimsPrincipal user` | `PolicyDecision` | `InvalidOperationException` by default | Runs a synchronous access check. A denial blocks the chunk with ACC005. |
| `IChunkPolicy.EvaluateAsync` | `DocumentChunk chunk`, `ClaimsPrincipal user`, `CancellationToken cancellationToken` | `ValueTask<PolicyDecision>` | Exceptions from the implementation | Runs an asynchronous access check; the default calls `Evaluate`. |
| `IChunkInspector.Inspect` | `DocumentChunk chunk` | `IReadOnlyList<RagFinding>` | `InvalidOperationException` by default | Inspects the text after built-in sanitization. A `Blocked` finding blocks the chunk. |
| `IChunkInspector.InspectAsync` | `DocumentChunk chunk`, `CancellationToken cancellationToken` | `ValueTask<IReadOnlyList<RagFinding>>` | Exceptions from the implementation | Runs an asynchronous inspection; the default calls `Inspect`. |
| `IAuditLog.Write` | `AuditEvent auditEvent` | `void` | Exceptions from the implementation | Writes an audit event synchronously. |
| `IAuditLog.WriteAsync` | `AuditEvent auditEvent`, `CancellationToken cancellationToken = default` | `ValueTask` | Exceptions from the implementation | Writes an audit event asynchronously; the default calls `Write`. |

Audit exceptions do not change the result and are passed to `OnAuditError` if set.

### PolicyDecision

RagGuard blocks a denial with ACC005; it does not copy the policy's reason into the blocked result or audit event.

| Property | Type | Default | Description |
|---|---|---|---|
| `Allowed` | `bool` | required | Whether the policy allows the chunk. |
| `Reason` | `string?` | `null` | An optional reason for the policy's own use. |
| `Allow` | `PolicyDecision` | allowed decision | A shared allowed decision. |

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Deny` | `string reason` | `PolicyDecision` | none | Creates a denied decision with a reason. |

## NullAuditLog

An `IAuditLog` that discards events. `Instance` supplies its single shared instance.

| Property | Type | Default | Description |
|---|---|---|---|
| `Instance` | `NullAuditLog` | shared instance | The single shared no-op audit log. |

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Write` | `AuditEvent auditEvent` | `void` | none | Discards the event. |

When used as `IAuditLog`, its default `WriteAsync` calls `Write`.

## DelegateAuditLog

An `IAuditLog` that forwards events to delegates.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `DelegateAuditLog` (constructor) | `Action<AuditEvent> write`, `Func<AuditEvent, CancellationToken, ValueTask>? writeAsync = null` | none | `ArgumentNullException` when `write` is null | Creates a delegate-backed log. |
| `Write` | `AuditEvent auditEvent` | `void` | Exceptions from `write` | Calls the synchronous delegate. |
| `WriteAsync` | `AuditEvent auditEvent`, `CancellationToken cancellationToken = default` | `ValueTask` | Exceptions from the delegate | Calls the asynchronous delegate when supplied; otherwise calls the synchronous delegate. |

## AuditEvent

| Property | Type | Default | Description |
|---|---|---|---|
| `Component` | `string` | empty | The DataFence component that wrote the event, for example `RagGuard`. |
| `Type` | `AuditEventType` | `Unknown` | The kind of event. |
| `TenantId` | `string` | empty | The caller's tenant, or empty. |
| `CallerId` | `string` | empty | RagGuard formats the caller name or name identifier; when neither exists it formats `anonymous`. Hashed mode is the default, and Raw mode writes the value unchanged. |
| `ChunkId` | `string?` | `null` | The chunk, or null for a batch event. |
| `Source` | `string?` | `null` | The chunk source. |
| `Outcome` | `ChunkOutcome?` | `null` | The outcome for the chunk. |
| `Findings` | `IReadOnlyList<RagFinding>` | empty | The rule matches. Never text or matched values. |
| `RuleIds` | `IReadOnlyList<string>` | empty | The rule codes behind the event, shared by every DataFence component. |
| `Details` | `IReadOnlyDictionary<string, string>` | empty | Extra named values that only one component has. `RagGuard` puts `ChunkId` and `Source` here. |
| `CorrelationId` | `string` | empty | The same value for all events of one evaluation. |
| `TimestampUtc` | `DateTimeOffset` | `default` | When the event was created. |
| `Duration` | `TimeSpan` | zero | Time since the evaluation started. |
| `Message` | `string?` | `null` | A short note. |

## DataFenceUser and DataFenceClaims

The shared user helper. It builds a `ClaimsPrincipal` for applications that do not have one yet. It does not store or register users. When your application already has a signed-in user, pass `HttpContext.User` directly.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `DataFenceUser.Create` | `string? userId = null`, `string? tenantId = null`, `IEnumerable<string>? roles = null` | `ClaimsPrincipal` | `ArgumentNullException` if a role is null for a nonblank user id; exceptions from enumerating `roles` | Returns an anonymous principal when `userId` is null or blank, without enumerating roles. Otherwise returns an authenticated principal with the name, the name identifier, the optional `TenantId` claim and one role claim per role. |

| Constant | Value | Description |
|---|---|---|
| `DataFenceClaims.TenantId` | `TenantId` | The claim type that holds the tenant. |

## AuditCallerId and AuditCallerIdMode

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AuditCallerId.Format` | `string callerId`, `AuditCallerIdMode mode`, `string? key = null` | `string` | none | Returns the caller id as written to audit events. `Raw` returns it unchanged. `Hashed` returns lowercase hexadecimal: HMAC-SHA256 with the key, or SHA-256 when no key is given. |

| Value | Description |
|---|---|
| `Hashed` | The caller id is replaced by a hash. This is the default. |
| `Raw` | The caller id is written as it is. |

## AuditLog

An `IAuditLog` that writes events to a file, one line per event. You give it a file path, pass it to `RagGuard`, and read the entries back with its own methods. By default it is a plain log. With `tamperEvident: true`, `Verify` checks a chain of unkeyed SHA-256 hashes. It detects inconsistencies in that chain, but someone who can read and rewrite entries can recompute it; removing the end or replacing the whole file also cannot necessarily be detected. A tamper-evident log is not immutable or tamper-proof and reduces risk rather than removing it. An optional 32-byte key encrypts every line with AES-GCM; rewriting encrypted entries requires the key. RagGuard does not place chunk content or matched values in its audit fields.

The read and query methods return empty results when the file does not exist. They throw `InvalidOperationException` for a damaged or unreadable entry, and file access errors such as `IOException` or `UnauthorizedAccessException` can also propagate. File access errors can also propagate from the constructor and write methods. The file stores rule codes and details, but not the event's full findings, outcome or duration as a `TimeSpan` (duration is stored in milliseconds). User-supplied messages and identifiers are written as supplied; do not put secrets or sensitive text in them.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AuditLog` (constructor) | `string filePath`, `AuditLogMode mode = AuditLogMode.Append`, `bool tamperEvident = false`, `byte[]? encryptionKey = null` | none | `ArgumentException` when the path is blank or the key is not 32 bytes; file access errors | Creates the log. The file is created when the first event is written. In `Create` mode an existing file is replaced. |
| `Write` | `string message` | `void` | `ArgumentNullException`; write errors as described above | Adds a note of your own to the log. |
| `Write` | `AuditEvent auditEvent` | `void` | `ArgumentNullException`; `InvalidOperationException` for an unreadable existing entry; file access errors | Appends one event. `RagGuard` calls this for you. |
| `Read` | none | `IReadOnlyList<AuditEntry>` | read errors as described above | Returns every entry, oldest first. |
| `Read` | `AuditEventType type` | `IReadOnlyList<AuditEntry>` | read errors as described above | Returns the entries of one type, oldest first. |
| `Find` | `string text` | `IReadOnlyList<AuditEntry>` | `ArgumentNullException` when the text is null; `ArgumentException` when it is empty; read errors as described above | Returns the entries whose text contains the given text, such as a user, a rule code or a correlation id. The match ignores case. |
| `Get` | `long number` | `AuditEntry?` | read errors as described above | Returns the entry with the given number, or `null` when there is none. |
| `First` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` when the count is negative; read errors as described above | Returns the oldest entries, oldest first. |
| `Last` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` when the count is negative; read errors as described above | Returns the newest entries, oldest of them first. |
| `Count` | none | `int` | read errors as described above | Returns the number of entries. |
| `Verify` | none | `bool` | none | Checks the available hash chain and returns `false` if it is not tamper-evident, is missing or unreadable, or a chain check fails. An existing empty file passes. It cannot establish that the end or the entire file has not been replaced or removed. |

| Value of `AuditLogMode` | Description |
|---|---|
| `Append` | Adds to an existing file and continues its numbering. This is the default. |
| `Create` | Starts a new, empty file. An existing file is replaced. |

| Property of `AuditEntry` | Type | Default | Description |
|---|---|---|---|
| `Number` | `long` | none | The sequence number of the entry, starting at 1. |
| `TimeUtc` | `DateTimeOffset` | none | When the event happened. |
| `Component` | `string` | none | The DataFence component that wrote the event. |
| `Type` | `string` | none | What happened. |
| `CallerId` | `string` | none | The caller identifier as written to the log. An anonymous caller is hashed in hashed mode or written as `anonymous` in raw mode. |
| `CorrelationId` | `string` | none | The same value for every event from one call. |
| `DurationMs` | `double` | none | The time spent so far in the call, in milliseconds. |
| `TenantId` | `string` | none | The tenant, or blank. |
| `RuleIds` | `IReadOnlyList<string>` | none | The rule codes behind the event. |
| `Details` | `IReadOnlyDictionary<string, string>` | none | Extra named values that only one component has, such as `ChunkId` and `Source` for `RagGuard`. |
| `Message` | `string?` | none | Optional plain text about the event. |

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `ToString` | none | `string` | none | Returns the entry as one readable line. |

## RagGuardSecurityException

Thrown only when `OnPromptInjection` is `QuarantineAndThrow` and a pattern is found.

| Property | Type | Default | Description |
|---|---|---|---|
| `RuleId` | `string` | none | The rule that matched. |
| `ChunkId` | `string` | none | The chunk that matched. |

## RagRules and RuleCodes

| Member | Type | Description |
|---|---|---|
| `RagRules.All` | `IReadOnlyList<RuleInfo>` | Every rule with its stage, description and default severity. |
| `RagRules.Find(string code)` | `RuleInfo?` | Finds a rule by code, ignoring case. Null when unknown. |
| `RuleCodes.*` | `const string` | One constant per rule code. |
| `RuleCodes.InstructionOverride` | `const string` | `INJ001`. Text that tells the model to ignore or replace its instructions. |

## RuleInfo

A rule's code, stage, description and default severity.

| Property | Type | Default | Description |
|---|---|---|---|
| `Code` | `string` | required | The rule code. |
| `Stage` | `string` | required | The pipeline stage. |
| `Description` | `string` | required | A description of the rule. |
| `DefaultSeverity` | `RuleSeverity` | required | The default severity label. |

## DataFenceInfo

Information about the running RagGuard build is available through these static members.

| Property | Type | Default | Description |
|---|---|---|---|
| `Version` | `string` | assembly version | The product version. |
| `Product` | `string` | assembly product | The product name. |
| `Company` | `string` | assembly company | The publisher. |
| `Copyright` | `string` | assembly copyright | The copyright statement. |
| `Runtime` | `string` | current runtime | The running .NET runtime description. |
| `Description` | `string` | product, version and runtime | A one-line description of the build. |

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Report` | none | `string` | none | Returns a support report containing product, runtime and loaded library details. |

## Record constructors

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `DocumentChunk` | `string ChunkId`, `string Source`, `string Content`, `double RelevanceScore = 1.0` | `DocumentChunk` | none | Creates a retrieved chunk. |
| `ApprovedChunk` | `string ChunkId`, `string Source`, `string Content`, `double RelevanceScore`, `bool WasRedacted` | `ApprovedChunk` | none | Creates an approved result. |
| `BlockedChunk` | `string ChunkId`, `string Source`, `IReadOnlyList<string> RuleIds`, `string Reason` | `BlockedChunk` | none | Creates a blocked result. |
| `RagFinding` | `string ChunkId`, `string RuleId`, `RuleSeverity Severity`, `ChunkOutcome Outcome`, `int SpanStart = -1`, `int SpanLength = 0` | `RagFinding` | none | Creates a finding. |
| `RagEvaluationResult` | `IReadOnlyList<ApprovedChunk> ApprovedChunks`, `IReadOnlyList<BlockedChunk> BlockedChunks`, `IReadOnlyList<RagFinding> Findings`, `TimeSpan EvaluationDuration` | `RagEvaluationResult` | none | Creates an evaluation result. |
| `PolicyDecision` | `bool Allowed`, `string? Reason = null` | `PolicyDecision` | none | Creates a policy decision. |
| `RuleInfo` | `string Code`, `string Stage`, `string Description`, `RuleSeverity DefaultSeverity` | `RuleInfo` | none | Creates a rule description. |
| `AuditEntry` | `long Number`, `DateTimeOffset TimeUtc`, `string Component`, `string Type`, `string CallerId`, `string CorrelationId`, `double DurationMs`, `string TenantId`, `IReadOnlyList<string> RuleIds`, `IReadOnlyDictionary<string, string> Details`, `string? Message` | `AuditEntry` | none | Creates an audit entry. |
| `RagGuardSecurityException` | `string ruleId`, `string chunkId`, `string message` | `RagGuardSecurityException` | none | Creates an exception for a rule and chunk. |

## RagGuardDefaults

| Property | Type | Default | Description |
|---|---|---|---|
| `EvaluationTimeout` | `TimeSpan` | 2 seconds | The recommended evaluation timeout. |

## Dependency injection

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AddRagGuard` | `IServiceCollection services` | `IServiceCollection` | `ArgumentNullException` | Registers one `RagGuard` for the application. |
| `AddRagGuard` | `IServiceCollection services`, `Action<RagGuardOptions>? configure` | `IServiceCollection` | `ArgumentNullException` | Same, and runs `configure` once when the options are first requested. |

Registered `IAuditLog`, `IChunkInspector` and `IChunkPolicy` services are passed to the guard. The registration also provides `IRagGuardEvaluator` as the same singleton `RagGuard`, unless an evaluator is already registered.

NuGet includes `Microsoft.Extensions.DependencyInjection.Abstractions` 8.0.2 as an external package dependency. When referencing the RagGuard DLL directly, add that package for the target framework if the host does not already provide it. If the host has no dependency-injection container, add `Microsoft.Extensions.DependencyInjection` 8.0.1 to provide one. Neither Microsoft assembly is included in `DataFence.RagGuard.dll`.

### Upgrade note

Rebuild applications against this release and remove any manual reference to `DataFence.RagGuard.DependencyInjection.dll`. The `DataFence.RagGuard.DependencyInjection` namespace and `AddRagGuard` methods remain unchanged.

Copyright (c) 2026 DataFenceComponents. All rights reserved.
