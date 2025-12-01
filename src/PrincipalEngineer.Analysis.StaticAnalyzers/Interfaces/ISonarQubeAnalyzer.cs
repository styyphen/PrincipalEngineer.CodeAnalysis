using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.ValueObjects;

namespace PrincipalEngineer.Analysis.StaticAnalyzers.Interfaces;

public interface ISonarQubeAnalyzer
{
    Task<LanguageAnalysisResult> AnalyzeAsync(
        IList<CodeChange> changes,
        CancellationToken cancellationToken = default);
}
