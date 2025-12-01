using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.ValueObjects;

namespace PrincipalEngineer.Analysis.StaticAnalyzers.Interfaces;

public interface IRoslynAnalyzer
{
    Task<LanguageAnalysisResult> AnalyzeAsync(
        IList<CodeChange> csharpChanges,
        CancellationToken cancellationToken = default);
}
