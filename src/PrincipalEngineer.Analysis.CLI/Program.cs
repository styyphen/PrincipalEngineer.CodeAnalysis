using System;
using System.Linq;

namespace PrincipalEngineer.Analysis.CLI;

internal static class Program
{
    private const int ExitOk = 0;
    private const int ExitCritical = 1;
    private const int ExitConfig = 2;

    private static int Main(string[] args)
    {
        if (args.Contains("--help") || args.Contains("-h"))
        {
            PrintHelp();
            return ExitOk;
        }

        if (args.Length > 0 && args[0].Equals("analyze", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Running placeholder analysis. No violations detected.");
            // Placeholder: always succeed until rule engine is wired.
            return ExitOk;
        }

        Console.WriteLine("No command specified. Use 'analyze' or '--help'.");
        return ExitConfig;
    }

    private static void PrintHelp()
    {
        Console.WriteLine("principalengineer (placeholder)");
        Console.WriteLine("Commands:");
        Console.WriteLine("  analyze <path> [--fail-on-critical]   Run analysis (stub)");
        Console.WriteLine("Exit codes: 0=pass, 1=critical, 2=config");
    }
}
