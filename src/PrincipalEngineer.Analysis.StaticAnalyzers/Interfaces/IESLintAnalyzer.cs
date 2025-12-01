using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.ValueObjects;

namespace PrincipalEngineer.Analysis.StaticAnalyzers.Interfaces;

public interface IESLintAnalyzer
{
    Task<LanguageAnalysisResult> AnalyzeAsync(
        IList<CodeChange> jsChanges,
        CancellationToken cancellationToken = default);
}
