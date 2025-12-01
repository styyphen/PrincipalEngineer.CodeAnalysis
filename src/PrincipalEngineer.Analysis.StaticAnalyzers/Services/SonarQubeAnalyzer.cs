using Microsoft.Extensions.Logging;
using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.ValueObjects;
using PrincipalEngineer.Analysis.StaticAnalyzers.Interfaces;

namespace PrincipalEngineer.Analysis.StaticAnalyzers.Services;

public class SonarQubeAnalyzer : ISonarQubeAnalyzer
{
    private readonly ILogger<SonarQubeAnalyzer> _logger;

    public SonarQubeAnalyzer(ILogger<SonarQubeAnalyzer> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<LanguageAnalysisResult> AnalyzeAsync(
        IList<CodeChange> changes,
        CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;

        _logger.LogInformation("SonarQube analyzer invoked for {FileCount} files", changes.Count);

        // TODO: Implement SonarQube API integration
        // For now, return empty result as this requires external SonarQube server

        _logger.LogWarning("SonarQube analysis not yet implemented. Returning empty results.");

        await Task.CompletedTask;

        var duration = DateTime.UtcNow - startTime;

        return new LanguageAnalysisResult
        {
            Language = "Multi",
            Violations = Array.Empty<StaticViolation>(),
            AnalyzedFiles = changes.Select(c => c.FilePath).ToList(),
            Duration = duration
        };
    }
}
