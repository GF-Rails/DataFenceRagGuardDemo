# RagGuard API reference

Namespace `DataFence.RagGuard`. Dependency injection helpers are in `DataFence.RagGuard.DependencyInjection`.

## Options are fixed at construction

RagGuard copies its options when you create it, and validates them at that point. Changing the options object afterwards has no effect on a component that already exists, and no error or warning is raised. This is deliberate: a setting can never change while an async call is running. To apply a change, create a new RagGuard from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data is not part of the options and is unaffected.

## RagGuard

Deterministic, in-process, stateless and thread-safe.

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

Failing chunks are returned in `BlockedChunks`. A timeout (SYS001) or an unexpected error (SYS002) blocks every chunk. When a nonblank `correlationId` is supplied, audit events use it; otherwise RagGuard uses the current activity trace identifier or generates one.

## DocumentChunk

`DocumentChunk` is the RagGuard object for one chunk returned by your search. A chunk is a piece of a document, created when the document was broken up for searching, and returned because it relates to the user's question. RagGuard cannot read your search tool's own chunk type. You create one `DocumentChunk` for each returned chunk and copy the id, source, text, tenant and classification onto it. RagGuard works only on these in-memory objects. It never reads files, databases or search indexes.

The constructor is `DocumentChunk(string chunkId, string source, string content, double relevanceScore = 1.0)`. The other values are set as properties.

| Property | Type | Default | Description |
|---|---|---|---|
| `ChunkId` | `string` | required | Your identifier for the chunk. |
| `Source` | `string` | required | A label for where the chunk came from, for example a file name. RagGuard never opens it. Compared with `AllowedSourcePrefixes` and written to the audit log. |
| `Content` | `string` | required | The chunk text. |
| `RelevanceScore` | `double` | `1.0` | The retriever's score. Below `MinimumRelevanceScore` the chunk is dropped (SRC002). |
| `TenantId` | `string?` | `null` | The owning tenant, a string chosen by your system. Must equal the caller's `TenantId` claim exactly, including case (ACC001). Missing passes unless `BlockChunksWithoutTenant` is true (ACC004). |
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
| `Content` | `string` | none | The sanitized text. The original text is never kept. |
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
| `Severity` | `RuleSeverity` | none | The severity label after overrides. |
| `Outcome` | `ChunkOutcome` | none | `Allowed`, `Blocked` or `Redacted`. |
| `SpanStart` | `int` | `-1` | Start of the match. `-1` means the whole chunk. |
| `SpanLength` | `int` | `0` | Length of the match. A finding never carries the matched value. |

## RagGuardOptions

| Property | Type | Default | Description |
|---|---|---|---|
| `BlockChunksWithoutTenant` | `bool` | `false` | Drop a chunk that has no tenant (ACC004). Turn it on if you use tenants. |
| `TenantClaimType` | `string` | `TenantId` (`RagGuardClaims.TenantId`) | The caller claim that holds the tenant id. A caller without it has an empty tenant, so every labeled chunk is blocked (ACC001). |
| `RoleClaimType` | `string` | `ClaimTypes.Role` | The caller claim type that holds roles. |
| `ClassificationClaimType` | `string` | `Classification` (`RagGuardClaims.Classification`) | The caller claim that holds the highest classification the caller may see, as a `DataClassification` name. Case is ignored. |
| `DefaultMaximumClassification` | `DataClassification` | `Public` | The ceiling used when the caller has no classification claim, or its value is not a `DataClassification` name. |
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
| `DisableRule` | `string ruleCode` | `void` | `ArgumentException` for an unknown code | Turns a rule off. Timeouts and errors still fail closed. |
| `EnableRule` | `string ruleCode` | `void` | `ArgumentException` for an unknown code | Turns a disabled rule back on. |
| `IsRuleDisabled` | `string ruleCode` | `bool` | `ArgumentException` for an unknown code | True when the rule has been disabled. |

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

| Interface | Method | Return Type | Description |
|---|---|---|---|
| `IChunkPolicy` | `Evaluate(DocumentChunk chunk, ClaimsPrincipal user)`, `EvaluateAsync(DocumentChunk chunk, ClaimsPrincipal user, CancellationToken cancellationToken)` | `PolicyDecision`, `ValueTask<PolicyDecision>` | A custom access rule. It runs after the built-in access rules. A denial drops the chunk with ACC005. Implement `Evaluate` for a quick check; `EvaluateAsync` calls it unless you override it. Implement only `EvaluateAsync` for a check that has to wait; the guard's `Evaluate` then throws `InvalidOperationException`, so use `EvaluateAsync`. |
| `IChunkInspector` | `Inspect(DocumentChunk chunk)`, `InspectAsync(DocumentChunk chunk, CancellationToken cancellationToken)` | `IReadOnlyList<RagFinding>`, `ValueTask<IReadOnlyList<RagFinding>>` | An optional extra check, for example your own semantic detector. It receives the sanitized text. A finding with outcome `Blocked` drops the chunk. Implement `Inspect` for a quick check; `InspectAsync` calls it unless you override it. Implement only `InspectAsync` for a check that has to wait; the guard's `Evaluate` then throws `InvalidOperationException`. |
| `IAuditLog` | `Write(AuditEvent auditEvent)`, `WriteAsync(AuditEvent auditEvent, CancellationToken cancellationToken = default)` | `void`, `ValueTask` | Your audit destination. Implement `Write`. `WriteAsync` calls `Write` unless you override it. An exception thrown here never changes a result; it is passed to `OnAuditError` if set. |

`PolicyDecision` has `Allowed` (`bool`), `Reason` (`string?`), `PolicyDecision.Allow` and `PolicyDecision.Deny(string reason)`.

## AuditEvent

| Property | Type | Default | Description |
|---|---|---|---|
| `Component` | `string` | empty | The DataFence component that wrote the event, for example `RagGuard`. |
| `Type` | `AuditEventType` | none | The kind of event. |
| `TenantId` | `string` | none | The caller's tenant, or empty. |
| `CallerId` | `string` | none | The signed-in user as a lowercase hexadecimal hash by default (`AuditCallerIdMode.Hashed`), the plain name in `Raw` mode, or `anonymous`. |
| `ChunkId` | `string?` | none | The chunk, or null for a batch event. |
| `Source` | `string?` | none | The chunk source. |
| `Outcome` | `ChunkOutcome?` | none | The outcome for the chunk. |
| `Findings` | `IReadOnlyList<RagFinding>` | none | The rule matches. Never text or matched values. |
| `RuleIds` | `IReadOnlyList<string>` | none | The rule codes behind the event, shared by every DataFence component. |
| `Details` | `IReadOnlyDictionary<string, string>` | none | Extra named values that only one component has. `RagGuard` puts `ChunkId` and `Source` here. |
| `CorrelationId` | `string` | none | The same value for all events of one evaluation. |
| `TimestampUtc` | `DateTimeOffset` | none | When the event was created. |
| `Duration` | `TimeSpan` | none | Time since the evaluation started. |
| `Message` | `string?` | `null` | A short note. |

## DataFenceUser and DataFenceClaims

The shared user helper. It builds a `ClaimsPrincipal` for applications that do not have one yet. It does not store or register users. When your application already has a signed-in user, pass `HttpContext.User` directly.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `DataFenceUser.Create` | `string? userId = null`, `string? tenantId = null`, `IEnumerable<string>? roles = null` | `ClaimsPrincipal` | none | Returns an anonymous principal when `userId` is null or blank. Otherwise returns an authenticated principal with the name, the name identifier, the optional `TenantId` claim and one role claim per role. |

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

An `IAuditLog` that writes events to a file, one line per event. You give it a file path, pass it to `RagGuard`, and read the entries back with its own methods. By default it is a plain log. With `tamperEvident: true` each line is chained to the previous one with a SHA-256 hash, so that an edited, deleted or swapped line can be detected with `Verify`. A tamper-evident log is tamper-evident, not immutable or tamper-proof, and it reduces risk. An optional 32-byte key encrypts every line with AES-GCM. Events never carry chunk text or matched values, so neither does the file.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AuditLog` (constructor) | `string filePath`, `AuditLogMode mode = AuditLogMode.Append`, `bool tamperEvident = false`, `byte[]? encryptionKey = null` | none | `ArgumentException` when the path is blank or the key is not 32 bytes | Creates the log. The file is created when the first event is written. In `Create` mode an existing file is replaced. |
| `Write` | `string message` | `void` | `ArgumentNullException` | Adds a note of your own to the log. |
| `Write` | `AuditEvent auditEvent` | `void` | `ArgumentNullException`; `InvalidOperationException` when an existing file cannot be read | Appends one event. `RagGuard` calls this for you. |
| `Read` | none | `IReadOnlyList<AuditEntry>` | `InvalidOperationException` when the file cannot be read | Returns every entry, oldest first. |
| `Read` | `AuditEventType type` | `IReadOnlyList<AuditEntry>` | `InvalidOperationException` when the file cannot be read | Returns the entries of one type, oldest first. |
| `Find` | `string text` | `IReadOnlyList<AuditEntry>` | `ArgumentException` when the text is blank | Returns the entries whose text contains the given text, such as a user, a rule code or a correlation id. The match ignores case. |
| `Get` | `long number` | `AuditEntry?` | none | Returns the entry with the given number, or `null` when there is none. |
| `First` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` when the count is negative | Returns the oldest entries, oldest first. |
| `Last` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` when the count is negative | Returns the newest entries, oldest of them first. |
| `Count` | none | `int` | none | Returns the number of entries. |
| `Verify` | none | `bool` | none | Returns `true` when the whole hash chain is intact. Returns `false` when the log is not tamper-evident, or the file is missing, damaged or edited, or the key is wrong. |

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
| `CallerId` | `string` | none | The signed-in user as written to the log, or `anonymous`. |
| `CorrelationId` | `string` | none | The same value for every event from one call. |
| `DurationMs` | `double` | none | The time spent so far in the call, in milliseconds. |
| `TenantId` | `string` | none | The tenant, or blank. |
| `RuleIds` | `IReadOnlyList<string>` | none | The rule codes behind the event. |
| `Details` | `IReadOnlyDictionary<string, string>` | none | Extra named values that only one component has, such as `ChunkId` and `Source` for `RagGuard`. |
| `Message` | `string?` | none | Optional plain text about the event. |

`AuditEntry.ToString()` returns the entry as one readable line.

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

## RagGuardDefaults

| Property | Type | Default | Description |
|---|---|---|---|
| `EvaluationTimeout` | `TimeSpan` | 2 seconds | The recommended evaluation timeout. |

## Dependency injection

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AddRagGuard` | `IServiceCollection services` | `IServiceCollection` | `ArgumentNullException` | Registers one `RagGuard` for the application. |
| `AddRagGuard` | `IServiceCollection services`, `Action<RagGuardOptions>? configure` | `IServiceCollection` | `ArgumentNullException` | Same, and runs `configure` once when the options are first requested. |

Registered `IAuditLog`, `IChunkInspector` and `IChunkPolicy` services are passed to the guard.

Copyright (c) 2026 DataFenceComponents. All rights reserved.
