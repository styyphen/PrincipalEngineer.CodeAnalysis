using PrincipalEngineer.Analysis.Core.Common;
using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.Enums;
using PrincipalEngineer.Analysis.Core.Events;
using PrincipalEngineer.Analysis.Core.ValueObjects;

namespace PrincipalEngineer.Analysis.Core.Aggregates;

public class DraftPRAssistance : AggregateRoot
{
    public Guid PullRequestId { get; private set; }
    public string Repository { get; private set; }
    public string Developer { get; private set; }
    public AssistanceStatus Status { get; private set; }
    public PullRequestInfo PrInfo { get; private set; }

    private readonly List<GuidanceComment> _guidanceComments = new();
    public IReadOnlyList<GuidanceComment> GuidanceComments => _guidanceComments.AsReadOnly();

    public DateTime? AnalysisStartedAtUtc { get; private set; }
    public DateTime? GuidanceProvidedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    private DraftPRAssistance() : base()
    {
        Repository = string.Empty;
        Developer = string.Empty;
        PrInfo = null!;
    }

    private DraftPRAssistance(
        Guid pullRequestId,
        string repository,
        string developer,
        PullRequestInfo prInfo) : base()
    {
        PullRequestId = pullRequestId;
        Repository = repository ?? throw new ArgumentNullException(nameof(repository));
        Developer = developer ?? throw new ArgumentNullException(nameof(developer));
        PrInfo = prInfo ?? throw new ArgumentNullException(nameof(prInfo));
        Status = AssistanceStatus.Pending;

        AddDomainEvent(new DraftPRAssistanceCreatedEvent(
            Guid.Parse(Id),
            pullRequestId,
            repository,
            developer
        ));
    }

    public static DraftPRAssistance Create(
        Guid pullRequestId,
        string repository,
        string developer,
        PullRequestInfo prInfo)
    {
        return new DraftPRAssistance(pullRequestId, repository, developer, prInfo);
    }

    public void StartAnalysis()
    {
        if (Status != AssistanceStatus.Pending)
            throw new InvalidOperationException($"Cannot start analysis when status is {Status}");

        Status = AssistanceStatus.Analyzing;
        AnalysisStartedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;

        AddDomainEvent(new AnalysisStartedEvent(Guid.Parse(Id), PullRequestId));
    }

    public void AddGuidance(GuidanceComment guidance)
    {
        if (guidance == null)
            throw new ArgumentNullException(nameof(guidance));

        _guidanceComments.Add(guidance);

        if (Status == AssistanceStatus.Analyzing || Status == AssistanceStatus.Pending)
        {
            Status = AssistanceStatus.GuidanceProvided;
            GuidanceProvidedAtUtc = DateTime.UtcNow;
        }

        UpdatedAtUtc = DateTime.UtcNow;

        AddDomainEvent(new GuidanceProvidedEvent(
            Guid.Parse(Id),
            PullRequestId,
            guidance.Type,
            guidance.Priority
        ));
    }

    public void UpdateProgress(string guidanceId, ProgressStatus status)
    {
        var guidance = _guidanceComments.FirstOrDefault(g => g.Id == guidanceId);

        if (guidance == null)
            throw new InvalidOperationException($"Guidance with ID {guidanceId} not found");

        guidance.UpdateProgress(status);
        UpdatedAtUtc = DateTime.UtcNow;

        // Check if all guidance items are completed
        if (_guidanceComments.All(g => g.Progress == ProgressStatus.Completed || g.Progress == ProgressStatus.Skipped))
        {
            Complete();
        }
        else if (_guidanceComments.Any(g => g.Progress == ProgressStatus.InProgress))
        {
            if (Status != AssistanceStatus.InProgress)
            {
                Status = AssistanceStatus.InProgress;
            }
        }
    }

    public void Complete()
    {
        if (Status == AssistanceStatus.Completed)
            return;

        Status = AssistanceStatus.Completed;
        CompletedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;

        AddDomainEvent(new AssistanceCompletedEvent(Guid.Parse(Id), PullRequestId));
    }

    public void Cancel()
    {
        if (Status == AssistanceStatus.Completed)
            throw new InvalidOperationException("Cannot cancel completed assistance");

        Status = AssistanceStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;

        AddDomainEvent(new AssistanceCancelledEvent(Guid.Parse(Id), PullRequestId));
    }
}
