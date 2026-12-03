// DataFenceComponents Copyright (c) 2026 All rights reserved.
using System.Security.Claims;
using DataFence.RagGuard;

namespace Demo.Tests
{
    // Demo only, not part of the components. Small helpers shared by the demo files.
    public static class DemoSupport
    {
        // A signed-in caller. In a real application this comes from your sign-in (for example the ASP.NET Core User).
        public static ClaimsPrincipal Caller(string name, string tenant, string? role = null, string? classification = null)
        {
            var claims = new List<Claim> { new(ClaimTypes.Name, name), new("tenant_id", tenant) };
            if (role is not null) claims.Add(new Claim(ClaimTypes.Role, role));
            if (classification is not null) claims.Add(new Claim("classification", classification));
            return new ClaimsPrincipal(new ClaimsIdentity(claims, "demo"));
        }

        // A chunk as your retriever would return it, with the metadata that was stored when the document was ingested.
        public static DocumentChunk Chunk(string id, string source, string text, string tenant = "acme",
            DataClassification classification = DataClassification.Internal) =>
            new(id, source, text) { TenantId = tenant, Classification = classification };

        public static void Print(RagEvaluationResult result)
        {
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   approved {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (sanitized)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   blocked  {blocked.ChunkId}: {string.Join(", ", blocked.RuleIds)}");
        }
    }

    // Demo only, not part of the components. An audit log that prints each event. A real application writes to its own
    // file or database. Events never contain the chunk text.
    public sealed class ConsoleAuditLog : IRagAuditLog
    {
        public Task WriteAsync(RagAuditEvent e, CancellationToken cancellationToken)
        {
            string rules = string.Join(",", e.Findings.Select(f => f.RuleId).Distinct());
            Console.WriteLine($"   [audit] {e.Type,-14} chunk={e.ChunkId ?? "(batch)",-8} rules={(rules.Length == 0 ? "-" : rules)}");
            return Task.CompletedTask;
        }
    }
}
