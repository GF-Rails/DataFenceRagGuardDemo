// DataFenceComponents Copyright (c) 2026 All rights reserved.
using System.Security.Claims;
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class UsersDemo
    {
        // This demo shows how the signed-in user of your application (a ClaimsPrincipal) is passed
        // to RagGuard. Its user id goes to the audit log, and its tenant and roles are checked
        // against each chunk. Approved examples come first, blocked examples after.
        public static void StartDemo()
        {
            var guard = new RagGuard(new RagGuardOptions());

            Console.WriteLine("1. (approved) An anonymous user receives a chunk with no access requirement");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, Evaluate, DataFenceUser.Create, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates a user without a user id and evaluates a chunk with no tenant and no roles.
            // Approved: the chunk needs nothing from the user, so an anonymous user receives it.

            var chunks1 = new[] { new DocumentChunk("c1", "handbook.pdf", "Holiday policy.") };
            var user1 = DataFenceUser.Create();

            var result1 = guard.Evaluate(chunks1, user1);
            foreach (var approved in result1.ApprovedChunks)
                Console.WriteLine("   Approved: " + approved.ChunkId + ": " + approved.Content);
            foreach (var blocked in result1.BlockedChunks)
                Console.WriteLine("   Blocked:  " + blocked.ChunkId + ": " + blocked.Reason);
            Console.WriteLine();

            Console.WriteLine("2. (approved) A signed-in user created with DataFenceUser");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, Evaluate, DataFenceUser.Create, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates the signed-in user from a plain user id, without a ClaimsPrincipal.
            // Approved: the chunk needs nothing from the user, so bob receives it.

            var chunks2 = new[] { new DocumentChunk("c1", "handbook.pdf", "Holiday policy.") };
            var user2 = DataFenceUser.Create("bob");

            var result2 = guard.Evaluate(chunks2, user2);
            foreach (var approved in result2.ApprovedChunks)
                Console.WriteLine("   Approved: " + approved.ChunkId + ": " + approved.Content);
            foreach (var blocked in result2.BlockedChunks)
                Console.WriteLine("   Blocked:  " + blocked.ChunkId + ": " + blocked.Reason);
            Console.WriteLine();

            Console.WriteLine("3. (approved) A signed-in user from a ClaimsPrincipal");
            // API: RagGuard, RagGuardOptions, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Passes the ClaimsPrincipal of your application, such as HttpContext.User, as it is.
            // Approved: the chunk needs nothing from the user, so ann receives it.

            var chunks3 = new[] { new DocumentChunk("c1", "handbook.pdf", "Holiday policy.") };
            var user3 = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, "ann"),
                new Claim(ClaimTypes.NameIdentifier, "ann")
            }, "demo"));

            var result3 = guard.Evaluate(chunks3, user3);
            foreach (var approved in result3.ApprovedChunks)
                Console.WriteLine("   Approved: " + approved.ChunkId + ": " + approved.Content);
            foreach (var blocked in result3.BlockedChunks)
                Console.WriteLine("   Blocked:  " + blocked.ChunkId + ": " + blocked.Reason);
            Console.WriteLine();

            Console.WriteLine("4. (approved) A user with a tenant and a role");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, Evaluate, DocumentChunk.TenantId, DocumentChunk.RequiredRoles, DataFenceUser.Create, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates a user for acme with the payroll role and evaluates a chunk that needs both.
            // Approved: the tenant of the user matches the chunk and the user holds the role.

            var chunks4 = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { TenantId = "acme", RequiredRoles = new List<string> { "payroll" } }
            };
            var roles4 = new string[] { "payroll" };
            var user4 = DataFenceUser.Create("carol", "acme", roles4);

            var result4 = guard.Evaluate(chunks4, user4);
            foreach (var approved in result4.ApprovedChunks)
                Console.WriteLine("   Approved: " + approved.ChunkId + ": " + approved.Content);
            foreach (var blocked in result4.BlockedChunks)
                Console.WriteLine("   Blocked:  " + blocked.ChunkId + ": " + blocked.Reason);
            Console.WriteLine();

            Console.WriteLine("5. (approved) The audit log stores the user as a hash");
            // API: RagGuard, RagGuardOptions, AuditLog, DocumentChunk, DataFenceUser, Evaluate, DataFenceUser.Create, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a clean chunk for bob, then reads the log.
            // Approved: the entries name the caller as a hash, not as bob.

            var log5 = new AuditLog("ragguard-audit-demo.log", AuditLogMode.Create);
            var guard5 = new RagGuard(new RagGuardOptions(), log5);
            var chunks5 = new[] { new DocumentChunk("c1", "handbook.pdf", "Holiday policy.") };
            var user5 = DataFenceUser.Create("bob");

            var result5 = guard5.Evaluate(chunks5, user5);
            foreach (var approved in result5.ApprovedChunks)
                Console.WriteLine("   Approved: " + approved.ChunkId + ": " + approved.Content);
            foreach (var blocked in result5.BlockedChunks)
                Console.WriteLine("   Blocked:  " + blocked.ChunkId + ": " + blocked.Reason);
            foreach (var entry in log5.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId);
            Console.WriteLine();

            Console.WriteLine("6. (approved) The audit log stores the user id as it is");
            // API: RagGuard, RagGuardOptions, AuditLog, DocumentChunk, DataFenceUser, Evaluate, DataFenceUser.Create, RagGuardOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Sets the caller mode to Raw, evaluates a clean chunk for bob, then reads the log.
            // Approved: the entries name bob as the caller.

            var log6 = new AuditLog("ragguard-audit-demo.log", AuditLogMode.Create);
            var options6 = new RagGuardOptions();
            options6.AuditCallerIdMode = AuditCallerIdMode.Raw;
            var guard6 = new RagGuard(options6, log6);
            var chunks6 = new[] { new DocumentChunk("c1", "handbook.pdf", "Holiday policy.") };
            var user6 = DataFenceUser.Create("bob");

            var result6 = guard6.Evaluate(chunks6, user6);
            foreach (var approved in result6.ApprovedChunks)
                Console.WriteLine("   Approved: " + approved.ChunkId + ": " + approved.Content);
            foreach (var blocked in result6.BlockedChunks)
                Console.WriteLine("   Blocked:  " + blocked.ChunkId + ": " + blocked.Reason);
            foreach (var entry in log6.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId);
            Console.WriteLine();

            Console.WriteLine("7. (approved) The audit log carries your correlation id and the tenant of the user");
            // API: RagGuard, RagGuardOptions, AuditLog, DocumentChunk, DataFenceUser, Evaluate, DataFenceUser.Create, DocumentChunk.TenantId, RagGuardOptions.AuditCallerIdMode, AuditCallerIdMode.Raw, AuditLogMode.Create, AuditLog.Read, AuditEntry.Number, AuditEntry.Type, AuditEntry.CallerId, AuditEntry.CorrelationId, AuditEntry.TenantId, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk for bob of acme with your own correlation id, then reads the log.
            // Approved: every entry shows users-7 as the correlation id and acme as the tenant.

            var log7 = new AuditLog("ragguard-audit-demo.log", AuditLogMode.Create);
            var options7 = new RagGuardOptions();
            options7.AuditCallerIdMode = AuditCallerIdMode.Raw;
            var guard7 = new RagGuard(options7, log7);
            var chunks7 = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" }
            };
            var user7 = DataFenceUser.Create("bob", tenantId: "acme");

            var result7 = guard7.Evaluate(chunks7, user7, "users-7");
            foreach (var approved in result7.ApprovedChunks)
                Console.WriteLine("   Approved: " + approved.ChunkId + ": " + approved.Content);
            foreach (var blocked in result7.BlockedChunks)
                Console.WriteLine("   Blocked:  " + blocked.ChunkId + ": " + blocked.Reason);
            foreach (var entry in log7.Read())
                Console.WriteLine("   " + entry.Number + " " + entry.Type + " caller=" + entry.CallerId + " tenant=" + entry.TenantId + " correlation=" + entry.CorrelationId);
            Console.WriteLine();

            Console.WriteLine("8. (blocked) An anonymous user, the chunk needs a tenant");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, Evaluate, DocumentChunk.TenantId, DataFenceUser.Create, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates a user without a user id and evaluates a chunk that belongs to acme.
            // Blocked: an anonymous user carries no tenant, so it does not match the chunk tenant.

            var chunks8 = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" }
            };
            var user8 = DataFenceUser.Create();

            var result8 = guard.Evaluate(chunks8, user8);
            foreach (var approved in result8.ApprovedChunks)
                Console.WriteLine("   Approved: " + approved.ChunkId + ": " + approved.Content);
            foreach (var blocked in result8.BlockedChunks)
                Console.WriteLine("   Blocked:  " + blocked.ChunkId + ": " + blocked.Reason);
            Console.WriteLine();

            Console.WriteLine("9. (blocked) A user from another tenant");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, Evaluate, DocumentChunk.TenantId, DataFenceUser.Create, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates a user for the globex tenant and evaluates a chunk that belongs to acme.
            // Blocked: the tenant of the user differs from the tenant of the chunk.

            var chunks9 = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" }
            };
            var user9 = DataFenceUser.Create("dave", tenantId: "globex");

            var result9 = guard.Evaluate(chunks9, user9);
            foreach (var approved in result9.ApprovedChunks)
                Console.WriteLine("   Approved: " + approved.ChunkId + ": " + approved.Content);
            foreach (var blocked in result9.BlockedChunks)
                Console.WriteLine("   Blocked:  " + blocked.ChunkId + ": " + blocked.Reason);
            Console.WriteLine();

            Console.WriteLine("10. (blocked) A signed-in user without the required role");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, Evaluate, DocumentChunk.RequiredRoles, DataFenceUser.Create, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Creates a signed-in user with no roles and evaluates a chunk that needs payroll.
            // Blocked: the user does not hold the required role.

            var chunks10 = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { RequiredRoles = new List<string> { "payroll" } }
            };
            var user10 = DataFenceUser.Create("erin");

            var result10 = guard.Evaluate(chunks10, user10);
            foreach (var approved in result10.ApprovedChunks)
                Console.WriteLine("   Approved: " + approved.ChunkId + ": " + approved.Content);
            foreach (var blocked in result10.BlockedChunks)
                Console.WriteLine("   Blocked:  " + blocked.ChunkId + ": " + blocked.Reason);
            Console.WriteLine();
        }
    }
}
