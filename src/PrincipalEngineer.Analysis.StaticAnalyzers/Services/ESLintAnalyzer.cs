using Microsoft.Extensions.Logging;
using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.ValueObjects;
using PrincipalEngineer.Analysis.StaticAnalyzers.Interfaces;

namespace PrincipalEngineer.Analysis.StaticAnalyzers.Services;

public class ESLintAnalyzer : IESLintAnalyzer
{
    private readonly ILogger<ESLintAnalyzer> _logger;

    public ESLintAnalyzer(ILogger<ESLintAnalyzer> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<LanguageAnalysisResult> AnalyzeAsync(
        IList<CodeChange> jsChanges,
        CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;

        _logger.LogInformation("ESLint analyzer invoked for {FileCount} JavaScript/TypeScript files", jsChanges.Count);

        // TODO: Implement ESLint process wrapper
        // For now, return empty result as this requires ESLint to be installed

        _logger.LogWarning("ESLint analysis not yet implemented. Returning empty results.");

        await Task.CompletedTask;

        var duration = DateTime.UtcNow - startTime;

        return new LanguageAnalysisResult
        {
            Language = jsChanges.FirstOrDefault()?.Language ?? "JavaScript",
            Violations = Array.Empty<StaticViolation>(),
            AnalyzedFiles = jsChanges.Select(c => c.FilePath).ToList(),
            Duration = duration
        };
    }
}
