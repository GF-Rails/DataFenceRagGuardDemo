// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class RedactionDemo
    {
        // Demo only, not part of the components.
        // Sensitive data is removed from the text before it reaches the prompt. The original text is never kept.
        public static async Task StartDemo()
        {
            var user = DemoSupport.Caller("alice", "acme");
            var chunk = DemoSupport.Chunk("c1", "https://wiki/customer",
                "Contact jane.doe@example.com or (555) 123-4567. SSN 123-45-6789. Card 4111 1111 1111 1111. Key AKIAIOSFODNN7EXAMPLE.");

            Console.WriteLine("1. TokenReplace (the default) replaces each value with a token.");
            DemoSupport.Print(await new RagGuard().EvaluateAsync(new[] { chunk }, user));

            Console.WriteLine("\n2. PartialMask keeps the last four characters. Keys and passwords are never partly shown.");
            var mask = new RagGuard(new RagGuardOptions { PiiRedactionMode = RedactionMode.PartialMask });
            DemoSupport.Print(await mask.EvaluateAsync(new[] { chunk }, user));

            Console.WriteLine("\n3. SuppressChunk removes the whole chunk instead.");
            var suppress = new RagGuard(new RagGuardOptions { PiiRedactionMode = RedactionMode.SuppressChunk });
            DemoSupport.Print(await suppress.EvaluateAsync(new[] { chunk }, user));

            Console.WriteLine("\n4. A rule can be turned off. Here emails are allowed through (SEN003 disabled).");
            var options = new RagGuardOptions();
            options.DisableRule(RuleCodes.Email);
            DemoSupport.Print(await new RagGuard(options).EvaluateAsync(new[] { chunk }, user));
            Console.WriteLine();
        }
    }
}
