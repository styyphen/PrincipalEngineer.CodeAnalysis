namespace PrincipalEngineer.Analysis.LLM.Interfaces;

public interface ICodeSanitizer
{
    Task<string> SanitizeAsync(string input, CancellationToken cancellationToken = default);
    Task<SanitizationMetrics> GetMetricsAsync(string original, string sanitized);
}

public record SanitizationMetrics
{
    public int OriginalLength { get; init; }
    public int SanitizedLength { get; init; }
    public int RedactedSecrets { get; init; }
    public int AnonymizedIdentifiers { get; init; }
    public TimeSpan ProcessingTime { get; init; }
}
