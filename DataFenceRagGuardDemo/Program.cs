// DataFenceComponents Copyright (c) 2026 All rights reserved.
using DataFence.RagGuard;
using Demo.Tests;
// SWITCHING
// shows which runtime is running.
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
                Console.WriteLine("2. Access control (tenant, roles, classification)");
                Console.WriteLine("3. Source and freshness (allowed sources, expiry, minimum score)");
                Console.WriteLine("4. Injection (known patterns and what to do about them)");
                Console.WriteLine("5. Redaction (PII and secrets removed from the text)");
                Console.WriteLine("6. Audit (every decision sent to your audit log)");
                Console.WriteLine();
                Console.WriteLine("Advanced");
                Console.WriteLine("7. Your own policy and inspector");
                Console.WriteLine("8. Dependency injection");
                Console.WriteLine("9. Async version for web servers (EvaluateAsync)");
                Console.WriteLine("10. Manage License");
                Console.WriteLine("11. Exit");
                Console.Write("Select an option: ");
                string? choice = Console.ReadLine()?.Trim('\uFEFF', ' ', '\t');
                Console.WriteLine();
                if (choice is null) return;
                try
                {
                    switch (choice)
                    {
                        case "1": await QuickStartDemo.StartDemo(); break;
                        case "2": await AccessControlDemo.StartDemo(); break;
                        case "3": await SourceAndFreshnessDemo.StartDemo(); break;
                        case "4": await InjectionDemo.StartDemo(); break;
                        case "5": await RedactionDemo.StartDemo(); break;
                        case "6": await AuditDemo.StartDemo(); break;
                        case "7": await YourOwnPolicyDemo.StartDemo(); break;
                        case "8": await DependencyInjectionDemo.StartDemo(); break;
                        case "9": await AsyncDemo.StartDemo(); break;
                        case "10": ManageLicense(); break;
                        case "11": return;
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
