using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Extensions.Logging;
using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.ValueObjects;
using PrincipalEngineer.Analysis.StaticAnalyzers.Interfaces;

namespace PrincipalEngineer.Analysis.StaticAnalyzers.Services;

public class RoslynAnalyzer : IRoslynAnalyzer
{
    private readonly ILogger<RoslynAnalyzer> _logger;

    public RoslynAnalyzer(ILogger<RoslynAnalyzer> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<LanguageAnalysisResult> AnalyzeAsync(
        IList<CodeChange> csharpChanges,
        CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;
        var violations = new List<StaticViolation>();

        _logger.LogInformation("Analyzing {FileCount} C# files with Roslyn", csharpChanges.Count);

        foreach (var change in csharpChanges)
        {
            try
            {
                if (string.IsNullOrEmpty(change.NewContent))
                    continue;

                var syntaxTree = CSharpSyntaxTree.ParseText(change.NewContent, path: change.FilePath);
                var compilation = CSharpCompilation.Create("analysis")
                    .AddReferences(GetMetadataReferences())
                    .AddSyntaxTrees(syntaxTree);

                // Get compiler diagnostics
                var diagnostics = compilation.GetDiagnostics(cancellationToken);

                foreach (var diagnostic in diagnostics)
                {
                    // Only report violations in changed lines or if line info not available
                    if (ShouldReportDiagnostic(diagnostic, change))
                    {
                        var violation = ConvertDiagnosticToViolation(diagnostic, change.FilePath);
                        if (violation != null)
                        {
                            violations.Add(violation);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to analyze file {FilePath}", change.FilePath);
            }
        }

        var duration = DateTime.UtcNow - startTime;

        _logger.LogInformation(
            "Roslyn analysis completed in {Duration}ms. Found {ViolationCount} violations",
            duration.TotalMilliseconds,
            violations.Count);

        return new LanguageAnalysisResult
        {
            Language = "C#",
            Violations = violations,
            AnalyzedFiles = csharpChanges.Select(c => c.FilePath).ToList(),
            Duration = duration
        };
    }

    private bool ShouldReportDiagnostic(Diagnostic diagnostic, CodeChange change)
    {
        // If no line information, report all diagnostics
        if (!diagnostic.Location.IsInSource)
            return true;

        var lineSpan = diagnostic.Location.GetLineSpan();
        var lineNumber = lineSpan.StartLinePosition.Line + 1;

        // If no modified lines specified, report all
        if (change.ModifiedLines.Count == 0)
            return true;

        // Only report if the diagnostic is on a modified line
        return change.ModifiedLines.Contains(lineNumber);
    }

    private StaticViolation? ConvertDiagnosticToViolation(Diagnostic diagnostic, string filePath)
    {
        // Filter out hidden and info diagnostics unless they're important
        if (diagnostic.Severity < DiagnosticSeverity.Warning)
            return null;

        var lineSpan = diagnostic.Location.GetLineSpan();
        var lineNumber = lineSpan.StartLinePosition.Line + 1;
        var columnNumber = lineSpan.StartLinePosition.Character + 1;

        var severity = diagnostic.Severity switch
        {
            DiagnosticSeverity.Error => ViolationSeverity.Error,
            DiagnosticSeverity.Warning => ViolationSeverity.Warning,
            _ => ViolationSeverity.Info
        };

        var category = DetermineCategory(diagnostic);

        return new StaticViolation(
            ruleName: diagnostic.Descriptor.Title.ToString(),
            ruleId: diagnostic.Id,
            message: diagnostic.GetMessage(),
            filePath: filePath,
            lineNumber: lineNumber,
            severity: severity,
            category: category,
            analyzerSource: "Roslyn",
            columnNumber: columnNumber,
            codeSnippet: null,
            suggestedFix: null
        );
    }

    private ViolationCategory DetermineCategory(Diagnostic diagnostic)
    {
        var category = diagnostic.Descriptor.Category;

        return category switch
        {
            "Security" => ViolationCategory.Security,
            "Performance" => ViolationCategory.Performance,
            "Style" => ViolationCategory.Style,
            "Maintainability" => ViolationCategory.Maintainability,
            "Documentation" => ViolationCategory.Documentation,
            _ => ViolationCategory.CodeQuality
        };
    }

    private IEnumerable<MetadataReference> GetMetadataReferences()
    {
        // Add basic .NET references
        var assemblies = new[]
        {
            typeof(object).Assembly,
            typeof(Console).Assembly,
            typeof(System.Linq.Enumerable).Assembly
        };

        return assemblies
            .Select(a => MetadataReference.CreateFromFile(a.Location))
            .ToList();
    }
}
