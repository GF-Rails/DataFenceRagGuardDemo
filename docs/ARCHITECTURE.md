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
- Timeouts and unexpected evaluation errors fail closed. Missing tenant labels are blocked only when `BlockChunksWithoutTenant` is enabled and its rule is active.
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
| 6 | Audit | none | When an audit log is configured, one event per chunk and one per batch. |

A chunk dropped by a stage never reaches a later stage.

## Data flow

1. The caller passes the retrieved chunks, optionally with a signed-in `ClaimsPrincipal`.
2. When a user is supplied, the caller's tenant, roles and classification ceiling are read from the claims named in `RagGuardOptions`. Without a user, those access checks and custom policies are skipped; `BlockChunksWithoutTenant` still applies when enabled.
3. Each stage works on a private copy of the text. The original `DocumentChunk` is never changed.
4. The result holds approved chunks with sanitized text, blocked records with the chunk identifier, source, rule codes and reason, and findings with rule codes and positions. Findings do not contain matched values.

## Fail-closed behaviour

| Situation | Result |
|---|---|
| Tenant missing | The chunk passes the tenant check, or is dropped (ACC004) when `BlockChunksWithoutTenant` is true and the rule is active. |
| Evaluation exceeds `EvaluationTimeout` | Every chunk is blocked (SYS001). |
| A policy, inspector or scanner throws an unexpected error | Every chunk is blocked (SYS002). |
| A synchronous call reaches a policy or inspector with only an asynchronous implementation | `InvalidOperationException`. Use `EvaluateAsync`. |
| The caller's token is cancelled | `OperationCanceledException`. No result is returned. |
| The audit log throws | The result is unchanged. |

Disabling SYS001 or SYS002 silences the report only. The chunks are still blocked.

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
| `PartialMask` | Letters and digits are hidden and the last four are kept. Secrets (SEN006 to SEN008) always use a token. |
| `SuppressChunk` | The whole chunk is removed. |

Card numbers are reported only when they pass the Luhn check.

## Audit

`IAuditLog` is the only audit contract (`NullAuditLog`, `DelegateAuditLog` and `AuditLog` are provided). `AuditLog` writes events to a file and reads them back. With `tamperEvident: true` it writes a hash chain, optionally encrypted, so that an edited, deleted or swapped line can be detected. It is tamper-evident, not immutable, and it reduces risk. You can also send events to an append-only store of your own.

Events contain the component name, the tenant, the caller (a hash of the user id by default, or the plain name when you choose Raw mode), the chunk id, source, outcome, rule findings, a correlation id shared by one evaluation, a timestamp and a duration. They never contain chunk text or matched values.

## Extension points

- `IChunkPolicy` for custom access rules (ACC005).
- `IChunkInspector` for your own check on the sanitized text, for example a semantic detector.
- `IAuditLog` for your audit destination.

## Configuration

Every setting lives in `RagGuardOptions` and has a safe default. Any rule can be disabled and any severity can be overridden. Severity only labels the event. It never changes whether a rule is enforced.

Copyright (c) 2026 DataFenceComponents. All rights reserved.
