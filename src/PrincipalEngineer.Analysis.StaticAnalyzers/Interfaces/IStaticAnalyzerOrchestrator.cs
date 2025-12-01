using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.ValueObjects;

namespace PrincipalEngineer.Analysis.StaticAnalyzers.Interfaces;

public interface IStaticAnalyzerOrchestrator
{
    Task<AnalysisResult> AnalyzeChangesAsync(
        IEnumerable<CodeChange> changes,
        CancellationToken cancellationToken = default);
}
