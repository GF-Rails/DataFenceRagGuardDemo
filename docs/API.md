# RagGuard API reference

Namespace `DataFence.RagGuard`. Dependency injection helpers are in `DataFence.RagGuard.DependencyInjection`.

## RagGuard

Implements `IRagGuardEvaluator`. Deterministic, in-process, stateless and thread-safe.

### Constructors

| Constructor | Parameters | Description |
|---|---|---|
| `RagGuard()` | none | Creates a guard with default options. |
| `RagGuard(...)` | `RagGuardOptions options`, `IRagAuditLog? auditLog = null`, `IEnumerable<IChunkInspector>? inspectors = null`, `IEnumerable<IChunkPolicy>? policies = null` | Creates a guard with your settings and optional hooks. |

### Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Options` | `RagGuardOptions` | the options passed in | The settings in use. |

### Methods

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Evaluate` | `IEnumerable<DocumentChunk> chunks`, `ClaimsPrincipal user` | `RagEvaluationResult` | `ArgumentNullException`, `InvalidOperationException` (an audit log, inspector or policy is registered; use `EvaluateAsync`), `RagGuardSecurityException` (only with `QuarantineAndThrow`) | Runs the pipeline for one caller on the calling thread. Same result as `EvaluateAsync`. |
| `EvaluateAsync` | `IEnumerable<DocumentChunk> chunks`, `ClaimsPrincipal user`, `CancellationToken cancellationToken = default` | `ValueTask<RagEvaluationResult>` | `ArgumentNullException`, `OperationCanceledException` (caller cancelled), `RagGuardSecurityException` (only with `QuarantineAndThrow`) | Runs the pipeline for one caller. Failing chunks are returned in `BlockedChunks`. A timeout (SYS001) or an unexpected error (SYS002) blocks every chunk. Required when an audit log, inspector or policy is registered. |

## IRagGuardEvaluator

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Evaluate` | `IEnumerable<DocumentChunk> chunks`, `ClaimsPrincipal user` | `RagEvaluationResult` | see `RagGuard` | The synchronous evaluation method. |
| `EvaluateAsync` | `IEnumerable<DocumentChunk> chunks`, `ClaimsPrincipal user`, `CancellationToken cancellationToken = default` | `ValueTask<RagEvaluationResult>` | see `RagGuard` | The asynchronous evaluation method. |

## DocumentChunk

`record DocumentChunk(string ChunkId, string SourceUri, string Content, double RelevanceScore = 1.0)`. `ToString()` never prints the content.

| Property | Type | Default | Description |
|---|---|---|---|
| `ChunkId` | `string` | required | Your identifier for the chunk. |
| `SourceUri` | `string` | required | Where the chunk came from. Compared with `AllowedSourcePrefixes`. |
| `Content` | `string` | required | The chunk text. |
| `RelevanceScore` | `double` | `1.0` | The retriever's score. Below `MinimumRelevanceScore` the chunk is dropped (SRC002). |
| `TenantId` | `string?` | `null` | The owning tenant. Missing fails closed (ACC004) unless that switch is turned off. |
| `Classification` | `DataClassification?` | `null` | The sensitivity label. Missing fails closed (ACC004) unless that switch is turned off. |
| `ExpiresAt` | `DateTimeOffset?` | `null` | When the chunk stops being valid. Null means it does not expire. |
| `OwnerId` | `string?` | `null` | The owner of the source document. For your own policies. |
| `RequiredRoles` | `IReadOnlyList<string>` | empty | The caller must hold at least one. Empty means no role is required. |
| `TrustScore` | `double?` | `null` | A trust score from your ingestion pipeline. |
| `Metadata` | `IReadOnlyDictionary<string, string>` | empty | Extra values for your own policies. |

## RagEvaluationResult

| Property | Type | Default | Description |
|---|---|---|---|
| `ApprovedChunks` | `IReadOnlyList<ApprovedChunk>` | none | Chunks that passed every stage, in sanitized form. |
| `BlockedChunks` | `IReadOnlyList<BlockedChunkRecord>` | none | Chunks that were removed. |
| `Findings` | `IReadOnlyList<RagFinding>` | none | Every rule match. |
| `EvaluationDuration` | `TimeSpan` | none | How long the evaluation took. |

## ApprovedChunk

| Property | Type | Default | Description |
|---|---|---|---|
| `ChunkId` | `string` | none | The chunk identifier. |
| `SourceUri` | `string` | none | The chunk source. |
| `Content` | `string` | none | The sanitized text. The original text is never kept. |
| `RelevanceScore` | `double` | none | The score passed in. |
| `WasRedacted` | `bool` | none | True when text was removed or replaced. |

## BlockedChunkRecord

| Property | Type | Default | Description |
|---|---|---|---|
| `ChunkId` | `string` | none | The chunk identifier. |
| `SourceUri` | `string` | none | The chunk source. |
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
| `FailClosedOnMissingMetadata` | `bool` | `true` | Drop a chunk that lacks tenant or classification (ACC004). |
| `TenantClaimType` | `string` | `tenant_id` | The caller claim that holds the tenant id. |
| `RoleClaimType` | `string` | `ClaimTypes.Role` | The caller claim type that holds roles. |
| `ClassificationClaimType` | `string` | `classification` | The caller claim that holds the highest classification the caller may see. |
| `DefaultMaximumClassification` | `DataClassification` | `Internal` | The ceiling used when the caller has no classification claim. |
| `AllowedSourcePrefixes` | `IList<string>` | empty | Allowed source URI prefixes. Empty means every source is allowed. |
| `MinimumRelevanceScore` | `double` | `0` | Chunks below this relevance are dropped (SRC002). |
| `MinimumTrustScore` | `double` | `0` | Chunks below this trust, or without a trust score when this is above 0, are dropped (SRC002). |
| `OnPromptInjection` | `InjectionAction` | `BlockChunk` | What happens when a known injection pattern is found. |
| `PiiRedactionMode` | `RedactionMode` | `TokenReplace` | How sensitive data is redacted. |
| `EvaluationTimeout` | `TimeSpan` | 2 seconds | How long one evaluation may run before it fails closed (SYS001). |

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
| `RagAuditEventType` | `Unknown`, `ChunkAllowed`, `ChunkRedacted`, `ChunkBlocked`, `BatchCompleted`, `EvaluationFailed` |

## Extension points

| Interface | Method | Return Type | Description |
|---|---|---|---|
| `IChunkPolicy` | `EvaluateAsync(DocumentChunk chunk, ClaimsPrincipal user, CancellationToken cancellationToken)` | `ValueTask<PolicyDecision>` | A custom access rule. It runs after the built-in access rules. A denial drops the chunk with ACC005. |
| `IChunkInspector` | `InspectAsync(DocumentChunk chunk, CancellationToken cancellationToken)` | `ValueTask<IReadOnlyList<RagFinding>>` | An optional extra check, for example your own semantic detector. It receives the sanitized text. A finding with outcome `Blocked` drops the chunk. |
| `IRagAuditLog` | `WriteAsync(RagAuditEvent auditEvent, CancellationToken cancellationToken)` | `Task` | Your audit destination. An exception thrown here never changes a result. |

`PolicyDecision` has `Allowed` (`bool`), `Reason` (`string?`), `PolicyDecision.Allow` and `PolicyDecision.Deny(string reason)`.

## RagAuditEvent

| Property | Type | Default | Description |
|---|---|---|---|
| `Type` | `RagAuditEventType` | none | The kind of event. |
| `TenantId` | `string` | none | The caller's tenant, or empty. |
| `CallerId` | `string` | none | The caller's name, or `anonymous`. |
| `ChunkId` | `string?` | none | The chunk, or null for a batch event. |
| `SourceUri` | `string?` | none | The chunk source. |
| `Outcome` | `ChunkOutcome?` | none | The outcome for the chunk. |
| `Findings` | `IReadOnlyList<RagFinding>` | none | The rule matches. Never text or matched values. |
| `CorrelationId` | `string` | none | The same value for all events of one evaluation. |
| `TimestampUtc` | `DateTimeOffset` | none | When the event was created. |
| `Duration` | `TimeSpan` | none | Time since the evaluation started. |
| `Message` | `string?` | `null` | A short note. |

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

## RagGuardDefaults

| Property | Type | Default | Description |
|---|---|---|---|
| `EvaluationTimeout` | `TimeSpan` | 2 seconds | The recommended evaluation timeout. |

## Dependency injection

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AddRagGuard` | `IServiceCollection services` | `IServiceCollection` | `ArgumentNullException` | Registers one `RagGuard` for the application. |
| `AddRagGuard` | `IServiceCollection services`, `Action<RagGuardOptions>? configure` | `IServiceCollection` | `ArgumentNullException` | Same, and runs `configure` once when the options are first requested. |

Registered `IRagAuditLog`, `IChunkInspector` and `IChunkPolicy` services are passed to the guard.

Copyright (c) 2026 DataFenceComponents. All rights reserved.
