using PrincipalEngineer.Analysis.Core.Common;
using PrincipalEngineer.Analysis.Core.Enums;

namespace PrincipalEngineer.Analysis.Core.Events;

public record DraftPRAssistanceCreatedEvent(
    Guid AssistanceId,
    Guid PullRequestId,
    string Repository,
    string Developer
) : DomainEvent;

public record AnalysisStartedEvent(
    Guid AssistanceId,
    Guid PullRequestId
) : DomainEvent;

public record GuidanceProvidedEvent(
    Guid AssistanceId,
    Guid PullRequestId,
    GuidanceType Type,
    Priority Priority
) : DomainEvent;

public record AssistanceCompletedEvent(
    Guid AssistanceId,
    Guid PullRequestId
) : DomainEvent;

public record AssistanceCancelledEvent(
    Guid AssistanceId,
    Guid PullRequestId
) : DomainEvent;
