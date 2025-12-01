using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.ValueObjects;

namespace PrincipalEngineer.Analysis.LLM.Interfaces;

public interface IGuidanceGenerationService
{
    Task<IEnumerable<GuidanceComment>> GenerateGuidanceAsync(
        DeveloperIntent intent,
        AnalysisResult staticAnalysisResult,
        CancellationToken cancellationToken = default);
}
