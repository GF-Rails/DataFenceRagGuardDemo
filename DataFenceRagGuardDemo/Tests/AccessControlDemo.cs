// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class AccessControlDemo
    {
        // Demo only, not part of the components.
        // Access rules compare the chunk metadata with the signed-in user: tenant, roles and classification.
        public static async Task StartDemo()
        {
            var guard = new RagGuard();

            Console.WriteLine("1. A chunk of another tenant is blocked (ACC001).");
            var other = DemoSupport.Chunk("c1", "https://wiki/a", "Contract terms.", tenant: "globex");
            DemoSupport.Print(await guard.EvaluateAsync(new[] { other }, DemoSupport.Caller("alice", "acme")));

            Console.WriteLine("\n2. A chunk that needs the HR role is blocked for alice and allowed for hannah (ACC002).");
            var hrOnly = DemoSupport.Chunk("c2", "https://wiki/hr", "Salary bands.") with { RequiredRoles = new[] { "HR" } };
            DemoSupport.Print(await guard.EvaluateAsync(new[] { hrOnly }, DemoSupport.Caller("alice", "acme")));
            DemoSupport.Print(await guard.EvaluateAsync(new[] { hrOnly }, DemoSupport.Caller("hannah", "acme", role: "HR")));

            Console.WriteLine("\n3. A Confidential chunk is blocked for a user with the default ceiling (Internal) (ACC003).");
            var secret = DemoSupport.Chunk("c3", "https://wiki/board", "Board minutes.", classification: DataClassification.Confidential);
            DemoSupport.Print(await guard.EvaluateAsync(new[] { secret }, DemoSupport.Caller("alice", "acme")));
            Console.WriteLine("   Same chunk, user whose classification claim is Confidential:");
            DemoSupport.Print(await guard.EvaluateAsync(new[] { secret }, DemoSupport.Caller("carol", "acme", classification: "Confidential")));

            Console.WriteLine("\n4. A chunk without tenant or classification is blocked instead of guessed (ACC004).");
            var unlabeled = new DocumentChunk("c4", "https://wiki/misc", "No labels were stored for this chunk.");
            DemoSupport.Print(await guard.EvaluateAsync(new[] { unlabeled }, DemoSupport.Caller("alice", "acme")));
            Console.WriteLine();
        }
    }
}
