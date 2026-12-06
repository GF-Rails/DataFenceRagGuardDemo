// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class AccessControlDemo
    {
        // Role names such as "payroll" are placeholders. Use the role names your own sign-in already has.
        public static void StartDemo()
        {
            var guard = new RagGuard();
            var tenantGuard = new RagGuard(new RagGuardOptions { BlockChunksWithoutTenant = true });
            DocumentChunk[] retrievedChunks;
            System.Security.Claims.ClaimsPrincipal user;
            RagEvaluationResult result;

            Console.WriteLine("1. (approved) No user is given, so no access checks run. Both chunks are approved.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "handbook.pdf", "Holiday policy."),
                new DocumentChunk("c2", "opening-hours.pdf", "We open at 9.")
            };
            result = guard.Evaluate(retrievedChunks);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("2. (approved) No user is given, so a chunk with a tenant, role and classification is approved too.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "acme-salary-bands.pdf", "Acme salary bands.") { TenantId = "acme", Classification = DataClassification.Confidential, RequiredRoles = new List<string> { "payroll" } }
            };
            result = guard.Evaluate(retrievedChunks);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("3. (approved) A user with no tenant, role or classification sees a plain chunk.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "handbook.pdf", "Holiday policy.")
            };
            user = DemoOnly.GetUser("alice");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("4. (approved) A chunk with no tenant is shown to a user who has a tenant.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "company-news.pdf", "Company news.")
            };
            user = DemoOnly.GetUser("alice", tenant: "acme");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("5. (approved) A Public chunk is shown to a user with no classification limit.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "opening-hours.pdf", "We open at 9.") { Classification = DataClassification.Public }
            };
            user = DemoOnly.GetUser("alice");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("6. (approved) A Company A user sees both Company A chunks.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" },
                new DocumentChunk("c2", "acme-news.pdf", "Acme news.") { TenantId = "acme" }
            };
            user = DemoOnly.GetUser("alice", tenant: "acme");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("7. (approved) An employee sees an Internal chunk. Internal is their limit.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "expenses-policy.pdf", "Expense rules.") { Classification = DataClassification.Internal }
            };
            user = DemoOnly.GetUser("alice", classification: "Internal");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("8. (approved) A manager sees a Confidential chunk. Confidential is their limit.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "team-review.pdf", "Team review notes.") { Classification = DataClassification.Confidential }
            };
            user = DemoOnly.GetUser("bob", classification: "Confidential");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("9. (approved) An executive sees a Restricted chunk. Restricted is their limit.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "board-minutes.pdf", "Board minutes.") { Classification = DataClassification.Restricted }
            };
            user = DemoOnly.GetUser("erin", classification: "Restricted");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("10. (approved) A user with the required role sees the salary chunk.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { RequiredRoles = new List<string> { "payroll" } }
            };
            user = DemoOnly.GetUser("carol", role: "payroll");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("11. (approved) A chunk lists two roles, and a user with only one of them still sees it.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "bonus-plan.pdf", "Bonus plan.") { RequiredRoles = new List<string> { "payroll", "finance" } }
            };
            user = DemoOnly.GetUser("dave", role: "finance");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("12. (approved) Tenant and classification both match.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme", Classification = DataClassification.Internal }
            };
            user = DemoOnly.GetUser("alice", tenant: "acme", classification: "Internal");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("13. (approved) Tenant, classification and role all match.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "acme-salary-bands.pdf", "Acme salary bands.") { TenantId = "acme", Classification = DataClassification.Confidential, RequiredRoles = new List<string> { "payroll" } }
            };
            user = DemoOnly.GetUser("carol", tenant: "acme", role: "payroll", classification: "Confidential");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("14. (blocked) No user is given, but BlockChunksWithoutTenant is on, so a chunk with no tenant is blocked.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "company-news.pdf", "Company news."),
                new DocumentChunk("c2", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" }
            };
            result = tenantGuard.Evaluate(retrievedChunks);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("15. (blocked) An Internal chunk is blocked for a user with no classification limit.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "expenses-policy.pdf", "Expense rules.") { Classification = DataClassification.Internal }
            };
            user = DemoOnly.GetUser("alice");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("16. (blocked) A Company B user is blocked from the Company A chunk but sees the Company B chunk.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" },
                new DocumentChunk("c2", "globex-handbook.pdf", "Globex holiday policy.") { TenantId = "globex" }
            };
            user = DemoOnly.GetUser("zoe", tenant: "globex");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("17. (blocked) A user without the required role is blocked from the salary chunk.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { RequiredRoles = new List<string> { "payroll" } }
            };
            user = DemoOnly.GetUser("alice", role: "sales");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("18. (blocked) A chunk lists two roles, and the user has neither.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "bonus-plan.pdf", "Bonus plan.") { RequiredRoles = new List<string> { "payroll", "finance" } }
            };
            user = DemoOnly.GetUser("alice", role: "sales");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("19. (blocked) A user with no tenant is blocked from a Company A chunk.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" }
            };
            user = DemoOnly.GetUser("alice");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("20. (blocked) An Internal user is blocked from a Confidential chunk.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "team-review.pdf", "Team review notes.") { Classification = DataClassification.Confidential }
            };
            user = DemoOnly.GetUser("alice", classification: "Internal");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("21. (blocked) The role matches but the tenant is wrong.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "acme-salary-bands.pdf", "Acme salary bands.") { TenantId = "acme", RequiredRoles = new List<string> { "payroll" } }
            };
            user = DemoOnly.GetUser("zoe", tenant: "globex", role: "payroll");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("22. (blocked) The tenant matches but the role is missing.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "acme-salary-bands.pdf", "Acme salary bands.") { TenantId = "acme", RequiredRoles = new List<string> { "payroll" } }
            };
            user = DemoOnly.GetUser("alice", tenant: "acme", role: "sales");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("23. (blocked) The role matches but the classification is too high.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { Classification = DataClassification.Confidential, RequiredRoles = new List<string> { "payroll" } }
            };
            user = DemoOnly.GetUser("carol", role: "payroll", classification: "Internal");
            result = guard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("24. (blocked) BlockChunksWithoutTenant is on, so a chunk with no tenant is blocked for a user too.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "company-news.pdf", "Company news.")
            };
            user = DemoOnly.GetUser("alice", tenant: "acme");
            result = tenantGuard.Evaluate(retrievedChunks, user);
            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();
        }
    }
}
