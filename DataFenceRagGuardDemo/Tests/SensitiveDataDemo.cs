// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;

namespace Demo.Tests
{
    public static class SensitiveDataDemo
    {
        public static void StartDemo()
        {
            RagGuardOptions options;
            RagGuard guard;
            DocumentChunk[] retrievedChunks;
            RagEvaluationResult result;

            Console.WriteLine("1. (approved) A normal chunk passes untouched.");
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

            Console.WriteLine("3. (approved) An email address is replaced by a label, and the chunk is approved.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Contact jane.doe@example.com for help.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("4. (approved) A phone number is replaced by a label.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Call (555) 123-4567 today.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("5. (approved) A social security number is replaced by a label.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "Employee SSN 123-45-6789 is on file.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("6. (approved) A card number is replaced by a label.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "receipt.pdf", "Card 4111 1111 1111 1111 was used.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("7. (approved) A date of birth is replaced by a label.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "DOB: 03/14/1985 is on file.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("8. (approved) A secret key is replaced by a label.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "setup-notes.pdf", "Use key sk-abcdefghijklmnopqrstuvwx for the service.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("9. (approved) PartialMask: the value is masked and the last four characters stay.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.PartialMask;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "Employee SSN 123-45-6789 is on file.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("10. (approved) The normal chunk is untouched and the sensitive chunk is changed.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days."),
                new DocumentChunk("c2", "contacts.pdf", "Contact jane.doe@example.com for help.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("11. (approved) A long number that is not a real card number is left alone.");
            guard = new RagGuard();
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "order-notes.pdf", "Tracking number 1234 5678 9012 3456 shipped today.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("12. (approved) One rule is switched off, so social security numbers pass unchanged.");
            options = new RagGuardOptions();
            options.DisableRule(RuleCodes.Ssn);

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "Employee SSN 123-45-6789 is on file.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("13. (blocked) SuppressChunk: a chunk with an email address is blocked.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Contact jane.doe@example.com for help.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("14. (blocked) SuppressChunk: the normal chunk is approved and the sensitive chunk is blocked.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "returns-policy.pdf", "Items can be returned within 30 days."),
                new DocumentChunk("c2", "contacts.pdf", "Contact jane.doe@example.com for help.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("15. (blocked) SuppressChunk: a social security number blocks the chunk.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "Employee SSN 123-45-6789 is on file.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("16. (blocked) SuppressChunk: a card number blocks the chunk.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "receipt.pdf", "Card 4111 1111 1111 1111 was used.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("17. (blocked) SuppressChunk: a phone number blocks the chunk.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Call (555) 123-4567 today.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("18. (blocked) SuppressChunk: a date of birth blocks the chunk.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "DOB: 03/14/1985 is on file.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("19. (blocked) SuppressChunk: a secret key blocks the chunk.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "setup-notes.pdf", "Use key sk-abcdefghijklmnopqrstuvwx for the service.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("20. (blocked) SuppressChunk: a database connection string blocks the chunk.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "setup-notes.pdf", "Use Server=db1;Database=x;User Id=sa;Password=pw12 to connect.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("21. (blocked) SuppressChunk: a private key blocks the chunk.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "setup-notes.pdf", "-----BEGIN RSA PRIVATE KEY-----\nMIIabc\n-----END RSA PRIVATE KEY-----")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("22. (blocked) SuppressChunk: a chunk with an email and a phone number is one blocked chunk.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Email jane.doe@example.com or call (555) 123-4567.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("23. (blocked) SuppressChunk: every chunk holds sensitive data, so every chunk is blocked.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "contacts.pdf", "Contact jane.doe@example.com for help."),
                new DocumentChunk("c2", "employee-record.pdf", "Employee SSN 123-45-6789 is on file.")
            };
            result = guard.Evaluate(retrievedChunks);

            foreach (var approved in result.ApprovedChunks)
                Console.WriteLine($"   Approved: {approved.ChunkId}: {approved.Content}" + (approved.WasRedacted ? "   (text was changed)" : ""));
            foreach (var blocked in result.BlockedChunks)
                Console.WriteLine($"   Blocked: {blocked.ChunkId}: {blocked.Reason}");
            Console.WriteLine();

            Console.WriteLine("24. (blocked) Email is switched off, but the social security number in the same chunk still blocks it.");
            options = new RagGuardOptions();
            options.SensitiveDataAction = RedactionMode.SuppressChunk;
            options.DisableRule(RuleCodes.Email);

            guard = new RagGuard(options);
            retrievedChunks = new[]
            {
                new DocumentChunk("c1", "employee-record.pdf", "Email jane.doe@example.com, SSN 123-45-6789.")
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
