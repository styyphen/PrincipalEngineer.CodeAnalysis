using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.ValueObjects;

namespace PrincipalEngineer.Analysis.LLM.Interfaces;

public interface IDeveloperIntentAnalyzer
{
    Task<DeveloperIntent> AnalyzeIntentAsync(
        PullRequestInfo prInfo,
        IEnumerable<CodeChange> changes,
        CancellationToken cancellationToken = default);
}
