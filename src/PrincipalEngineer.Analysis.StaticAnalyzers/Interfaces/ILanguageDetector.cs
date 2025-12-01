namespace PrincipalEngineer.Analysis.StaticAnalyzers.Interfaces;

public interface ILanguageDetector
{
    string DetectLanguage(string filePath);
    bool IsSupported(string language);
}
