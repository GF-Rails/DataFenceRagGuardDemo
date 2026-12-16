# RagGuard architecture

## Where it sits

```
vector store -> retriever -> RagGuard.Evaluate or EvaluateAsync -> prompt builder -> model
```

RagGuard runs in your process after retrieval and before the prompt is built. It does not store, index or retrieve documents.

## Design rules

- The built-in checks are rule-based. Results can also depend on time, configuration and customer-provided hooks.
- The core evaluation does not use a language model, machine learning, a database or network calls. Customer-provided hooks can perform their own work.
- RagGuard keeps no per-request state between evaluations. One instance can serve multiple requests; customer-provided hooks must be safe for their intended use.
- Detected timeouts and unexpected pipeline errors fail closed. Missing tenant labels are blocked only when `BlockChunksWithoutTenant` is enabled and its rule is active.
- `Evaluate` uses synchronous policy and inspector methods; `EvaluateAsync` uses their asynchronous methods, which call the synchronous methods by default. An audit log works with both.

## Pipeline

| Order | Stage | Rules | What it does |
|---|---|---|---|
| 1 | Source and freshness | SRC001 to SRC003 | Allowed sources, minimum relevance and trust, expiry. |
| 2 | Access | ACC001 to ACC005 | Tenant, roles, classification ceiling, then your `IChunkPolicy` hooks. |
| 3 | Injection | INJ001 to INJ007 | Known injection patterns and obfuscation in each chunk. The action in `OnPromptInjection` is applied. |
| 3b | Split payload | INJ008 | Looks for an instruction that starts at the end of one chunk and continues in the next. Scans only chunks that passed stages 1 and 2 and stage 3. |
| 4 | Sensitive data | SEN001 to SEN008 | Redacts PII and secrets according to `SensitiveDataAction`. |
| 5 | Inspectors | your rule ids | Your `IChunkInspector` hooks see the sanitized text. A `Blocked` finding drops the chunk. |
| 6 | Audit | none | When an audit log is configured, a completed evaluation writes one event per chunk and one per batch. |

A chunk dropped by a stage never reaches a later stage. A timeout or unexpected evaluation error instead writes a failure event when an audit log is configured.

## Data flow

1. The caller passes the retrieved chunks, optionally with a `ClaimsPrincipal`.
2. When a principal is supplied, the caller's tenant, roles and classification ceiling are read from the claims named in `RagGuardOptions`. This also applies to an anonymous principal. With the overload that takes no user, those access checks and custom policies are skipped; `BlockChunksWithoutTenant` still applies when enabled and its rule is active.
3. The pipeline works with its own text value; the original `DocumentChunk` is not changed by the built-in checks. Customer policies receive the original chunk and must avoid changing it.
4. The result holds approved chunks with text after the configured checks, blocked records with the chunk identifier, source, rule codes and reason, and findings with rule codes and positions. Findings do not contain matched values.

## Fail-closed behaviour

| Situation | Result |
|---|---|
| Tenant missing | The chunk passes the tenant check, or is dropped (ACC004) when `BlockChunksWithoutTenant` is true and the rule is active. |
| A timeout is observed during the pipeline | Every chunk is blocked (SYS001). |
| A policy, inspector or scanner throws an unexpected error | Every chunk is blocked (SYS002). |
| A synchronous call reaches a policy or inspector with only an asynchronous implementation | `InvalidOperationException`. Use `EvaluateAsync`. |
| Caller cancellation is observed during the pipeline | `OperationCanceledException`. No result is returned. |
| The audit log throws | The result is unchanged. |

Timeouts and cancellation are cooperative. RagGuard checks between stages and after inspectors return, and passes a cancellation token to asynchronous hooks. A synchronous or non-cooperative hook can run past the limit or hang; RagGuard cannot forcibly stop it. Disabling SYS001 or SYS002 suppresses their findings; chunks are still blocked and a failure event is sent when an audit log is configured.

## Injection actions

| Action | Effect |
|---|---|
| `BlockChunk` | The whole chunk is removed. |
| `StripSpan` | Only the matching text is removed. The chunk is marked as redacted. |
| `QuarantineAndThrow` | An audit event is sent when a log is configured, and `RagGuardSecurityException` is thrown. |
| `ReportOnly` | A finding is reported and the chunk is unchanged. |

RagGuard detects known injection patterns and obfuscation techniques and reduces risk. It does not guarantee that every attack is found.

## Redaction

| Mode | Effect |
|---|---|
| `TokenReplace` | Each value becomes a token such as `[REDACTED:SSN]`. |
| `PartialMask` | Letters and digits are hidden except the last four when there are at least eight; shorter values are fully masked. Secrets (SEN006 to SEN008) always use a token. |
| `SuppressChunk` | The whole chunk is removed. |

Card numbers are reported only when they pass the Luhn check.

## Audit

`IAuditLog` is the only audit contract (`NullAuditLog`, `DelegateAuditLog` and `AuditLog` are provided). `AuditLog` writes events to a file and reads them back. With `tamperEvident: true` it writes an unkeyed hash chain. Verification detects inconsistencies, but someone who can read and rewrite entries can recompute the chain; removal of the end or replacement of the whole file cannot necessarily be detected. Optional encryption protects entries with a key, which is needed to rewrite them. The log is tamper-evident, not immutable, and it reduces risk. You can also send events to an append-only store of your own.

RagGuard events can contain the component name, tenant, caller, chunk identifier, source, outcome, rule findings, correlation id, timestamp and duration. The caller is hashed by default, including the fallback value `anonymous`; Raw mode writes it unchanged. The file log stores rule codes and details, but not full findings or outcome. RagGuard does not put chunk content or matched values into its audit fields; user-supplied messages and identifiers are written as supplied and should not contain sensitive text.

## Dependency injection assembly

`AddRagGuard` is compiled into `DataFence.RagGuard.dll` while retaining the `DataFence.RagGuard.DependencyInjection` namespace. The assembly depends on the external `Microsoft.Extensions.DependencyInjection.Abstractions` package; Microsoft assemblies are not bundled. Direct-DLL users should add that package when their host does not already provide it, and add `Microsoft.Extensions.DependencyInjection` if they also need a container implementation.

When upgrading, rebuild applications against this release and remove any manual reference to the former `DataFence.RagGuard.DependencyInjection.dll`.

## Extension points

- `IChunkPolicy` for custom access rules (ACC005).
- `IChunkInspector` for your own check on the sanitized text, for example a semantic detector.
- `IAuditLog` for your audit destination.

## Configuration

Evaluation settings live in `RagGuardOptions`. Rule severities can be overridden and applicable rules disabled; severity only labels findings and does not change enforcement. The system-rule exceptions are described above. RGL001 also remains enforced when disabled and produces no finding whose severity can be changed.

Copyright (c) 2026 DataFenceComponents. All rights reserved.
