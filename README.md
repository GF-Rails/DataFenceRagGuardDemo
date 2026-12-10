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

var chunk1 = new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days.");
chunk1.TenantId = "acme";
chunk1.Classification = DataClassification.Internal;

var chunk2 = new DocumentChunk("c2", "hr-handbook.pdf", "Employee SSN 123-45-6789 is on file.");
chunk2.TenantId = "acme";
chunk2.Classification = DataClassification.Internal;

var chunks = new List<DocumentChunk>();
chunks.Add(chunk1);
chunks.Add(chunk2);

ClaimsPrincipal user = /* the signed-in user, with a TenantId claim */;
RagEvaluationResult result = guard.Evaluate(chunks, user);

foreach (ApprovedChunk approved in result.ApprovedChunks)
{
	// approved.Content is the sanitized text. Put only this into the prompt.
}
```

## Options are fixed at construction

RagGuard copies its options when you create it, and validates them at that point. Changing the options object afterwards has no effect on a component that already exists, and no error or warning is raised. This is deliberate: a setting can never change while an async call is running. To apply a change, create a new RagGuard from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data is not part of the options and is unaffected.

## What is a chunk?

A document is broken into chunks. Before an AI assistant can search your documents, each document (a PDF, a web page, a policy file) is cut into smaller pieces. Each piece is a **chunk**: a few sentences or paragraphs of the document's text. Your system does this ahead of time, or a service you use does it for you, and the chunks are stored in a search index or vector database.

When a user asks a question, your search returns the stored chunks that relate to that question. It returns existing chunks. It does not create new ones. The assistant is given the question plus those chunks and writes its answer from them, so anything in a returned chunk can end up in the answer.

That is what RagGuard checks. A returned chunk can belong to another customer, be marked confidential, hide an instruction aimed at the AI, or contain personal data.

Your chunk and `DocumentChunk` are two different objects:

| Term | What it is | Who defines it |
|---|---|---|
| Chunk | A piece of a document, as your search tool stores and returns it. The type and field names depend on your search tool. | You and your search tool |
| `DocumentChunk` | RagGuard's own object. It holds the text of one chunk and the labels RagGuard needs to decide on it. | RagGuard |

RagGuard cannot read your search tool's chunk type. For every chunk your search returns, you create one `DocumentChunk` and copy these values onto it:

| Copy this | Into this `DocumentChunk` value |
|---|---|
| The chunk's id | `ChunkId` |
| Where the document came from, such as `returns-policy.pdf`. RagGuard never opens it. | `Source` |
| The chunk's text | `Content` |
| The tenant stored with the document when it was added | `TenantId` |
| The sensitivity label stored with the document when it was added | `Classification` |

## How the pieces connect

RagGuard does not search, open or download documents. Your application does that, and RagGuard checks what comes back.

1. **Ingestion (once):** your pipeline splits documents into chunks and stores each chunk with its labels: source, tenant, classification and roles.
2. **Retrieval (every question):** your search returns the best matching chunks with their stored labels.
3. **Mapping:** you create one `DocumentChunk` for each chunk returned. RagGuard has no connectors, so this is a few lines in your code.
4. **RagGuard:** `Evaluate(chunks, user)` returns the chunks this user may see, sanitized.
5. **Prompt:** you put `result.ApprovedChunks` into the prompt.

Example of step 3. The names `hits` and `hit` depend on your search library:

```csharp
var chunks = new List<DocumentChunk>();
foreach (var hit in hits)
{
	var chunk = new DocumentChunk(hit.Id, hit.FileName, hit.Text);
	chunk.TenantId = hit.Tenant;
	chunk.Classification = hit.Classification;
	chunks.Add(chunk);
}
```

**The source** is only a label for where the text came from, for example a file name. RagGuard never opens it. It is compared with `AllowedSourcePrefixes` and written to the audit log.

**The user** is a standard .NET `ClaimsPrincipal`: a list of facts (claims) about the person asking the question. It is not an operating system account and it does not log anyone in. RagGuard does not require the user to be signed in. It reads only these claims:

| Claim | Constant | Compared with |
|---|---|---|
| `TenantId` | `RagGuardClaims.TenantId` | `DocumentChunk.TenantId`. The values must match exactly, including upper and lower case (ACC001). |
| `Classification` | `RagGuardClaims.Classification` | The highest level the user may see, as a `DataClassification` name such as `Confidential`. Case is ignored. A missing or unreadable value uses `DefaultMaximumClassification`, which is `Internal` (ACC003). |
| Role (`ClaimTypes.Role`) | none | `DocumentChunk.RequiredRoles`. The user needs at least one. Case is ignored (ACC002). |

The tenant is the owner of the data, such as one customer company. The value is a string chosen by your system, and the same string must be used on the chunks and on the user.

**Set `TenantId` and `Classification` on every chunk.** A chunk without them is blocked with ACC004, so a first test with unlabeled chunks shows everything blocked.

**Blocked text is never kept.** `BlockedChunks` hold the chunk ID and the rule codes only, because the text can itself be sensitive. Use the chunk ID to find the original in your own document store.

`Evaluate` runs on the calling thread and needs no `async`.

## Dependency injection

```csharp
services.AddRagGuard(options => options.OnPromptInjection = InjectionAction.StripSpan);
```

Ask for `IRagGuardEvaluator` where you need it. A registered `IAuditLog`, `IChunkPolicy` or `IChunkInspector` is used automatically.

## Users and audit

The signed-in user is a standard `ClaimsPrincipal`. In a web application pass `HttpContext.User` directly. When your application has no `ClaimsPrincipal` yet, create one:

```csharp
var user = DataFenceUser.Create("ann", tenantId: "acme", roles: new[] { "Support" });
```

`DataFenceUser.Create` returns an anonymous principal when the user id is blank. It does not store or register users.

Audit events carry the component name, a correlation id shared by one evaluation, and the caller id. The caller id is written as a hash by default, so a log never holds the plain user id. `AuditCallerId.Format` gives the same value for every DataFence component.

`AuditLog` is an audit log that writes events to a file. Give it a path, pass it to `RagGuard`, and read the entries back with `Read`, `Find`, `Get`, `First`, `Last` and `Count`. `Write` adds a note of your own. `AuditLogMode.Append` (the default) adds to an existing file, and `AuditLogMode.Create` starts a new one. With `tamperEvident: true` each line is chained to the previous one, and `Verify` detects an edited, deleted or swapped line. An optional 32-byte key encrypts every line. It is tamper-evident, not immutable, and it reduces risk.
## Pipeline

The stages always run in this order. A chunk that is dropped by a stage never reaches a later stage.

1. **Source and freshness (SRC)**: allowed sources, minimum relevance and trust, expiry.
2. **Access (ACC)**: tenant, roles, classification ceiling, your own policies.
3. **Injection (INJ)**: known patterns and obfuscation. INJ008 (an instruction split across neighbouring chunks) scans only chunks that passed SRC and ACC.
4. **Sensitive data (SEN)**: PII and secrets are redacted.
5. **Your inspectors**: optional `IChunkInspector` checks, run on the sanitized text. Policies and inspectors have a synchronous method (quick checks, used by `Evaluate`) and an asynchronous method (checks that wait for a database or service, used by `EvaluateAsync`).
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
| SEN002 | Sensitive data | High | A payment card number. |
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
- Its tamper-evident audit log is tamper-evident, not immutable or tamper-proof. `IAuditLog` is the hook for your own store.

## Documentation

- [API reference](docs/API.md)
- [Architecture](docs/ARCHITECTURE.md)

Copyright (c) 2026 DataFenceComponents. All rights reserved.

Release version: 1.0.9
