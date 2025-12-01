using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using PrincipalEngineer.Analysis.LLM.Interfaces;

namespace PrincipalEngineer.Analysis.LLM.Services;

public class CodeSanitizer : ICodeSanitizer
{
    private readonly ILogger<CodeSanitizer> _logger;

    private static readonly Dictionary<string, string> SensitivePatterns = new()
    {
        [@"connectionString\s*[=:]\s*[""'][^""']+[""']"] = "connectionString=\"[REDACTED]\"",
        [@"password\s*[=:]\s*[""'][^""']+[""']"] = "password=\"[REDACTED]\"",
        [@"(api[_-]?key|apikey)\s*[=:]\s*[""'][^""']+[""']"] = "apiKey=\"[REDACTED]\"",
        [@"(secret|private[_-]?key)\s*[=:]\s*[""'][^""']+[""']"] = "secret=\"[REDACTED]\"",
        [@"(token|bearer)\s*[=:]\s*[""'][^""']+[""']"] = "token=\"[REDACTED]\"",
        [@"\b\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3}\b"] = "[IP_ADDRESS]",
        [@"[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}"] = "[EMAIL]",
        [@"https?://[^\s""'<>]+"] = "[URL]"
    };

    public CodeSanitizer(ILogger<CodeSanitizer> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<string> SanitizeAsync(string input, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var startTime = DateTime.UtcNow;
        var sanitized = input;
        var redactedCount = 0;

        // Apply sensitive pattern replacements
        foreach (var (pattern, replacement) in SensitivePatterns)
        {
            var matches = Regex.Matches(sanitized, pattern, RegexOptions.IgnoreCase);
            if (matches.Count > 0)
            {
                redactedCount += matches.Count;
                sanitized = Regex.Replace(sanitized, pattern, replacement, RegexOptions.IgnoreCase);
            }
        }

        // Anonymize identifiers (optional - can be enabled/disabled based on requirements)
        // sanitized = await AnonymizeIdentifiersAsync(sanitized, cancellationToken);

        var duration = DateTime.UtcNow - startTime;

        _logger.LogDebug(
            "Code sanitization completed. Original: {OriginalLength} chars, Sanitized: {SanitizedLength} chars, Redacted: {RedactedCount} patterns, Duration: {Duration}ms",
            input.Length,
            sanitized.Length,
            redactedCount,
            duration.TotalMilliseconds);

        await Task.CompletedTask;
        return sanitized;
    }

    public async Task<SanitizationMetrics> GetMetricsAsync(string original, string sanitized)
    {
        var startTime = DateTime.UtcNow;

        var redactedCount = 0;
        foreach (var (pattern, _) in SensitivePatterns)
        {
            var matches = Regex.Matches(original, pattern, RegexOptions.IgnoreCase);
            redactedCount += matches.Count;
        }

        var duration = DateTime.UtcNow - startTime;

        await Task.CompletedTask;

        return new SanitizationMetrics
        {
            OriginalLength = original.Length,
            SanitizedLength = sanitized.Length,
            RedactedSecrets = redactedCount,
            AnonymizedIdentifiers = 0,
            ProcessingTime = duration
        };
    }

    private async Task<string> AnonymizeIdentifiersAsync(string code, CancellationToken cancellationToken)
    {
        // Optional: Anonymize class names, method names, variables
        // This is more complex and might interfere with code understanding
        // Implement if privacy requirements are very strict

        await Task.CompletedTask;
        return code;
    }
}
