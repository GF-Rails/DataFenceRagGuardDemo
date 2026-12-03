// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class SourceAndFreshnessDemo
    {
        // Demo only, not part of the components.
        // Source rules drop chunks from places you do not trust, chunks that are out of date, and weak matches.
        public static async Task StartDemo()
        {
            var options = new RagGuardOptions { MinimumRelevanceScore = 0.5 };
            options.AllowedSourcePrefixes.Add("https://wiki/");
            var guard = new RagGuard(options);
            var user = DemoSupport.Caller("alice", "acme");

            Console.WriteLine("1. Only sources that start with https://wiki/ are allowed (SRC001).");
            DemoSupport.Print(await guard.EvaluateAsync(new[]
            {
                DemoSupport.Chunk("c1", "https://wiki/policy", "Approved source."),
                DemoSupport.Chunk("c2", "https://forum.example/post", "Unknown source.")
            }, user));

            Console.WriteLine("\n2. A chunk below the minimum relevance of 0.5 is dropped (SRC002).");
            var weak = DemoSupport.Chunk("c3", "https://wiki/weak", "Barely related text.") with { RelevanceScore = 0.2 };
            DemoSupport.Print(await guard.EvaluateAsync(new[] { weak }, user));

            Console.WriteLine("\n3. A chunk whose expiry date has passed is dropped (SRC003).");
            var old = DemoSupport.Chunk("c4", "https://wiki/old", "Last year's price list.") with { ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1) };
            DemoSupport.Print(await guard.EvaluateAsync(new[] { old }, user));
            Console.WriteLine();
        }
    }
}
