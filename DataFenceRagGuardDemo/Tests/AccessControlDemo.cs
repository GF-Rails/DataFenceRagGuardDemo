// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class AccessControlDemo
    {
        // Demo only, not part of the components.
        // Access rules compare the chunk metadata with the signed-in user: tenant, roles and classification.
        public static void StartDemo()
        {
            var guard = new RagGuard();

            Console.WriteLine("1. A chunk of another tenant is blocked (ACC001).");
            var other = DemoSupport.Chunk("c1", "https://wiki/a", "Contract terms.", tenant: "globex");
            DemoSupport.Print(guard.Evaluate(new[] { other }, DemoSupport.Caller("alice", "acme")));

            Console.WriteLine("2. A chunk that needs the HR role is blocked for alice and allowed for hannah (ACC002).\n");
            var hrOnly = DemoSupport.Chunk("c2", "https://wiki/hr", "Salary bands.") with { RequiredRoles = new[] { "HR" } };
            DemoSupport.Print(guard.Evaluate(new[] { hrOnly }, DemoSupport.Caller("alice", "acme")));
            DemoSupport.Print(guard.Evaluate(new[] { hrOnly }, DemoSupport.Caller("hannah", "acme", role: "HR")));

            Console.WriteLine("3. A Confidential chunk is blocked for a user with the default ceiling (Internal) (ACC003).\n");
            var secret = DemoSupport.Chunk("c3", "https://wiki/board", "Board minutes.", classification: DataClassification.Confidential);
            DemoSupport.Print(guard.Evaluate(new[] { secret }, DemoSupport.Caller("alice", "acme")));
            Console.WriteLine("   Same chunk, user whose classification claim is Confidential:");
            DemoSupport.Print(guard.Evaluate(new[] { secret }, DemoSupport.Caller("carol", "acme", classification: "Confidential")));

            Console.WriteLine("4. A chunk without tenant or classification is blocked instead of guessed (ACC004).\n");
            var unlabeled = new DocumentChunk("c4", "https://wiki/misc", "No labels were stored for this chunk.");
            DemoSupport.Print(guard.Evaluate(new[] { unlabeled }, DemoSupport.Caller("alice", "acme")));
            Console.WriteLine();
        }
    }
}
