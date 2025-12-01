using Microsoft.Extensions.Logging;
using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.ValueObjects;
using PrincipalEngineer.Analysis.StaticAnalyzers.Interfaces;

namespace PrincipalEngineer.Analysis.StaticAnalyzers.Services;

public class StaticAnalyzerOrchestrator : IStaticAnalyzerOrchestrator
{
    private readonly IRoslynAnalyzer _roslynAnalyzer;
    private readonly ISonarQubeAnalyzer _sonarAnalyzer;
    private readonly IESLintAnalyzer _eslintAnalyzer;
    private readonly ILanguageDetector _languageDetector;
    private readonly ILogger<StaticAnalyzerOrchestrator> _logger;

    public StaticAnalyzerOrchestrator(
        IRoslynAnalyzer roslynAnalyzer,
        ISonarQubeAnalyzer sonarAnalyzer,
        IESLintAnalyzer eslintAnalyzer,
        ILanguageDetector languageDetector,
        ILogger<StaticAnalyzerOrchestrator> logger)
    {
        _roslynAnalyzer = roslynAnalyzer ?? throw new ArgumentNullException(nameof(roslynAnalyzer));
        _sonarAnalyzer = sonarAnalyzer ?? throw new ArgumentNullException(nameof(sonarAnalyzer));
        _eslintAnalyzer = eslintAnalyzer ?? throw new ArgumentNullException(nameof(eslintAnalyzer));
        _languageDetector = languageDetector ?? throw new ArgumentNullException(nameof(languageDetector));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<AnalysisResult> AnalyzeChangesAsync(
        IEnumerable<CodeChange> changes,
        CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;
        var allViolations = new List<StaticViolation>();
        var changesList = changes.ToList();

        _logger.LogInformation("Starting static analysis for {FileCount} files", changesList.Count);

        // Group changes by language for appropriate analyzer
        var changesByLanguage = changesList.GroupBy(c => _languageDetector.DetectLanguage(c.FilePath));

        var analysisTasks = changesByLanguage
            .Where(group => _languageDetector.IsSupported(group.Key))
            .Select(async group =>
            {
                try
                {
                    _logger.LogDebug("Analyzing {FileCount} {Language} files", group.Count(), group.Key);

                    return group.Key switch
                    {
                        "C#" => await _roslynAnalyzer.AnalyzeAsync(group.ToList(), cancellationToken),
                        "JavaScript" or "TypeScript" => await _eslintAnalyzer.AnalyzeAsync(group.ToList(), cancellationToken),
                        _ => await _sonarAnalyzer.AnalyzeAsync(group.ToList(), cancellationToken) // Multi-language fallback
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to analyze {Language} files", group.Key);
                    return new LanguageAnalysisResult
                    {
                        Language = group.Key,
                        Violations = Array.Empty<StaticViolation>(),
                        AnalyzedFiles = Array.Empty<string>()
                    };
                }
            });

        var results = await Task.WhenAll(analysisTasks);
        allViolations.AddRange(results.SelectMany(r => r.Violations));

        var duration = DateTime.UtcNow - startTime;

        _logger.LogInformation(
            "Static analysis completed in {Duration}ms. Found {ViolationCount} violations",
            duration.TotalMilliseconds,
            allViolations.Count);

        return new AnalysisResult
        {
            Violations = DeduplicateViolations(allViolations),
            AnalyzedFiles = changesList.Select(c => c.FilePath).ToList(),
            ProcessingTime = DateTime.UtcNow,
            Duration = duration
        };
    }

    private IReadOnlyList<StaticViolation> DeduplicateViolations(List<StaticViolation> violations)
    {
        // Deduplicate violations based on file path, line number, and rule ID
        return violations
            .GroupBy(v => new { v.FilePath, v.LineNumber, v.RuleId })
            .Select(g => g.First())
            .OrderBy(v => v.FilePath)
            .ThenBy(v => v.LineNumber)
            .ThenByDescending(v => v.Severity)
            .ToList();
    }
}
