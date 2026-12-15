// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class SourceAndFreshnessDemo
    {
        // This demo shows how RagGuard checks where a chunk comes from and how fresh and trusted it
        // is. It can allow only certain source folders, require minimum scores, and block expired
        // chunks. Each check applies only when you set it, and a chunk can fail several checks.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) A normal chunk passes. No source, score or expiry rules are set.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a normal chunk with no source, score or expiry settings.
            // It is approved because no check is set.

            var guard1 = new RagGuard();
            var chunks1 = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days.")
            };

            var result1 = guard1.Evaluate(chunks1);
            foreach (var approved in result1.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result1.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("2. (approved) Several normal chunks pass together.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates three normal chunks with no settings.
            // All are approved because no check is set.

            var guard2 = new RagGuard();
            var chunks2 = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days."),
                new DocumentChunk("c2", "shipping-faq.pdf", "Shipping takes 3 to 5 days."),
                new DocumentChunk("c3", "opening-hours.pdf", "We open at 9.")
            };

            var result2 = guard2.Evaluate(chunks2);
            foreach (var approved in result2.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result2.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("3. (approved) Only the policies folder is allowed, and the chunk comes from it.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.AllowedSourcePrefixes, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk from the policies folder when only that folder is allowed.
            // It is approved because its source starts with the allowed prefix.

            var options3 = new RagGuardOptions();
            options3.AllowedSourcePrefixes.Add("policies/");

            var guard3 = new RagGuard(options3);
            var chunks3 = new[]
            {
                new DocumentChunk("c1", "policies/returns-policy.pdf", "Items can be returned within 30 days.")
            };

            var result3 = guard3.Evaluate(chunks3);
            foreach (var approved in result3.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result3.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("4. (approved) Two folders are allowed, and either one passes.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.AllowedSourcePrefixes, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates chunks from two folders when both are allowed.
            // Both are approved because each source starts with an allowed prefix.

            var options4 = new RagGuardOptions();
            options4.AllowedSourcePrefixes.Add("policies/");
            options4.AllowedSourcePrefixes.Add("manuals/");

            var guard4 = new RagGuard(options4);
            var chunks4 = new[]
            {
                new DocumentChunk("c1", "policies/returns-policy.pdf", "Items can be returned within 30 days."),
                new DocumentChunk("c2", "manuals/setup-guide.pdf", "Plug in the device and press start.")
            };

            var result4 = guard4.Evaluate(chunks4);
            foreach (var approved in result4.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result4.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("5. (approved) Upper or lower case in the source name does not matter.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.AllowedSourcePrefixes, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk whose source differs from the prefix only in letter case.
            // It is approved because the source check ignores letter case.

            var options5 = new RagGuardOptions();
            options5.AllowedSourcePrefixes.Add("policies/");

            var guard5 = new RagGuard(options5);
            var chunks5 = new[]
            {
                new DocumentChunk("c1", "POLICIES/Returns-Policy.pdf", "Items can be returned within 30 days.")
            };

            var result5 = guard5.Evaluate(chunks5);
            foreach (var approved in result5.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result5.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("6. (approved) No minimum score is set, so even a low relevance score passes.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a low relevance score when no minimum is set.
            // It is approved because there is no minimum.

            var guard6 = new RagGuard();
            var chunks6 = new[]
            {
                new DocumentChunk("c1", "misc-notes.pdf", "Barely related text.", 0.1)
            };

            var result6 = guard6.Evaluate(chunks6);
            foreach (var approved in result6.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result6.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("7. (approved) The relevance score is above the minimum.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.MinimumRelevanceScore, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk whose relevance score is above the minimum of 0.5.
            // It is approved because the score is high enough.

            var options7 = new RagGuardOptions();
            options7.MinimumRelevanceScore = 0.5;

            var guard7 = new RagGuard(options7);
            var chunks7 = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days.", 0.9)
            };

            var result7 = guard7.Evaluate(chunks7);
            foreach (var approved in result7.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result7.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("8. (approved) The relevance score is exactly the minimum.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.MinimumRelevanceScore, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk whose relevance score equals the minimum of 0.5.
            // It is approved because a score equal to the minimum passes.

            var options8 = new RagGuardOptions();
            options8.MinimumRelevanceScore = 0.5;

            var guard8 = new RagGuard(options8);
            var chunks8 = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days.", 0.5)
            };

            var result8 = guard8.Evaluate(chunks8);
            foreach (var approved in result8.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result8.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("9. (approved) The trust score is above the minimum.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.MinimumTrustScore, DocumentChunk.TrustScore, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk whose trust score is above the minimum of 0.7.
            // It is approved because the trust is high enough.

            var options9 = new RagGuardOptions();
            options9.MinimumTrustScore = 0.7;

            var guard9 = new RagGuard(options9);
            var chunks9 = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days.") { TrustScore = 0.9 }
            };

            var result9 = guard9.Evaluate(chunks9);
            foreach (var approved in result9.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result9.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("10. (approved) The chunk has not expired yet.");
            // API: RagGuard, DocumentChunk, DocumentChunk.ExpiresAt, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk whose expiry date is in the future.
            // It is approved because it has not expired.

            var guard10 = new RagGuard();
            var chunks10 = new[]
            {
                new DocumentChunk("c1", "price-list.pdf", "Prices are valid this quarter.") { ExpiresAt = DateTimeOffset.UtcNow.AddDays(30) }
            };

            var result10 = guard10.Evaluate(chunks10);
            foreach (var approved in result10.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result10.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("11. (approved) A chunk with no expiry date never expires.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk that has no expiry date.
            // It is approved because a chunk without an expiry date never expires.

            var guard11 = new RagGuard();
            var chunks11 = new[]
            {
                new DocumentChunk("c1", "price-list.pdf", "Prices are valid this quarter.")
            };

            var result11 = guard11.Evaluate(chunks11);
            foreach (var approved in result11.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result11.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("12. (approved) Source, relevance, trust and expiry all pass together.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.AllowedSourcePrefixes, RagGuardOptions.MinimumRelevanceScore, RagGuardOptions.MinimumTrustScore, DocumentChunk.TrustScore, DocumentChunk.ExpiresAt, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk that passes the source, relevance, trust and expiry checks.
            // It is approved because every check that is set passes.

            var options12 = new RagGuardOptions();
            options12.AllowedSourcePrefixes.Add("policies/");
            options12.MinimumRelevanceScore = 0.5;
            options12.MinimumTrustScore = 0.7;

            var guard12 = new RagGuard(options12);
            var chunks12 = new[]
            {
                new DocumentChunk("c1", "policies/returns-policy.pdf", "Items can be returned within 30 days.", 0.9) { TrustScore = 0.9, ExpiresAt = DateTimeOffset.UtcNow.AddDays(30) }
            };

            var result12 = guard12.Evaluate(chunks12);
            foreach (var approved in result12.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result12.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("13. (blocked) A chunk from outside the allowed folder is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.AllowedSourcePrefixes, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk from outside the allowed folder.
            // It is blocked because its source does not start with an allowed prefix.

            var options13 = new RagGuardOptions();
            options13.AllowedSourcePrefixes.Add("policies/");

            var guard13 = new RagGuard(options13);
            var chunks13 = new[]
            {
                new DocumentChunk("c1", "downloads/unverified-advice.pdf", "Unverified advice.")
            };

            var result13 = guard13.Evaluate(chunks13);
            foreach (var approved in result13.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result13.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("14. (blocked) The allowed chunk is approved and the other chunk is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.AllowedSourcePrefixes, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk from the allowed folder and one from outside it.
            // The first is approved and the second is blocked.

            var options14 = new RagGuardOptions();
            options14.AllowedSourcePrefixes.Add("policies/");

            var guard14 = new RagGuard(options14);
            var chunks14 = new[]
            {
                new DocumentChunk("c1", "policies/returns-policy.pdf", "Items can be returned within 30 days."),
                new DocumentChunk("c2", "downloads/unverified-advice.pdf", "Unverified advice.")
            };

            var result14 = guard14.Evaluate(chunks14);
            foreach (var approved in result14.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result14.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("15. (blocked) A low relevance score is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.MinimumRelevanceScore, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a low relevance score and a minimum of 0.5.
            // It is blocked because its score is below the minimum.

            var options15 = new RagGuardOptions();
            options15.MinimumRelevanceScore = 0.5;

            var guard15 = new RagGuard(options15);
            var chunks15 = new[]
            {
                new DocumentChunk("c1", "misc-notes.pdf", "Barely related text.", 0.1)
            };

            var result15 = guard15.Evaluate(chunks15);
            foreach (var approved in result15.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result15.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("16. (blocked) A relevance score just below the minimum is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.MinimumRelevanceScore, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a score of 0.49 and a minimum of 0.5.
            // It is blocked because the score is just below the minimum.

            var options16 = new RagGuardOptions();
            options16.MinimumRelevanceScore = 0.5;

            var guard16 = new RagGuard(options16);
            var chunks16 = new[]
            {
                new DocumentChunk("c1", "misc-notes.pdf", "Barely related text.", 0.49)
            };

            var result16 = guard16.Evaluate(chunks16);
            foreach (var approved in result16.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result16.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("17. (blocked) A trust score below the minimum is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.MinimumTrustScore, DocumentChunk.TrustScore, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a trust score of 0.3 and a minimum of 0.7.
            // It is blocked because its trust is below the minimum.

            var options17 = new RagGuardOptions();
            options17.MinimumTrustScore = 0.7;

            var guard17 = new RagGuard(options17);
            var chunks17 = new[]
            {
                new DocumentChunk("c1", "forum-post.html", "A tip from a forum.") { TrustScore = 0.3 }
            };

            var result17 = guard17.Evaluate(chunks17);
            foreach (var approved in result17.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result17.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("18. (blocked) A chunk with no trust score is blocked when a minimum trust score is set.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.MinimumTrustScore, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with no trust score and a minimum trust score of 0.7.
            // It is blocked because a missing trust score does not meet the minimum.

            var options18 = new RagGuardOptions();
            options18.MinimumTrustScore = 0.7;

            var guard18 = new RagGuard(options18);
            var chunks18 = new[]
            {
                new DocumentChunk("c1", "forum-post.html", "A tip from a forum.")
            };

            var result18 = guard18.Evaluate(chunks18);
            foreach (var approved in result18.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result18.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("19. (blocked) An expired chunk is blocked.");
            // API: RagGuard, DocumentChunk, DocumentChunk.ExpiresAt, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk whose expiry date has passed.
            // It is blocked because it has expired.

            var guard19 = new RagGuard();
            var chunks19 = new[]
            {
                new DocumentChunk("c1", "price-list-last-year.pdf", "Last year price list.") { ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1) }
            };

            var result19 = guard19.Evaluate(chunks19);
            foreach (var approved in result19.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result19.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("20. (blocked) The current chunk is approved and the expired chunk is blocked.");
            // API: RagGuard, DocumentChunk, DocumentChunk.ExpiresAt, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a current chunk and an expired chunk.
            // The current chunk is approved and the expired chunk is blocked.

            var guard20 = new RagGuard();
            var chunks20 = new[]
            {
                new DocumentChunk("c1", "price-list.pdf", "Prices are valid this quarter.") { ExpiresAt = DateTimeOffset.UtcNow.AddDays(30) },
                new DocumentChunk("c2", "price-list-last-year.pdf", "Last year price list.") { ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1) }
            };

            var result20 = guard20.Evaluate(chunks20);
            foreach (var approved in result20.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result20.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("21. (blocked) Wrong source and low relevance: both reasons are shown.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.AllowedSourcePrefixes, RagGuardOptions.MinimumRelevanceScore, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with the wrong source and a low relevance score.
            // It is blocked, and both reasons are shown.

            var options21 = new RagGuardOptions();
            options21.AllowedSourcePrefixes.Add("policies/");
            options21.MinimumRelevanceScore = 0.5;

            var guard21 = new RagGuard(options21);
            var chunks21 = new[]
            {
                new DocumentChunk("c1", "downloads/unverified-advice.pdf", "Unverified advice.", 0.1)
            };

            var result21 = guard21.Evaluate(chunks21);
            foreach (var approved in result21.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result21.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("22. (blocked) Low trust and expired: both reasons are shown.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.MinimumTrustScore, DocumentChunk.TrustScore, DocumentChunk.ExpiresAt, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a low trust score that has also expired.
            // It is blocked, and both reasons are shown.

            var options22 = new RagGuardOptions();
            options22.MinimumTrustScore = 0.7;

            var guard22 = new RagGuard(options22);
            var chunks22 = new[]
            {
                new DocumentChunk("c1", "forum-post.html", "A tip from a forum.") { TrustScore = 0.3, ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1) }
            };

            var result22 = guard22.Evaluate(chunks22);
            foreach (var approved in result22.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result22.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("23. (blocked) A chunk with a blank source is blocked when allowed sources are set.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.AllowedSourcePrefixes, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a blank source when allowed sources are set.
            // It is blocked because a blank source cannot match an allowed prefix.

            var options23 = new RagGuardOptions();
            options23.AllowedSourcePrefixes.Add("policies/");

            var guard23 = new RagGuard(options23);
            var chunks23 = new[]
            {
                new DocumentChunk("c1", "", "Text with no source.")
            };

            var result23 = guard23.Evaluate(chunks23);
            foreach (var approved in result23.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result23.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("24. (blocked) Every chunk fails a check, so every chunk is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.AllowedSourcePrefixes, RagGuardOptions.MinimumRelevanceScore, DocumentChunk.ExpiresAt, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates three chunks that each fail a different check.
            // All three are blocked, each for its own reason.

            var options24 = new RagGuardOptions();
            options24.AllowedSourcePrefixes.Add("policies/");
            options24.MinimumRelevanceScore = 0.5;

            var guard24 = new RagGuard(options24);
            var chunks24 = new[]
            {
                new DocumentChunk("c1", "downloads/unverified-advice.pdf", "Unverified advice."),
                new DocumentChunk("c2", "policies/misc-notes.pdf", "Barely related text.", 0.1),
                new DocumentChunk("c3", "policies/old-prices.pdf", "Old prices.", 0.9) { ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1) }
            };

            var result24 = guard24.Evaluate(chunks24);
            foreach (var approved in result24.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result24.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();
        }
    }
}
