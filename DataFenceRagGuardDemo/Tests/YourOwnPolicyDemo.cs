// DataFenceComponents Copyright (c) 2026 All rights reserved.
using System.Security.Claims;
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class YourOwnPolicyDemo
    {
        // Demo only, not part of the components.
        // Write your own access rule with IChunkPolicy. It runs after the built-in access rules. A denial drops the
        // chunk with ACC005. You can also plug in IChunkInspector for your own semantic check on the sanitized text.
        public static async Task StartDemo()
        {
            var policies = new IChunkPolicy[] { new OwnerCanNotBeSuspended() };
            var guard = new RagGuard(new RagGuardOptions(), policies: policies);
            var user = DemoSupport.Caller("alice", "acme");

            Console.WriteLine("1. A chunk written by a suspended author is denied by the custom policy (ACC005).");
            var result = await guard.EvaluateAsync(new[]
            {
                DemoSupport.Chunk("c1", "https://wiki/a", "Written by bob.") with { OwnerId = "bob" },
                DemoSupport.Chunk("c2", "https://wiki/b", "Written by mallory.") with { OwnerId = "mallory" }
            }, user);
            DemoSupport.Print(result);

            Console.WriteLine("\n2. A custom inspector can block on your own check. Here it blocks the word 'confidential'.");
            var inspected = new RagGuard(new RagGuardOptions(), inspectors: new IChunkInspector[] { new WordInspector("confidential") });
            DemoSupport.Print(await inspected.EvaluateAsync(new[]
            {
                DemoSupport.Chunk("c3", "https://wiki/c", "This memo is confidential."),
                DemoSupport.Chunk("c4", "https://wiki/d", "This memo is public.")
            }, user));
            Console.WriteLine();
        }

        // Read as: "Deny every chunk whose owner is on the suspended list."
        private sealed class OwnerCanNotBeSuspended : IChunkPolicy
        {
            private static readonly HashSet<string> Suspended = new() { "mallory" };

            public ValueTask<PolicyDecision> EvaluateAsync(DocumentChunk chunk, ClaimsPrincipal user, CancellationToken cancellationToken) =>
                ValueTask.FromResult(chunk.OwnerId is not null && Suspended.Contains(chunk.OwnerId)
                    ? PolicyDecision.Deny("The owner is suspended.")
                    : PolicyDecision.Allow);
        }

        private sealed class WordInspector : IChunkInspector
        {
            private readonly string _word;
            public WordInspector(string word) { _word = word; }

            public ValueTask<IReadOnlyList<RagFinding>> InspectAsync(DocumentChunk chunk, CancellationToken cancellationToken)
            {
                IReadOnlyList<RagFinding> found = chunk.Content.Contains(_word, StringComparison.OrdinalIgnoreCase)
                    ? new[] { new RagFinding(chunk.ChunkId, "CUSTOM001", RuleSeverity.Medium, ChunkOutcome.Blocked) }
                    : Array.Empty<RagFinding>();
                return ValueTask.FromResult(found);
            }
        }
    }
}
