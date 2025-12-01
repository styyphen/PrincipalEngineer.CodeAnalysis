using PrincipalEngineer.Analysis.Core.Common;

namespace PrincipalEngineer.Analysis.Core.Entities;

public enum ViolationSeverity
{
    Info = 1,
    Warning = 2,
    Error = 3,
    Critical = 4
}

public enum ViolationCategory
{
    CodeQuality = 1,
    Security = 2,
    Performance = 3,
    Maintainability = 4,
    Style = 5,
    BestPractices = 6,
    Documentation = 7
}

public class StaticViolation : Entity
{
    public string RuleName { get; private set; }
    public string RuleId { get; private set; }
    public string Message { get; private set; }
    public string FilePath { get; private set; }
    public int LineNumber { get; private set; }
    public int? ColumnNumber { get; private set; }
    public ViolationSeverity Severity { get; private set; }
    public ViolationCategory Category { get; private set; }
    public string? CodeSnippet { get; private set; }
    public string? SuggestedFix { get; private set; }
    public string AnalyzerSource { get; private set; }

    private StaticViolation() : base()
    {
        RuleName = string.Empty;
        RuleId = string.Empty;
        Message = string.Empty;
        FilePath = string.Empty;
        AnalyzerSource = string.Empty;
    }

    public StaticViolation(
        string ruleName,
        string ruleId,
        string message,
        string filePath,
        int lineNumber,
        ViolationSeverity severity,
        ViolationCategory category,
        string analyzerSource,
        int? columnNumber = null,
        string? codeSnippet = null,
        string? suggestedFix = null) : base()
    {
        RuleName = ruleName ?? throw new ArgumentNullException(nameof(ruleName));
        RuleId = ruleId ?? throw new ArgumentNullException(nameof(ruleId));
        Message = message ?? throw new ArgumentNullException(nameof(message));
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        LineNumber = lineNumber;
        ColumnNumber = columnNumber;
        Severity = severity;
        Category = category;
        CodeSnippet = codeSnippet;
        SuggestedFix = suggestedFix;
        AnalyzerSource = analyzerSource ?? throw new ArgumentNullException(nameof(analyzerSource));
    }
}
