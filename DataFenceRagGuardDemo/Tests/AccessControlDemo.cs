// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class AccessControlDemo
    {
        // This demo shows how RagGuard decides whether a signed-in user may see each chunk. It
        // compares the tenant, the required roles and the classification of the chunk with those of
        // the user, and the examples without a user skip those checks. Role names such as payroll
        // are placeholders, so use the role names your own sign-in already has.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) No user is given, so no access checks run. Both chunks are approved.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates two plain chunks without a user, so the access checks are skipped.
            // Both chunks are approved because no rule finds a problem in their text.

            var guard1 = new RagGuard();
            var chunks1 = new[]
            {
                new DocumentChunk("c1", "handbook.pdf", "Holiday policy."),
                new DocumentChunk("c2", "opening-hours.pdf", "We open at 9.")
            };

            var result1 = guard1.Evaluate(chunks1);
            foreach (var approved in result1.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result1.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("2. (approved) No user is given, so a chunk with a tenant, role and classification is approved too.");
            // API: RagGuard, DocumentChunk, DocumentChunk.TenantId, DocumentChunk.Classification, DataClassification.Confidential, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a tenant, a required role and a classification, but no user.
            // It is approved because without a user the access checks are skipped.

            var guard2 = new RagGuard();
            var chunks2 = new[]
            {
                new DocumentChunk("c1", "acme-salary-bands.pdf", "Acme salary bands.") { TenantId = "acme", Classification = DataClassification.Confidential, RequiredRoles = new List<string> { "payroll" } }
            };

            var result2 = guard2.Evaluate(chunks2);
            foreach (var approved in result2.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result2.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("3. (approved) A user with no tenant, role or classification sees a plain chunk.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a plain chunk for a user who has no tenant, role or classification.
            // It is approved because the chunk has no tenant, no required role and is Public.

            var guard3 = new RagGuard();
            var chunks3 = new[]
            {
                new DocumentChunk("c1", "handbook.pdf", "Holiday policy.")
            };
            var user3 = DemoOnly.GetUser("alice");

            var result3 = guard3.Evaluate(chunks3, user3);
            foreach (var approved in result3.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result3.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("4. (approved) A chunk with no tenant is shown to a user who has a tenant.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with no tenant for a user who belongs to tenant acme.
            // It is approved because only a chunk that has a tenant must match the user's tenant.

            var guard4 = new RagGuard();
            var chunks4 = new[]
            {
                new DocumentChunk("c1", "company-news.pdf", "Company news.")
            };
            var user4 = DemoOnly.GetUser("alice", tenant: "acme");

            var result4 = guard4.Evaluate(chunks4, user4);
            foreach (var approved in result4.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result4.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("5. (approved) A Public chunk is shown to a user with no classification limit.");
            // API: RagGuard, DocumentChunk, DocumentChunk.Classification, DataClassification.Public, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a Public chunk for a user who has no classification claim.
            // It is approved because the default limit for such a user is Public.

            var guard5 = new RagGuard();
            var chunks5 = new[]
            {
                new DocumentChunk("c1", "opening-hours.pdf", "We open at 9.") { Classification = DataClassification.Public }
            };
            var user5 = DemoOnly.GetUser("alice");

            var result5 = guard5.Evaluate(chunks5, user5);
            foreach (var approved in result5.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result5.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("6. (approved) A Company A user sees both Company A chunks.");
            // API: RagGuard, DocumentChunk, DocumentChunk.TenantId, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates two chunks of tenant acme for a user who belongs to tenant acme.
            // Both are approved because the chunk tenant equals the user's tenant.

            var guard6 = new RagGuard();
            var chunks6 = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" },
                new DocumentChunk("c2", "acme-news.pdf", "Acme news.") { TenantId = "acme" }
            };
            var user6 = DemoOnly.GetUser("alice", tenant: "acme");

            var result6 = guard6.Evaluate(chunks6, user6);
            foreach (var approved in result6.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result6.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("7. (approved) An employee sees an Internal chunk. Internal is their limit.");
            // API: RagGuard, DocumentChunk, DocumentChunk.Classification, DataClassification.Internal, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates an Internal chunk for a user whose classification limit is Internal.
            // It is approved because the chunk classification is not above the user's limit.

            var guard7 = new RagGuard();
            var chunks7 = new[]
            {
                new DocumentChunk("c1", "expenses-policy.pdf", "Expense rules.") { Classification = DataClassification.Internal }
            };
            var user7 = DemoOnly.GetUser("alice", classification: "Internal");

            var result7 = guard7.Evaluate(chunks7, user7);
            foreach (var approved in result7.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result7.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("8. (approved) A manager sees a Confidential chunk. Confidential is their limit.");
            // API: RagGuard, DocumentChunk, DocumentChunk.Classification, DataClassification.Confidential, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a Confidential chunk for a user whose classification limit is Confidential.
            // It is approved because the chunk classification is not above the user's limit.

            var guard8 = new RagGuard();
            var chunks8 = new[]
            {
                new DocumentChunk("c1", "team-review.pdf", "Team review notes.") { Classification = DataClassification.Confidential }
            };
            var user8 = DemoOnly.GetUser("bob", classification: "Confidential");

            var result8 = guard8.Evaluate(chunks8, user8);
            foreach (var approved in result8.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result8.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("9. (approved) An executive sees a Restricted chunk. Restricted is their limit.");
            // API: RagGuard, DocumentChunk, DocumentChunk.Classification, DataClassification.Restricted, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a Restricted chunk for a user whose classification limit is Restricted.
            // It is approved because the chunk classification is not above the user's limit.

            var guard9 = new RagGuard();
            var chunks9 = new[]
            {
                new DocumentChunk("c1", "board-minutes.pdf", "Board minutes.") { Classification = DataClassification.Restricted }
            };
            var user9 = DemoOnly.GetUser("erin", classification: "Restricted");

            var result9 = guard9.Evaluate(chunks9, user9);
            foreach (var approved in result9.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result9.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("10. (approved) A user with the required role sees the salary chunk.");
            // API: RagGuard, DocumentChunk, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk that requires the payroll role for a user who holds that role.
            // It is approved because the user holds a role the chunk requires.

            var guard10 = new RagGuard();
            var chunks10 = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { RequiredRoles = new List<string> { "payroll" } }
            };
            var user10 = DemoOnly.GetUser("carol", role: "payroll");

            var result10 = guard10.Evaluate(chunks10, user10);
            foreach (var approved in result10.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result10.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("11. (approved) A chunk lists two roles, and a user with only one of them still sees it.");
            // API: RagGuard, DocumentChunk, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk that lists the roles payroll and finance for a finance user.
            // It is approved because the user needs to hold only one of the listed roles.

            var guard11 = new RagGuard();
            var chunks11 = new[]
            {
                new DocumentChunk("c1", "bonus-plan.pdf", "Bonus plan.") { RequiredRoles = new List<string> { "payroll", "finance" } }
            };
            var user11 = DemoOnly.GetUser("dave", role: "finance");

            var result11 = guard11.Evaluate(chunks11, user11);
            foreach (var approved in result11.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result11.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("12. (approved) Tenant and classification both match.");
            // API: RagGuard, DocumentChunk, DocumentChunk.TenantId, DocumentChunk.Classification, DataClassification.Internal, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a tenant and a classification for a user who matches both.
            // It is approved because the tenants match and the classification is within the limit.

            var guard12 = new RagGuard();
            var chunks12 = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme", Classification = DataClassification.Internal }
            };
            var user12 = DemoOnly.GetUser("alice", tenant: "acme", classification: "Internal");

            var result12 = guard12.Evaluate(chunks12, user12);
            foreach (var approved in result12.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result12.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("13. (blocked) No user is given, but BlockChunksWithoutTenant is on, so a chunk with no tenant is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DocumentChunk.TenantId, RagGuardOptions.BlockChunksWithoutTenant, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates two chunks with BlockChunksWithoutTenant on and no user.
            // The chunk without a tenant is blocked, and the chunk with a tenant is approved.

            var tenantGuard13 = new RagGuard(new RagGuardOptions { BlockChunksWithoutTenant = true });
            var chunks13 = new[]
            {
                new DocumentChunk("c1", "company-news.pdf", "Company news."),
                new DocumentChunk("c2", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" }
            };

            var result13 = tenantGuard13.Evaluate(chunks13);
            foreach (var approved in result13.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result13.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("14. (blocked) An Internal chunk is blocked for a user with no classification limit.");
            // API: RagGuard, DocumentChunk, DocumentChunk.Classification, DataClassification.Internal, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates an Internal chunk for a user who has no classification claim.
            // It is blocked because the default limit is Public, which is below Internal.

            var guard14 = new RagGuard();
            var chunks14 = new[]
            {
                new DocumentChunk("c1", "expenses-policy.pdf", "Expense rules.") { Classification = DataClassification.Internal }
            };
            var user14 = DemoOnly.GetUser("alice");

            var result14 = guard14.Evaluate(chunks14, user14);
            foreach (var approved in result14.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result14.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("15. (blocked) A Company B user is blocked from the Company A chunk but sees the Company B chunk.");
            // API: RagGuard, DocumentChunk, DocumentChunk.TenantId, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk of tenant acme and a chunk of tenant globex for a globex user.
            // The acme chunk is blocked because its tenant differs, and the globex chunk is
            // approved.

            var guard15 = new RagGuard();
            var chunks15 = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" },
                new DocumentChunk("c2", "globex-handbook.pdf", "Globex holiday policy.") { TenantId = "globex" }
            };
            var user15 = DemoOnly.GetUser("zoe", tenant: "globex");

            var result15 = guard15.Evaluate(chunks15, user15);
            foreach (var approved in result15.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result15.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("16. (blocked) A user without the required role is blocked from the salary chunk.");
            // API: RagGuard, DocumentChunk, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk that requires the payroll role for a user who has the sales role.
            // It is blocked because the user holds none of the roles the chunk requires.

            var guard16 = new RagGuard();
            var chunks16 = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { RequiredRoles = new List<string> { "payroll" } }
            };
            var user16 = DemoOnly.GetUser("alice", role: "sales");

            var result16 = guard16.Evaluate(chunks16, user16);
            foreach (var approved in result16.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result16.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("17. (blocked) A chunk lists two roles, and the user has neither.");
            // API: RagGuard, DocumentChunk, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk that lists payroll and finance for a user who has the sales role.
            // It is blocked because the user holds none of the roles the chunk requires.

            var guard17 = new RagGuard();
            var chunks17 = new[]
            {
                new DocumentChunk("c1", "bonus-plan.pdf", "Bonus plan.") { RequiredRoles = new List<string> { "payroll", "finance" } }
            };
            var user17 = DemoOnly.GetUser("alice", role: "sales");

            var result17 = guard17.Evaluate(chunks17, user17);
            foreach (var approved in result17.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result17.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("18. (blocked) A user with no tenant is blocked from a Company A chunk.");
            // API: RagGuard, DocumentChunk, DocumentChunk.TenantId, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk of tenant acme for a user who has no tenant.
            // It is blocked because the user does not belong to tenant acme.

            var guard18 = new RagGuard();
            var chunks18 = new[]
            {
                new DocumentChunk("c1", "acme-handbook.pdf", "Acme holiday policy.") { TenantId = "acme" }
            };
            var user18 = DemoOnly.GetUser("alice");

            var result18 = guard18.Evaluate(chunks18, user18);
            foreach (var approved in result18.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result18.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("19. (blocked) An Internal user is blocked from a Confidential chunk.");
            // API: RagGuard, DocumentChunk, DocumentChunk.Classification, DataClassification.Confidential, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a Confidential chunk for a user whose classification limit is Internal.
            // It is blocked because the chunk classification is above the user's limit.

            var guard19 = new RagGuard();
            var chunks19 = new[]
            {
                new DocumentChunk("c1", "team-review.pdf", "Team review notes.") { Classification = DataClassification.Confidential }
            };
            var user19 = DemoOnly.GetUser("alice", classification: "Internal");

            var result19 = guard19.Evaluate(chunks19, user19);
            foreach (var approved in result19.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result19.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("20. (blocked) The role matches but the tenant is wrong.");
            // API: RagGuard, DocumentChunk, DocumentChunk.TenantId, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates an acme chunk that requires payroll for a payroll user of tenant globex.
            // It is blocked because the tenant differs, even though the user holds the role.

            var guard20 = new RagGuard();
            var chunks20 = new[]
            {
                new DocumentChunk("c1", "acme-salary-bands.pdf", "Acme salary bands.") { TenantId = "acme", RequiredRoles = new List<string> { "payroll" } }
            };
            var user20 = DemoOnly.GetUser("zoe", tenant: "globex", role: "payroll");

            var result20 = guard20.Evaluate(chunks20, user20);
            foreach (var approved in result20.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result20.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("21. (blocked) The tenant matches but the role is missing.");
            // API: RagGuard, DocumentChunk, DocumentChunk.TenantId, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates an acme chunk that requires payroll for an acme user with the sales role.
            // It is blocked because the role is missing, even though the tenant matches.

            var guard21 = new RagGuard();
            var chunks21 = new[]
            {
                new DocumentChunk("c1", "acme-salary-bands.pdf", "Acme salary bands.") { TenantId = "acme", RequiredRoles = new List<string> { "payroll" } }
            };
            var user21 = DemoOnly.GetUser("alice", tenant: "acme", role: "sales");

            var result21 = guard21.Evaluate(chunks21, user21);
            foreach (var approved in result21.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result21.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("22. (blocked) The role matches but the classification is too high.");
            // API: RagGuard, DocumentChunk, DocumentChunk.Classification, DataClassification.Confidential, DocumentChunk.RequiredRoles, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a Confidential payroll chunk for a payroll user limited to Internal.
            // It is blocked because the classification is too high, even though the role matches.

            var guard22 = new RagGuard();
            var chunks22 = new[]
            {
                new DocumentChunk("c1", "salary-bands.pdf", "Salary bands.") { Classification = DataClassification.Confidential, RequiredRoles = new List<string> { "payroll" } }
            };
            var user22 = DemoOnly.GetUser("carol", role: "payroll", classification: "Internal");

            var result22 = guard22.Evaluate(chunks22, user22);
            foreach (var approved in result22.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result22.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("23. (blocked) BlockChunksWithoutTenant is on, so a chunk with no tenant is blocked for a user too.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.BlockChunksWithoutTenant, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with no tenant for an acme user with BlockChunksWithoutTenant on.
            // It is blocked because a chunk with no tenant is blocked when that option is on.

            var tenantGuard23 = new RagGuard(new RagGuardOptions { BlockChunksWithoutTenant = true });
            var chunks23 = new[]
            {
                new DocumentChunk("c1", "company-news.pdf", "Company news.")
            };
            var user23 = DemoOnly.GetUser("alice", tenant: "acme");

            var result23 = tenantGuard23.Evaluate(chunks23, user23);
            foreach (var approved in result23.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result23.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();
        }
    }
}
