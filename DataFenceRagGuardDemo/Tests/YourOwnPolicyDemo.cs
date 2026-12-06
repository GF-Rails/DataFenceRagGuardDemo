// DataFenceComponents Copyright (c) 2026 All rights reserved.
using System.Security.Claims;
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class YourOwnPolicyDemo
    {
        // All of your own checks here are quick, so they implement the synchronous method and Evaluate runs them.
        // A check that has to wait for a database or a service implements the asynchronous method instead
        // and is run by EvaluateAsync (see AsyncDemo).
        public static void StartDemo()
        {
            DocumentChunk[] retrievedChunks;
            ClaimsPrincipal user;
            RagEvaluationResult result;
            RagGuard guard;

            Console.WriteLine("1. (approved) Your own policy (ACC005). A chunk owned by an active user passes.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "active-user-notes.pdf", "Notes from an active user.") { OwnerId = "active-user" }
            };
            guard = new RagGuard(new RagGuardOptions(), policies: new List<IChunkPolicy> { new YourSuspendedOwnerPolicy() });
            user = DemoOnly.GetUser("alice", "acme");
            result = guard.Evaluate(retrievedChunks, user);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("2. (approved) Your own inspector (CUSTOM001). A chunk without the word CONFIDENTIAL passes.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "handbook.pdf", "Office opening hours.")
            };
            guard = new RagGuard(new RagGuardOptions(), inspectors: new List<IChunkInspector> { new YourConfidentialInspector() });
            user = DemoOnly.GetUser("alice", "acme");
            result = guard.Evaluate(retrievedChunks, user);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("3. (approved) Your own policy that reads the user (ACC005). Alice may see a chunk she owns.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "alice-notes.pdf", "Alice's own notes.") { OwnerId = "alice" }
            };
            guard = new RagGuard(new RagGuardOptions(), policies: new List<IChunkPolicy> { new YourOwnerOrAdminPolicy() });
            user = DemoOnly.GetUser("alice", "acme");
            result = guard.Evaluate(retrievedChunks, user);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("4. (approved) Your own inspector (CUSTOM002). The finding does not block, so the chunk passes and the finding is reported.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "team-update.pdf", "INTERNAL: team update.")
            };
            guard = new RagGuard(new RagGuardOptions(), inspectors: new List<IChunkInspector> { new YourInternalNoteInspector() });
            user = DemoOnly.GetUser("alice", "acme");
            result = guard.Evaluate(retrievedChunks, user);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            foreach (var finding in result.Findings)
                Console.WriteLine($"   Finding: {finding.ChunkId}: {finding.RuleId} ({finding.Outcome})");
            Console.WriteLine();

            Console.WriteLine("5. (blocked) Your own policy (ACC005). A chunk owned by a suspended user is blocked.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "suspended-user-notes.pdf", "Notes from a suspended user.") { OwnerId = "suspended-user" }
            };
            guard = new RagGuard(new RagGuardOptions(), policies: new List<IChunkPolicy> { new YourSuspendedOwnerPolicy() });
            user = DemoOnly.GetUser("alice", "acme");
            result = guard.Evaluate(retrievedChunks, user);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("6. (blocked) Your own inspector (CUSTOM001). A chunk that contains the word CONFIDENTIAL is blocked.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "merger-plans.pdf", "CONFIDENTIAL: merger plans.")
            };
            guard = new RagGuard(new RagGuardOptions(), inspectors: new List<IChunkInspector> { new YourConfidentialInspector() });
            user = DemoOnly.GetUser("alice", "acme");
            result = guard.Evaluate(retrievedChunks, user);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("7. (blocked) Your own policy that reads the user (ACC005). Alice is not the owner and is not an admin.");
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "bob-notes.pdf", "Bob's own notes.") { OwnerId = "bob" }
            };
            guard = new RagGuard(new RagGuardOptions(), policies: new List<IChunkPolicy> { new YourOwnerOrAdminPolicy() });
            user = DemoOnly.GetUser("alice", "acme");
            result = guard.Evaluate(retrievedChunks, user);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();
        }
    }
    // Demo only, not part of the components
    // Your own access rule. Here a chunk owned by a suspended user is denied.
    public class YourSuspendedOwnerPolicy : IChunkPolicy
    {
        public PolicyDecision Evaluate(DocumentChunk chunk, ClaimsPrincipal user)
        {
            if (chunk.OwnerId == "suspended-user")
                return PolicyDecision.Deny("The owner is suspended.");
            return PolicyDecision.Allow;
        }
    }
    // Demo only, not part of the components
    // Your own access rule that reads the user. Only the owner of a chunk or an admin may see it.
    public class YourOwnerOrAdminPolicy : IChunkPolicy
    {
        public PolicyDecision Evaluate(DocumentChunk chunk, ClaimsPrincipal user)
        {
            if (user.Identity?.Name == chunk.OwnerId || user.IsInRole("admin"))
                return PolicyDecision.Allow;
            return PolicyDecision.Deny("Only the owner or an admin may see this chunk.");
        }
    }
    // Demo only, not part of the components
    // Your own text check. Here any chunk that contains the word CONFIDENTIAL is reported as a finding that blocks the chunk.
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
    // Demo only, not part of the components
    // Your own text check. Here any chunk that contains the word INTERNAL is reported, but the chunk is not blocked.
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
