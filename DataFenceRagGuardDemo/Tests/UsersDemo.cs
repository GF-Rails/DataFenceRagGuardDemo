// DataFenceComponents Copyright (c) 2026 All rights reserved.
using System.Security.Claims;
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class UsersDemo
    {
        // This demo shows how the caller is passed to RagGuard as a ClaimsPrincipal. A web application
        // passes its signed-in User directly, and DataFenceUser.Create builds a principal for
        // callers that are not a ClaimsPrincipal yet. A caller with no user id is anonymous, and
        // anonymous callers carry no tenant or roles, so chunks that need them are blocked.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) A ClaimsPrincipal you already have is passed as it is.");
            // API: DocumentChunk, DocumentChunk.TenantId, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk for a ClaimsPrincipal that carries the tenant claim.
            // It is approved because the tenant of the user matches the tenant of the chunk.

            var guard1 = new RagGuard(new RagGuardOptions());
            var chunks1 = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" }
            };
            // In a web application this is the HttpContext.User. Here the user is built by hand.
            var user1 = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "alice"), new Claim(DataFenceClaims.TenantId, "acme") }, "demo"));

            var result1 = guard1.Evaluate(chunks1, user1);
            foreach (var approved in result1.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result1.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("2. (approved) DataFenceUser.Create builds a principal with a tenant.");
            // API: DataFenceUser.Create, DocumentChunk, DocumentChunk.TenantId, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates a signed-in principal from a user id and a tenant, then evaluates a chunk.
            // It is approved because the tenant of the principal matches the tenant of the chunk.

            var guard2 = new RagGuard(new RagGuardOptions());
            var chunks2 = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" }
            };
            var user2 = DataFenceUser.Create("bob", tenantId: "acme");

            var result2 = guard2.Evaluate(chunks2, user2);
            foreach (var approved in result2.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result2.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("3. (approved) DataFenceUser.Create builds a principal with a role.");
            // API: DataFenceUser.Create, DocumentChunk, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates a signed-in principal that holds the payroll role, then evaluates a chunk that needs it.
            // It is approved because the principal holds the required role.

            var guard3 = new RagGuard(new RagGuardOptions());
            var chunks3 = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { RequiredRoles = new List<string> { "payroll" } }
            };
            var user3 = DataFenceUser.Create("carol", roles: new[] { "payroll" });

            var result3 = guard3.Evaluate(chunks3, user3);
            foreach (var approved in result3.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result3.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("4. (blocked) An anonymous caller has no role.");
            // API: DataFenceUser.Create, DocumentChunk, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates a principal without a user id, which is anonymous, and evaluates a chunk that needs a role.
            // It is blocked because an anonymous principal carries no roles.

            var guard4 = new RagGuard(new RagGuardOptions());
            var chunks4 = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { RequiredRoles = new List<string> { "payroll" } }
            };
            var user4 = DataFenceUser.Create();

            var result4 = guard4.Evaluate(chunks4, user4);
            foreach (var approved in result4.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result4.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("5. (blocked) A principal from another tenant.");
            // API: DataFenceUser.Create, DocumentChunk, DocumentChunk.TenantId, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates a principal for the globex tenant and evaluates a chunk that belongs to acme.
            // It is blocked because the tenant of the principal differs from the tenant of the chunk.

            var guard5 = new RagGuard(new RagGuardOptions());
            var chunks5 = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" }
            };
            var user5 = DataFenceUser.Create("dave", tenantId: "globex");

            var result5 = guard5.Evaluate(chunks5, user5);
            foreach (var approved in result5.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result5.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("6. (blocked) A signed-in principal without the required role.");
            // API: DataFenceUser.Create, DocumentChunk, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates a signed-in principal with no roles and evaluates a chunk that needs the payroll role.
            // It is blocked because the principal does not hold the required role.

            var guard6 = new RagGuard(new RagGuardOptions());
            var chunks6 = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { RequiredRoles = new List<string> { "payroll" } }
            };
            var user6 = DataFenceUser.Create("erin");

            var result6 = guard6.Evaluate(chunks6, user6);
            foreach (var approved in result6.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result6.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();
        }
    }
}
