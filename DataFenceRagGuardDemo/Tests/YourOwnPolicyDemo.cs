// DataFenceComponents Copyright (c) 2026 All rights reserved.
using System.Security.Claims;
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class YourOwnPolicyDemo
    {
        // All of your own checks here are quick, so they implement the synchronous method and
        // Evaluate runs them. A check that has to wait for a database or a service implements the
        // asynchronous method instead and is run by EvaluateAsync (see AsyncDemo). A policy that
        // denies a chunk reports ACC005, and an inspector reports its own rule code, CUSTOM001.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) Your own policy (ACC005). A chunk owned by an active user passes.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, IChunkPolicy, PolicyDecision, Evaluate, DataFenceUser.Create, DocumentChunk.OwnerId, IChunkPolicy.Evaluate, PolicyDecision.Deny, PolicyDecision.Allow, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk owned by an active user with your own policy.
            // It is approved because the policy denies only a suspended owner.

            var chunks1 = new[]
            {
                new DocumentChunk("c1", "active-user-notes.pdf", "Notes from an active user.") { OwnerId = "active-user" }
            };
            var guard1 = new RagGuard(new RagGuardOptions(), policies: new List<IChunkPolicy> { new YourSuspendedOwnerPolicy() });
            var user1 = DataFenceUser.Create("alice", tenantId: "acme");

            var result1 = guard1.Evaluate(chunks1, user1);
            foreach (var approved in result1.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result1.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("2. (approved) Your own inspector (CUSTOM001). A chunk without the word CONFIDENTIAL passes.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, IChunkInspector, RagFinding, Evaluate, DataFenceUser.Create, DocumentChunk.ChunkId, DocumentChunk.Content, IChunkInspector.Inspect, RuleSeverity.High, ChunkOutcome.Blocked, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk without the word CONFIDENTIAL with your own inspector.
            // It is approved because the inspector finds nothing.

            var chunks2 = new[]
            {
                new DocumentChunk("c1", "handbook.pdf", "Office opening hours.")
            };
            var guard2 = new RagGuard(new RagGuardOptions(), inspectors: new List<IChunkInspector> { new YourConfidentialInspector() });
            var user2 = DataFenceUser.Create("alice", tenantId: "acme");

            var result2 = guard2.Evaluate(chunks2, user2);
            foreach (var approved in result2.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result2.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("3. (approved) Your own policy that reads the user (ACC005). Alice may see a chunk she owns.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, IChunkPolicy, PolicyDecision, Evaluate, DataFenceUser.Create, DocumentChunk.OwnerId, IChunkPolicy.Evaluate, PolicyDecision.Allow, PolicyDecision.Deny, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk owned by Alice with a policy that reads the user.
            // It is approved because Alice is the owner of the chunk.

            var chunks3 = new[]
            {
                new DocumentChunk("c1", "alice-notes.pdf", "Alice's own notes.") { OwnerId = "alice" }
            };
            var guard3 = new RagGuard(new RagGuardOptions(), policies: new List<IChunkPolicy> { new YourOwnerOrAdminPolicy() });
            var user3 = DataFenceUser.Create("alice", tenantId: "acme");

            var result3 = guard3.Evaluate(chunks3, user3);
            foreach (var approved in result3.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result3.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("4. (approved) Your own inspector (CUSTOM002). The finding does not block, so the chunk passes and the finding is reported.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, IChunkInspector, RagFinding, Evaluate, DataFenceUser.Create, DocumentChunk.ChunkId, DocumentChunk.Content, IChunkInspector.Inspect, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, RagEvaluationResult.Findings, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason, RagFinding.ChunkId, RagFinding.RuleId, RagFinding.Outcome, RuleSeverity.Low, ChunkOutcome.Allowed
            // Evaluates a chunk with the word INTERNAL with an inspector whose finding does not
            // block.
            // It is approved and the finding is reported, because the finding outcome is Allowed.

            var chunks4 = new[]
            {
                new DocumentChunk("c1", "team-update.pdf", "INTERNAL: team update.")
            };
            var guard4 = new RagGuard(new RagGuardOptions(), inspectors: new List<IChunkInspector> { new YourInternalNoteInspector() });
            var user4 = DataFenceUser.Create("alice", tenantId: "acme");

            var result4 = guard4.Evaluate(chunks4, user4);
            foreach (var approved in result4.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result4.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            foreach (var finding in result4.Findings)
                Console.WriteLine($"   Finding: {finding.ChunkId}: {finding.RuleId} ({finding.Outcome})");
            Console.WriteLine();

            Console.WriteLine("5. (blocked) Your own policy (ACC005). A chunk owned by a suspended user is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, IChunkPolicy, PolicyDecision, Evaluate, DataFenceUser.Create, DocumentChunk.OwnerId, IChunkPolicy.Evaluate, PolicyDecision.Deny, PolicyDecision.Allow, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk owned by a suspended user with your own policy.
            // It is blocked because the policy denies it, which reports ACC005.

            var chunks5 = new[]
            {
                new DocumentChunk("c1", "suspended-user-notes.pdf", "Notes from a suspended user.") { OwnerId = "suspended-user" }
            };
            var guard5 = new RagGuard(new RagGuardOptions(), policies: new List<IChunkPolicy> { new YourSuspendedOwnerPolicy() });
            var user5 = DataFenceUser.Create("alice", tenantId: "acme");

            var result5 = guard5.Evaluate(chunks5, user5);
            foreach (var approved in result5.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result5.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("6. (blocked) Your own inspector (CUSTOM001). A chunk that contains the word CONFIDENTIAL is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, IChunkInspector, RagFinding, Evaluate, DataFenceUser.Create, DocumentChunk.ChunkId, DocumentChunk.Content, IChunkInspector.Inspect, RuleSeverity.High, ChunkOutcome.Blocked, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with the word CONFIDENTIAL with your own inspector.
            // It is blocked because the inspector reports a finding that blocks, rule CUSTOM001.

            var chunks6 = new[]
            {
                new DocumentChunk("c1", "merger-plans.pdf", "CONFIDENTIAL: merger plans.")
            };
            var guard6 = new RagGuard(new RagGuardOptions(), inspectors: new List<IChunkInspector> { new YourConfidentialInspector() });
            var user6 = DataFenceUser.Create("alice", tenantId: "acme");

            var result6 = guard6.Evaluate(chunks6, user6);
            foreach (var approved in result6.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result6.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("7. (blocked) Your own policy that reads the user (ACC005). Alice is not the owner and is not an admin.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, DataFenceUser, IChunkPolicy, PolicyDecision, Evaluate, DataFenceUser.Create, DocumentChunk.OwnerId, IChunkPolicy.Evaluate, PolicyDecision.Allow, PolicyDecision.Deny, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk owned by Bob with a policy that reads the user, for the user Alice.
            // It is blocked because Alice is neither the owner nor an admin, which reports ACC005.

            var chunks7 = new[]
            {
                new DocumentChunk("c1", "bob-notes.pdf", "Bob's own notes.") { OwnerId = "bob" }
            };
            var guard7 = new RagGuard(new RagGuardOptions(), policies: new List<IChunkPolicy> { new YourOwnerOrAdminPolicy() });
            var user7 = DataFenceUser.Create("alice", tenantId: "acme");

            var result7 = guard7.Evaluate(chunks7, user7);
            foreach (var approved in result7.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result7.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();
        }
    }
    public class YourSuspendedOwnerPolicy : IChunkPolicy
    {
        public PolicyDecision Evaluate(DocumentChunk chunk, ClaimsPrincipal user)
        {
            if (chunk.OwnerId == "suspended-user")
                return PolicyDecision.Deny("The owner is suspended.");
            return PolicyDecision.Allow;
        }
    }
    public class YourOwnerOrAdminPolicy : IChunkPolicy
    {
        public PolicyDecision Evaluate(DocumentChunk chunk, ClaimsPrincipal user)
        {
            if (user.Identity?.Name == chunk.OwnerId || user.IsInRole("admin"))
                return PolicyDecision.Allow;
            return PolicyDecision.Deny("Only the owner or an admin may see this chunk.");
        }
    }
    public class YourConfidentialInspector : IChunkInspector
    {
        public IReadOnlyList<RagFinding> Inspect(DocumentChunk chunk)
        {
            var findings = new List<RagFinding>();
            if (chunk.Content.Contains("CONFIDENTIAL"))
            {
                var finding = new RagFinding(chunk.ChunkId, "CUSTOM001", RuleSeverity.High, ChunkOutcome.Blocked);
                findings.Add(finding);
            }
            return findings;
        }
    }
    public class YourInternalNoteInspector : IChunkInspector
    {
        public IReadOnlyList<RagFinding> Inspect(DocumentChunk chunk)
        {
            var findings = new List<RagFinding>();
            if (chunk.Content.Contains("INTERNAL"))
            {
                var finding = new RagFinding(chunk.ChunkId, "CUSTOM002", RuleSeverity.Low, ChunkOutcome.Allowed);
                findings.Add(finding);
            }
            return findings;
        }
    }
}
