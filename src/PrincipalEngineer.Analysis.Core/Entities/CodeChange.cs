using PrincipalEngineer.Analysis.Core.Common;

namespace PrincipalEngineer.Analysis.Core.Entities;

public enum ChangeType
{
    Added = 1,
    Modified = 2,
    Deleted = 3,
    Renamed = 4
}

public class CodeChange : Entity
{
    public string FilePath { get; private set; }
    public ChangeType ChangeType { get; private set; }
    public string? OldContent { get; private set; }
    public string? NewContent { get; private set; }
    public int AddedLines { get; private set; }
    public int RemovedLines { get; private set; }
    public List<int> ModifiedLines { get; private set; }
    public string Language { get; private set; }

    private CodeChange() : base()
    {
        FilePath = string.Empty;
        ModifiedLines = new List<int>();
        Language = string.Empty;
    }

    public CodeChange(
        string filePath,
        ChangeType changeType,
        string? oldContent = null,
        string? newContent = null,
        int addedLines = 0,
        int removedLines = 0,
        List<int>? modifiedLines = null,
        string language = "") : base()
    {
        FilePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        ChangeType = changeType;
        OldContent = oldContent;
        NewContent = newContent;
        AddedLines = addedLines;
        RemovedLines = removedLines;
        ModifiedLines = modifiedLines ?? new List<int>();
        Language = language ?? DetermineLanguageFromPath(filePath);
    }

    private static string DetermineLanguageFromPath(string filePath)
    {
        var extension = Path.GetExtension(filePath)?.ToLowerInvariant();
        return extension switch
        {
            ".cs" => "C#",
            ".js" => "JavaScript",
            ".ts" => "TypeScript",
            ".tsx" => "TypeScript",
            ".jsx" => "JavaScript",
            ".py" => "Python",
            ".java" => "Java",
            ".go" => "Go",
            ".rb" => "Ruby",
            ".php" => "PHP",
            _ => "Unknown"
        };
    }
}
