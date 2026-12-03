// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class AsyncDemo
    {
        // Demo only, not part of the components.
        // WHEN TO USE THIS: in a web server that handles many requests at the same time.
        // Evaluate is enough when you use no audit log, policy or inspector. EvaluateAsync is required when you register
        // one of them (Evaluate throws InvalidOperationException then). The thread is free to serve other requests while
        // your own policies, inspectors or audit log wait (for example for a database). Put "await" in front of it, and
        // pass the request's CancellationToken so an abandoned request stops the work.
        public static async Task StartDemo()
        {
            var guard = new RagGuard();
            var user = DemoSupport.Caller("alice", "acme");
            var chunks = new[] { DemoSupport.Chunk("c1", "https://wiki/a", "Plain text.") };

            Console.WriteLine("1. A normal request (using await guard.EvaluateAsync).");
            var result = await guard.EvaluateAsync(chunks, user);
            Console.WriteLine($"   approved: {result.ApprovedChunks.Count}\n");

            Console.WriteLine("2. A request that was cancelled before it started throws OperationCanceledException.");
            using var cts = new CancellationTokenSource();
            cts.Cancel();
            try { await guard.EvaluateAsync(chunks, user, cts.Token); Console.WriteLine("   not cancelled"); }
            catch (OperationCanceledException) { Console.WriteLine("   cancelled, no chunk was released\n"); }
        }
    }
}
