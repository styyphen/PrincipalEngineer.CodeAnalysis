using PrincipalEngineer.Analysis.Core.Common;
using PrincipalEngineer.Analysis.Core.Enums;

namespace PrincipalEngineer.Analysis.Core.Entities;

public class GuidanceComment : Entity
{
    public string Content { get; private set; }
    public GuidanceType Type { get; private set; }
    public Priority Priority { get; private set; }
    public ProgressStatus Progress { get; private set; }
    public string? FilePath { get; private set; }
    public int? LineNumber { get; private set; }
    public string? CodeSnippet { get; private set; }

    private GuidanceComment() : base()
    {
        Content = string.Empty;
    }

    public GuidanceComment(
        string content,
        GuidanceType type,
        Priority priority,
        string? filePath = null,
        int? lineNumber = null,
        string? codeSnippet = null) : base()
    {
        Content = content ?? throw new ArgumentNullException(nameof(content));
        Type = type;
        Priority = priority;
        Progress = ProgressStatus.NotStarted;
        FilePath = filePath;
        LineNumber = lineNumber;
        CodeSnippet = codeSnippet;
    }

    public void UpdateProgress(ProgressStatus newStatus)
    {
        Progress = newStatus;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateContent(string newContent)
    {
        Content = newContent ?? throw new ArgumentNullException(nameof(newContent));
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
