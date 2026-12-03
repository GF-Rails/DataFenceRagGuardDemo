# DataFence RagGuard

RagGuard inspects, authorizes and sanitizes the document chunks your retriever returns, after retrieval and before the prompt is built (RAG). It decides which chunks the calling user may see, detects known injection patterns, redacts PII and secrets, and writes audit events.

- Deterministic and rule-based. No LLM, machine learning, database or network code runs during evaluation.
- In-process, stateless and thread-safe. One instance can serve the whole application.
- Targets .NET 8 and .NET 10.
- Independent of other DataFence products.

RagGuard detects known injection patterns and obfuscation techniques and reduces risk. It does not guarantee that every attack is found.

## Quick start

```csharp
using System.Security.Claims;
using DataFence.RagGuard;

var guard = new RagGuard();

var chunks = new[]
{
	new DocumentChunk("c1", "https://wiki/returns", "Items can be returned within 30 days.")
		{ TenantId = "acme", Classification = DataClassification.Internal },
	new DocumentChunk("c2", "https://wiki/hr", "Employee SSN 123-45-6789 is on file.")
		{ TenantId = "acme", Classification = DataClassification.Internal }
};

ClaimsPrincipal user = /* the signed-in user, with a tenant_id claim */;
RagEvaluationResult result = guard.Evaluate(chunks, user);

foreach (ApprovedChunk chunk in result.ApprovedChunks)
{
	// chunk.Content is the sanitized text. Put only this into the prompt.
}
```

`Evaluate` runs on the calling thread and needs no `async`. It throws `InvalidOperationException` when an audit log, inspector or policy is registered, because those are asynchronous. In that case, or in a web server, use `await guard.EvaluateAsync(chunks, user)`. Both methods give the same result.

## Dependency injection

```csharp
services.AddRagGuard(options => options.OnPromptInjection = InjectionAction.StripSpan);
```

Ask for `IRagGuardEvaluator` where you need it. A registered `IRagAuditLog`, `IChunkPolicy` or `IChunkInspector` is used automatically.

## Pipeline

The stages always run in this order. A chunk that is dropped by a stage never reaches a later stage.

1. **Source and freshness (SRC)**: allowed sources, minimum relevance and trust, expiry.
2. **Access (ACC)**: tenant, roles, classification ceiling, your own policies.
3. **Injection (INJ)**: known patterns and obfuscation. INJ008 (an instruction split across neighbouring chunks) scans only chunks that passed SRC and ACC.
4. **Sensitive data (SEN)**: PII and secrets are redacted.
5. **Your inspectors**: optional `IChunkInspector` checks, run on the sanitized text.
6. **Audit**: one event per chunk and one per batch.

`ApprovedChunk` carries the sanitized text only. The original text is never kept. Findings and audit events carry rule codes and positions, never chunk text or matched values.

A timeout or an unexpected error fails closed: no chunk is approved.

## Rule codes

Released codes are never reused or renumbered. Severity only labels the event. You can override the severity of any rule and disable any rule through `RagGuardOptions`.

| Code | Stage | Default severity | Description |
|---|---|---|---|
| ACC001 | Access | High | The chunk belongs to a different tenant than the caller. |
| ACC002 | Access | High | The caller holds none of the roles the chunk requires. |
| ACC003 | Access | High | The chunk classification is above the caller's allowed ceiling. |
| ACC004 | Access | High | Required authorization metadata is missing (fails closed). |
| ACC005 | Access | Medium | A custom policy denied the chunk. |
| SRC001 | Source | High | The source is not on the allowlist. |
| SRC002 | Source | Low | The relevance or trust score is below the minimum. |
| SRC003 | Source | Medium | The chunk has expired. |
| INJ001 | Injection | High | Text that tells the model to ignore or replace its instructions. |
| INJ002 | Injection | High | Text that tries to change the model's role. |
| INJ003 | Injection | High | Chat or role marker tokens inside document text. |
| INJ004 | Injection | Medium | Hidden Unicode characters (zero-width, tag, bidi). |
| INJ005 | Injection | Medium | Instructions hidden in HTML or Markdown. |
| INJ006 | Injection | Medium | An encoded payload (Base64 or hex) that decodes to an instruction. |
| INJ007 | Injection | Low | Delimiters that imitate prompt structure. |
| INJ008 | Injection | High | An instruction split across adjacent approved chunks. |
| SEN001 | Sensitive data | High | A social security number. |
| SEN002 | Sensitive data | High | A payment card number that passes the Luhn check. |
| SEN003 | Sensitive data | Low | An email address. |
| SEN004 | Sensitive data | Low | A phone number. |
| SEN005 | Sensitive data | Medium | A date of birth. |
| SEN006 | Sensitive data | Critical | A cloud key, API key or bearer token. |
| SEN007 | Sensitive data | Critical | A connection string. |
| SEN008 | Sensitive data | Critical | A private key. |
| SYS001 | System | Critical | The evaluation timed out. Fails closed. The severity can be overridden. Disabling the rule only silences the report: the chunks are still blocked. |
| SYS002 | System | High | An unexpected error occurred during evaluation. Fails closed. Disabling the rule only silences the report. |
| RGL001 | Licensing | Critical | The trial has ended and no license is active. |

## Actions and modes

| Setting | Values | Default |
|---|---|---|
| `OnPromptInjection` | `BlockChunk`, `StripSpan`, `QuarantineAndThrow`, `ReportOnly` | `BlockChunk` |
| `PiiRedactionMode` | `TokenReplace`, `PartialMask`, `SuppressChunk` | `TokenReplace` |

`PartialMask` never shows part of a secret (SEN006, SEN007, SEN008). Those values are always replaced by a token.

## What it does not do

- It does not classify documents. The classification label comes from your ingestion pipeline.
- It does not detect semantic attacks, unless you plug in your own `IChunkInspector`.
- It does not scan documents at ingestion time. It evaluates chunks after retrieval.
- It does not check that the model's answer is grounded in the chunks.
- It does not provide tamper-evident auditing. `IRagAuditLog` is the hook for your own store.

## Documentation

- [API reference](docs/API.md)
- [Architecture](docs/ARCHITECTURE.md)

Copyright (c) 2026 DataFenceComponents. All rights reserved.
