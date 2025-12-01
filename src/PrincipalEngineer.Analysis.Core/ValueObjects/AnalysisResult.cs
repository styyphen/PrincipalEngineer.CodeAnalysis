using PrincipalEngineer.Analysis.Core.Entities;

namespace PrincipalEngineer.Analysis.Core.ValueObjects;

public record AnalysisResult
{
    public IReadOnlyList<StaticViolation> Violations { get; init; } = Array.Empty<StaticViolation>();
    public IReadOnlyList<string> AnalyzedFiles { get; init; } = Array.Empty<string>();
    public DateTime ProcessingTime { get; init; } = DateTime.UtcNow;
    public TimeSpan Duration { get; init; } = TimeSpan.Zero;
    public int TotalFilesAnalyzed => AnalyzedFiles.Count;
    public int TotalViolations => Violations.Count;
    public int CriticalViolations => Violations.Count(v => v.Severity == ViolationSeverity.Critical);
    public int SecurityViolations => Violations.Count(v => v.Category == ViolationCategory.Security);
}

public record LanguageAnalysisResult
{
    public string Language { get; init; } = string.Empty;
    public IReadOnlyList<StaticViolation> Violations { get; init; } = Array.Empty<StaticViolation>();
    public IReadOnlyList<string> AnalyzedFiles { get; init; } = Array.Empty<string>();
    public TimeSpan Duration { get; init; } = TimeSpan.Zero;
}
