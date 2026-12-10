# RagGuard architecture

## Where it sits

```
vector store -> retriever -> RagGuard.Evaluate or EvaluateAsync -> prompt builder -> model
```

RagGuard runs in your process after retrieval and before the prompt is built. It does not store, index or retrieve documents.

## Design rules

- Deterministic and rule-based. The same input always gives the same result.
- No LLM, machine learning, database or network code runs during evaluation.
- Stateless and thread-safe. One `RagGuard` instance can serve every request.
- Fail closed. A missing label, a timeout or an unexpected error never lets a chunk through.
`Evaluate` runs the synchronous methods of policies and inspectors and throws `InvalidOperationException` if one has only an asynchronous method. `EvaluateAsync` runs the asynchronous methods, which call the synchronous ones by default. An audit log

## Pipeline

| Order | Stage | Rules | What it does |
|---|---|---|---|
| 1 | Source and freshness | SRC001 to SRC003 | Allowed sources, minimum relevance and trust, expiry. |
| 2 | Access | ACC001 to ACC005 | Tenant, roles, classification ceiling, then your `IChunkPolicy` hooks. |
| 3 | Injection | INJ001 to INJ007 | Known injection patterns and obfuscation in each chunk. The action in `OnPromptInjection` is applied. |
| 3b | Split payload | INJ008 | Looks for an instruction that starts at the end of one chunk and continues in the next. Scans only chunks that passed stages 1 and 2 and stage 3. |
| 4 | Sensitive data | SEN001 to SEN008 | Redacts PII and secrets according to `PiiRedactionMode`. |
| 5 | Inspectors | your rule ids | Your `IChunkInspector` hooks see the sanitized text. A `Blocked` finding drops the chunk. |
| 6 | Audit | none | One event per chunk and one per batch. |

A chunk dropped by a stage never reaches a later stage.

## Data flow

1. The caller passes the retrieved chunks and the signed-in `ClaimsPrincipal`.
2. The caller's tenant, roles and classification ceiling are read from the claims named in `RagGuardOptions`.
3. Each stage works on a private copy of the text. The original `DocumentChunk` is never changed.
4. The result holds approved chunks (sanitized text only), blocked records (rule codes only) and findings (rule codes and positions only).

## Fail-closed behaviour

| Situation | Result |
|---|---|
| Tenant or classification missing | The chunk is dropped (ACC004), unless `FailClosedOnMissingMetadata` is false. |
| Evaluation exceeds `EvaluationTimeout` | Every chunk is blocked (SYS001). |
| A policy, inspector or scanner throws | Every chunk is blocked (SYS002). |
| The caller's token is cancelled | `OperationCanceledException`. No result is returned. |
| The audit log throws | The result is unchanged. |

Disabling SYS001 or SYS002 silences the report only. The chunks are still blocked.

## Injection actions

| Action | Effect |
|---|---|
| `BlockChunk` | The whole chunk is removed. |
| `StripSpan` | Only the matching text is removed. The chunk is marked as redacted. |
| `QuarantineAndThrow` | An audit event is written and `RagGuardSecurityException` is thrown. |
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
