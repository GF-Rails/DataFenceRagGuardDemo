// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;
using Demo.Tests;

namespace Demo
{
    class Program
    {
        // StartDemo in each demo file is demo only, not part of the component.
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            while (true)
            {
                Console.WriteLine("=========================================================");
                Console.WriteLine("=========== DataFenceComponents.com Demo ================");
                Console.WriteLine("[Licensing Status] " + DataFenceLicense.Status);
                Console.WriteLine("[Version] " + DataFenceInfo.Description);
                Console.WriteLine("=========================================================");
                Console.WriteLine("1. Quick Start (check retrieved chunks before they go into the prompt)");
                Console.WriteLine("2. Prompt injection (known patterns and what to do about them)");
                Console.WriteLine("3. Sensitive data (PII and secrets removed from the text)");
                Console.WriteLine("4. Source and freshness (allowed sources, expiry, minimum relevance and trust score)");
                Console.WriteLine("5. Access control (tenant, roles, classification)");
                Console.WriteLine("6. Users (who is asking: signed-in, tenant, roles, anonymous)");
                Console.WriteLine("7. Audit (every decision sent to your audit log)");
                Console.WriteLine();
                Console.WriteLine("Advanced");
                Console.WriteLine("8. Your own policy and inspector (your own checks, run by Evaluate)");
                Console.WriteLine("9. Dependency injection (Set up once, then ask for it where needed");
                Console.WriteLine("10. Async version for web servers (EvaluateAsync, for checks that wait)");
                Console.WriteLine("11. Manage License");
                Console.WriteLine("12. Exit");
                Console.Write("Select an option: ");
                string? choice = Console.ReadLine()?.Trim('\uFEFF', ' ', '\t');
                Console.WriteLine();
                if (choice is null) return;
                try
                {
                    switch (choice)
                    {
                        case "1": QuickStartDemo.StartDemo(); break;
                        case "2": PromptInjectionDemo.StartDemo(); break;
                        case "3": SensitiveDataDemo.StartDemo(); break;
                        case "4": SourceAndFreshnessDemo.StartDemo(); break;
                        case "5": AccessControlDemo.StartDemo(); break;
                        case "6": UsersDemo.StartDemo(); break;
                        case "7": AuditDemo.StartDemo(); break;
                        case "8": YourOwnPolicyDemo.StartDemo(); break;
                        case "9": DependencyInjectionDemo.StartDemo(); break;
                        case "10": await AsyncDemo.StartDemo(); break;
                        case "11": ManageLicense(); break;
                        case "12": return;
                        default: Console.WriteLine("Invalid selection.\n"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n***The demo stopped with an error: {ex.GetType().Name}: {ex.Message}\n");
                }
            }
        }
        static void ManageLicense()
        {
            while (true)
            {
                Console.WriteLine("=============== Manage License ===============");
                Console.WriteLine(DataFenceLicense.LicenseSummary ?? "Not activated.");
                Console.WriteLine("1. Activate your License");
                Console.WriteLine("2. Deactivate your License");
                Console.WriteLine("3. About License (version and support report)");
                Console.WriteLine("4. Back");
                Console.Write("Select an option: ");
                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Enter your license key: ");
                        DataFenceLicense.TryActivate(Console.ReadLine()?.Trim() ?? string.Empty, out string activateMessage);
                        Console.WriteLine(activateMessage + "\n");
                        break;
                    case "2":
                        DataFenceLicense.TryDeactivate(out string deactivateMessage);
                        Console.WriteLine(deactivateMessage + "\n");
                        break;
                    case "3":
                        Console.WriteLine(DataFenceInfo.Report());
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid selection.\n");
                        break;
                }
            }
        }
    }
}
