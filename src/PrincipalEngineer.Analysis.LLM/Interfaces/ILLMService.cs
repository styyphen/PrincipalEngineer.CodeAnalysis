using PrincipalEngineer.Analysis.LLM.Models;

namespace PrincipalEngineer.Analysis.LLM.Interfaces;

public interface ILLMService
{
    Task<LLMResponse> GenerateGuidanceAsync(
        GuidanceRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default);
}
