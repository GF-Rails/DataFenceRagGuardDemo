// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class SourceAndFreshnessDemo
    {
        public static void StartDemo()
        {
            RagGuardOptions options;
            RagGuard guard;
            DocumentChunk[] retrievedChunks;
            RagEvaluationResult result;

            Console.WriteLine("1. (approved) A normal chunk passes. No source, score or expiry rules are set.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("2. (approved) Several normal chunks pass together.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days."),
                new DocumentChunk("c2", "shipping-faq.pdf", "Shipping takes 3 to 5 days."),
                new DocumentChunk("c3", "opening-hours.pdf", "We open at 9.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("3. (approved) Only the policies folder is allowed, and the chunk comes from it.");
            options = new RagGuardOptions();
            options.AllowedSourcePrefixes.Add("policies/");

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "policies/returns-policy.pdf", "Items can be returned within 30 days.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("4. (approved) Two folders are allowed, and either one passes.");
            options = new RagGuardOptions();
            options.AllowedSourcePrefixes.Add("policies/");
            options.AllowedSourcePrefixes.Add("manuals/");

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "policies/returns-policy.pdf", "Items can be returned within 30 days."),
                new DocumentChunk("c2", "manuals/setup-guide.pdf", "Plug in the device and press start.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("5. (approved) Upper or lower case in the source name does not matter.");
            options = new RagGuardOptions();
            options.AllowedSourcePrefixes.Add("policies/");

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "POLICIES/Returns-Policy.pdf", "Items can be returned within 30 days.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("6. (approved) No minimum score is set, so even a low relevance score passes.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "misc-notes.pdf", "Barely related text.", 0.1)
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("7. (approved) The relevance score is above the minimum.");
            options = new RagGuardOptions();
            options.MinimumRelevanceScore = 0.5;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days.", 0.9)
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("8. (approved) The relevance score is exactly the minimum.");
            options = new RagGuardOptions();
            options.MinimumRelevanceScore = 0.5;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days.", 0.5)
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("9. (approved) The trust score is above the minimum.");
            options = new RagGuardOptions();
            options.MinimumTrustScore = 0.7;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days.") { TrustScore = 0.9 }
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("10. (approved) The chunk has not expired yet.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "price-list.pdf", "Prices are valid this quarter.") { ExpiresAt = DateTimeOffset.UtcNow.AddDays(30) }
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("11. (approved) A chunk with no expiry date never expires.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "price-list.pdf", "Prices are valid this quarter.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("12. (approved) Source, relevance, trust and expiry all pass together.");
            options = new RagGuardOptions();
            options.AllowedSourcePrefixes.Add("policies/");
            options.MinimumRelevanceScore = 0.5;
            options.MinimumTrustScore = 0.7;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "policies/returns-policy.pdf", "Items can be returned within 30 days.", 0.9) { TrustScore = 0.9, ExpiresAt = DateTimeOffset.UtcNow.AddDays(30) }
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("13. (blocked) A chunk from outside the allowed folder is blocked.");
            options = new RagGuardOptions();
            options.AllowedSourcePrefixes.Add("policies/");

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "downloads/unverified-advice.pdf", "Unverified advice.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("14. (blocked) The allowed chunk is approved and the other chunk is blocked.");
            options = new RagGuardOptions();
            options.AllowedSourcePrefixes.Add("policies/");

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "policies/returns-policy.pdf", "Items can be returned within 30 days."),
                new DocumentChunk("c2", "downloads/unverified-advice.pdf", "Unverified advice.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("15. (blocked) A low relevance score is blocked.");
            options = new RagGuardOptions();
            options.MinimumRelevanceScore = 0.5;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "misc-notes.pdf", "Barely related text.", 0.1)
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("16. (blocked) A relevance score just below the minimum is blocked.");
            options = new RagGuardOptions();
            options.MinimumRelevanceScore = 0.5;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "misc-notes.pdf", "Barely related text.", 0.49)
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("17. (blocked) A trust score below the minimum is blocked.");
            options = new RagGuardOptions();
            options.MinimumTrustScore = 0.7;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "forum-post.html", "A tip from a forum.") { TrustScore = 0.3 }
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("18. (blocked) A chunk with no trust score is blocked when a minimum trust score is set.");
            options = new RagGuardOptions();
            options.MinimumTrustScore = 0.7;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "forum-post.html", "A tip from a forum.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("19. (blocked) An expired chunk is blocked.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "price-list-last-year.pdf", "Last year price list.") { ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1) }
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("20. (blocked) The current chunk is approved and the expired chunk is blocked.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "price-list.pdf", "Prices are valid this quarter.") { ExpiresAt = DateTimeOffset.UtcNow.AddDays(30) },
                new DocumentChunk("c2", "price-list-last-year.pdf", "Last year price list.") { ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1) }
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("21. (blocked) Wrong source and low relevance: both reasons are shown.");
            options = new RagGuardOptions();
            options.AllowedSourcePrefixes.Add("policies/");
            options.MinimumRelevanceScore = 0.5;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "downloads/unverified-advice.pdf", "Unverified advice.", 0.1)
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("22. (blocked) Low trust and expired: both reasons are shown.");
            options = new RagGuardOptions();
            options.MinimumTrustScore = 0.7;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "forum-post.html", "A tip from a forum.") { TrustScore = 0.3, ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1) }
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("23. (blocked) A chunk with a blank source is blocked when allowed sources are set.");
            options = new RagGuardOptions();
            options.AllowedSourcePrefixes.Add("policies/");

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "", "Text with no source.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("24. (blocked) Every chunk fails a check, so every chunk is blocked.");
            options = new RagGuardOptions();
            options.AllowedSourcePrefixes.Add("policies/");
            options.MinimumRelevanceScore = 0.5;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "downloads/unverified-advice.pdf", "Unverified advice."),
                new DocumentChunk("c2", "policies/misc-notes.pdf", "Barely related text.", 0.1),
                new DocumentChunk("c3", "policies/old-prices.pdf", "Old prices.", 0.9) { ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1) }
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();
        }
    }
}
