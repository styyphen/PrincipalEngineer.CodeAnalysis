using PrincipalEngineer.Analysis.Core.Enums;

namespace PrincipalEngineer.Analysis.Core.Interfaces;

public interface IPRGuidanceQueryRepository
{
    Task<PRGuidanceReadModel?> GetPRGuidanceAsync(Guid pullRequestId, bool includeCompletedItems = false, CancellationToken cancellationToken = default);
    Task<IEnumerable<PRGuidanceSummaryReadModel>> GetActivePRSummariesAsync(string repository, CancellationToken cancellationToken = default);
    Task<AnalyticsReadModel> GetAnalyticsAsync(string repository, DateTime from, DateTime to, CancellationToken cancellationToken = default);
}

public record PRGuidanceReadModel
{
    public Guid PullRequestId { get; init; }
    public string Repository { get; init; } = string.Empty;
    public string Developer { get; init; } = string.Empty;
    public string PrTitle { get; init; } = string.Empty;
    public AssistanceStatus Status { get; init; }
    public IReadOnlyList<GuidanceItemReadModel> GuidanceItems { get; init; } = Array.Empty<GuidanceItemReadModel>();
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
    public int TotalItems => GuidanceItems.Count;
    public int CompletedItems => GuidanceItems.Count(g => g.Progress == ProgressStatus.Completed);
    public int ProgressPercentage => TotalItems > 0 ? (CompletedItems * 100) / TotalItems : 0;
}

public record GuidanceItemReadModel
{
    public string Id { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public GuidanceType Type { get; init; }
    public Priority Priority { get; init; }
    public ProgressStatus Progress { get; init; }
    public string? FilePath { get; init; }
    public int? LineNumber { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}

public record PRGuidanceSummaryReadModel
{
    public Guid PullRequestId { get; init; }
    public string Repository { get; init; } = string.Empty;
    public string Developer { get; init; } = string.Empty;
    public string PrTitle { get; init; } = string.Empty;
    public AssistanceStatus Status { get; init; }
    public int TotalGuidanceItems { get; init; }
    public int CompletedItems { get; init; }
    public int CriticalItems { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}

public record AnalyticsReadModel
{
    public string Repository { get; init; } = string.Empty;
    public int TotalPRsAssisted { get; init; }
    public int CompletedPRs { get; init; }
    public int ActivePRs { get; init; }
    public double AverageCompletionTimeHours { get; init; }
    public Dictionary<GuidanceType, int> GuidanceTypeDistribution { get; init; } = new();
    public Dictionary<Priority, int> PriorityDistribution { get; init; } = new();
    public double AverageGuidanceItemsPerPR { get; init; }
}
