using PrincipalEngineer.Analysis.Core.Aggregates;

namespace PrincipalEngineer.Analysis.Core.Interfaces;

public interface IDraftPRRepository
{
    Task<DraftPRAssistance?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<DraftPRAssistance?> GetByPullRequestIdAsync(Guid pullRequestId, CancellationToken cancellationToken = default);
    Task<IEnumerable<DraftPRAssistance>> GetActiveAssistancesAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<DraftPRAssistance>> GetByRepositoryAsync(string repository, CancellationToken cancellationToken = default);
    Task SaveAsync(DraftPRAssistance assistance, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
}
