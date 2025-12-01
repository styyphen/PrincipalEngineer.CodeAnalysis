using PrincipalEngineer.Analysis.StaticAnalyzers.Interfaces;

namespace PrincipalEngineer.Analysis.StaticAnalyzers.Services;

public class LanguageDetector : ILanguageDetector
{
    private static readonly Dictionary<string, string> ExtensionToLanguage = new(StringComparer.OrdinalIgnoreCase)
    {
        { ".cs", "C#" },
        { ".js", "JavaScript" },
        { ".jsx", "JavaScript" },
        { ".ts", "TypeScript" },
        { ".tsx", "TypeScript" },
        { ".py", "Python" },
        { ".java", "Java" },
        { ".go", "Go" },
        { ".rb", "Ruby" },
        { ".php", "PHP" },
        { ".cpp", "C++" },
        { ".c", "C" },
        { ".h", "C/C++" },
        { ".hpp", "C++" }
    };

    private static readonly HashSet<string> SupportedLanguages = new(StringComparer.OrdinalIgnoreCase)
    {
        "C#",
        "JavaScript",
        "TypeScript",
        "Python",
        "Java"
    };

    public string DetectLanguage(string filePath)
    {
        var extension = Path.GetExtension(filePath);

        if (string.IsNullOrEmpty(extension))
            return "Unknown";

        return ExtensionToLanguage.TryGetValue(extension, out var language)
            ? language
            : "Unknown";
    }

    public bool IsSupported(string language)
    {
        return SupportedLanguages.Contains(language);
    }
}
