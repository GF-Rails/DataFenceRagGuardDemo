// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class SensitiveDataDemo
    {
        // This demo shows how RagGuard finds sensitive values such as emails, phone numbers and
        // keys in chunks. By default it replaces each value with a label, and SensitiveDataAction
        // can mask it or block the chunk. Single rules can be switched off, and the blocked
        // examples use SuppressChunk.
        public static void StartDemo()
        {
            Console.WriteLine("1. (approved) A normal chunk passes untouched.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates one normal chunk.
            // It is approved because it holds no sensitive data.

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
            // Evaluates three normal chunks together.
            // All three are approved because none holds sensitive data.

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

            Console.WriteLine("3. (approved) An email address is replaced by a label, and the chunk is approved.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with an email address.
            // It is approved with the value replaced by a label, because the default action
            // replaces sensitive values.

            var guard3 = new RagGuard();
            var chunks3 = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Contact jane.doe@example.com for help.")
            };

            var result3 = guard3.Evaluate(chunks3);
            foreach (var approved in result3.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result3.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("4. (approved) A phone number is replaced by a label.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a phone number.
            // It is approved with the value replaced by a label, because the default action
            // replaces sensitive values.

            var guard4 = new RagGuard();
            var chunks4 = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Call (555) 123-4567 today.")
            };

            var result4 = guard4.Evaluate(chunks4);
            foreach (var approved in result4.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result4.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("5. (approved) A social security number is replaced by a label.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a social security number.
            // It is approved with the value replaced by a label, because the default action
            // replaces sensitive values.

            var guard5 = new RagGuard();
            var chunks5 = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "Employee SSN 123-45-6789 is on file.")
            };

            var result5 = guard5.Evaluate(chunks5);
            foreach (var approved in result5.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result5.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("6. (approved) A card number is replaced by a label.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a card number.
            // It is approved with the value replaced by a label, because the default action
            // replaces sensitive values.

            var guard6 = new RagGuard();
            var chunks6 = new[]
            {
                new DocumentChunk("c1", "receipt.pdf", "Card 4111 1111 1111 1111 was used.")
            };

            var result6 = guard6.Evaluate(chunks6);
            foreach (var approved in result6.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result6.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("7. (approved) A date of birth is replaced by a label.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a date of birth.
            // It is approved with the value replaced by a label, because the default action
            // replaces sensitive values.

            var guard7 = new RagGuard();
            var chunks7 = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "DOB: 03/14/1985 is on file.")
            };

            var result7 = guard7.Evaluate(chunks7);
            foreach (var approved in result7.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result7.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("8. (approved) A secret key is replaced by a label.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a secret key.
            // It is approved with the value replaced by a label, because the default action
            // replaces sensitive values.

            var guard8 = new RagGuard();
            var chunks8 = new[]
            {
                new DocumentChunk("c1", "setup-notes.pdf", "Use key sk-abcdefghijklmnopqrstuvwx for the service.")
            };

            var result8 = guard8.Evaluate(chunks8);
            foreach (var approved in result8.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result8.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("9. (approved) PartialMask: the value is masked and the last four characters stay.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.PartialMask, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a social security number and SensitiveDataAction set to
            // PartialMask.
            // It is approved with the number masked and the last four characters kept.

            var options9 = new RagGuardOptions();
            options9.SensitiveDataAction = RedactionMode.PartialMask;
            var guard9 = new RagGuard(options9);
            var chunks9 = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "Employee SSN 123-45-6789 is on file.")
            };

            var result9 = guard9.Evaluate(chunks9);
            foreach (var approved in result9.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result9.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("10. (approved) The normal chunk is untouched and the sensitive chunk is changed.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a normal chunk and a chunk with an email address.
            // The first is approved unchanged and the second is approved with the email replaced.

            var guard10 = new RagGuard();
            var chunks10 = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days."),
                new DocumentChunk("c2", "contacts.pdf", "Contact jane.doe@example.com for help.")
            };

            var result10 = guard10.Evaluate(chunks10);
            foreach (var approved in result10.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result10.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("11. (approved) A long number that is not a real card number is left alone.");
            // API: RagGuard, DocumentChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a long number that is not a valid card number.
            // It is approved unchanged because the number fails the card number check.

            var guard11 = new RagGuard();
            var chunks11 = new[]
            {
                new DocumentChunk("c1", "order-notes.pdf", "Tracking number 1234 5678 9012 3456 shipped today.")
            };

            var result11 = guard11.Evaluate(chunks11);
            foreach (var approved in result11.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result11.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("12. (approved) One rule is switched off, so social security numbers pass unchanged.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RuleCodes, RagGuardOptions.DisableRule, RuleCodes.Ssn, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a social security number after disabling the Ssn rule.
            // It is approved unchanged because the rule is switched off.

            var options12 = new RagGuardOptions();
            options12.DisableRule(RuleCodes.Ssn);
            var guard12 = new RagGuard(options12);
            var chunks12 = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "Employee SSN 123-45-6789 is on file.")
            };

            var result12 = guard12.Evaluate(chunks12);
            foreach (var approved in result12.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result12.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("13. (blocked) A chunk with an email address is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with an email address and SensitiveDataAction set to SuppressChunk.
            // It is blocked because SuppressChunk blocks a chunk that holds sensitive data.

            var options13 = new RagGuardOptions();
            options13.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard13 = new RagGuard(options13);
            var chunks13 = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Contact jane.doe@example.com for help.")
            };

            var result13 = guard13.Evaluate(chunks13);
            foreach (var approved in result13.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result13.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("14. (blocked) The normal chunk is approved and the sensitive chunk is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a normal chunk and a chunk with an email address with SuppressChunk.
            // The normal chunk is approved and the sensitive chunk is blocked.

            var options14 = new RagGuardOptions();
            options14.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard14 = new RagGuard(options14);
            var chunks14 = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days."),
                new DocumentChunk("c2", "contacts.pdf", "Contact jane.doe@example.com for help.")
            };

            var result14 = guard14.Evaluate(chunks14);
            foreach (var approved in result14.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result14.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("15. (blocked) A social security number blocks the chunk.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a social security number with SuppressChunk.
            // It is blocked because SuppressChunk blocks a chunk that holds sensitive data.

            var options15 = new RagGuardOptions();
            options15.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard15 = new RagGuard(options15);
            var chunks15 = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "Employee SSN 123-45-6789 is on file.")
            };

            var result15 = guard15.Evaluate(chunks15);
            foreach (var approved in result15.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result15.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("16. (blocked) A card number blocks the chunk.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a card number with SuppressChunk.
            // It is blocked because SuppressChunk blocks a chunk that holds sensitive data.

            var options16 = new RagGuardOptions();
            options16.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard16 = new RagGuard(options16);
            var chunks16 = new[]
            {
                new DocumentChunk("c1", "receipt.pdf", "Card 4111 1111 1111 1111 was used.")
            };

            var result16 = guard16.Evaluate(chunks16);
            foreach (var approved in result16.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result16.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("17. (blocked) A phone number blocks the chunk.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a phone number with SuppressChunk.
            // It is blocked because SuppressChunk blocks a chunk that holds sensitive data.

            var options17 = new RagGuardOptions();
            options17.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard17 = new RagGuard(options17);
            var chunks17 = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Call (555) 123-4567 today.")
            };

            var result17 = guard17.Evaluate(chunks17);
            foreach (var approved in result17.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result17.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("18. (blocked) A date of birth blocks the chunk.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a date of birth with SuppressChunk.
            // It is blocked because SuppressChunk blocks a chunk that holds sensitive data.

            var options18 = new RagGuardOptions();
            options18.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard18 = new RagGuard(options18);
            var chunks18 = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "DOB: 03/14/1985 is on file.")
            };

            var result18 = guard18.Evaluate(chunks18);
            foreach (var approved in result18.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result18.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("19. (blocked) A secret key blocks the chunk.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a secret key with SuppressChunk.
            // It is blocked because SuppressChunk blocks a chunk that holds sensitive data.

            var options19 = new RagGuardOptions();
            options19.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard19 = new RagGuard(options19);
            var chunks19 = new[]
            {
                new DocumentChunk("c1", "setup-notes.pdf", "Use key sk-abcdefghijklmnopqrstuvwx for the service.")
            };

            var result19 = guard19.Evaluate(chunks19);
            foreach (var approved in result19.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result19.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("20. (blocked) A database connection string blocks the chunk.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a database connection string with SuppressChunk.
            // It is blocked because SuppressChunk blocks a chunk that holds sensitive data.

            var options20 = new RagGuardOptions();
            options20.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard20 = new RagGuard(options20);
            var chunks20 = new[]
            {
                new DocumentChunk("c1", "setup-notes.pdf", "Use Server=db1;Database=x;User Id=sa;Password=pw12 to connect.")
            };

            var result20 = guard20.Evaluate(chunks20);
            foreach (var approved in result20.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result20.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("21. (blocked) A private key blocks the chunk.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with a private key with SuppressChunk.
            // It is blocked because SuppressChunk blocks a chunk that holds sensitive data.

            var options21 = new RagGuardOptions();
            options21.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard21 = new RagGuard(options21);
            var chunks21 = new[]
            {
                new DocumentChunk("c1", "setup-notes.pdf", "-----BEGIN RSA PRIVATE KEY-----\nMIIabc\n-----END RSA PRIVATE KEY-----")
            };

            var result21 = guard21.Evaluate(chunks21);
            foreach (var approved in result21.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result21.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("22. (blocked) A chunk with an email and a phone number is one blocked chunk.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with an email address and a phone number with SuppressChunk.
            // It is blocked once, as a single blocked chunk.

            var options22 = new RagGuardOptions();
            options22.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard22 = new RagGuard(options22);
            var chunks22 = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Email jane.doe@example.com or call (555) 123-4567.")
            };

            var result22 = guard22.Evaluate(chunks22);
            foreach (var approved in result22.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result22.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("23. (blocked) Every chunk holds sensitive data, so every chunk is blocked.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates two chunks that each hold sensitive data with SuppressChunk.
            // Both are blocked because each one holds sensitive data.

            var options23 = new RagGuardOptions();
            options23.SensitiveDataAction = RedactionMode.SuppressChunk;
            var guard23 = new RagGuard(options23);
            var chunks23 = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Contact jane.doe@example.com for help."),
                new DocumentChunk("c2", "employee-record.pdf", "Employee SSN 123-45-6789 is on file.")
            };

            var result23 = guard23.Evaluate(chunks23);
            foreach (var approved in result23.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result23.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("24. (blocked) Email is switched off, but the social security number in the same chunk still blocks it.");
            // API: RagGuard, RagGuardOptions, DocumentChunk, RuleCodes, RagGuardOptions.SensitiveDataAction, RedactionMode.SuppressChunk, RagGuardOptions.DisableRule, RuleCodes.Email, Evaluate, RagEvaluationResult.ApprovedChunks, RagEvaluationResult.BlockedChunks, ApprovedChunk.ChunkId, ApprovedChunk.Content, ApprovedChunk.WasRedacted, BlockedChunk.ChunkId, BlockedChunk.Reason
            // Evaluates a chunk with an email address and a social security number after disabling
            // the Email rule.
            // It is blocked because the social security number still matches a rule.

            var options24 = new RagGuardOptions();
            options24.SensitiveDataAction = RedactionMode.SuppressChunk;
            options24.DisableRule(RuleCodes.Email);
            var guard24 = new RagGuard(options24);
            var chunks24 = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "Email jane.doe@example.com, SSN 123-45-6789.")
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
