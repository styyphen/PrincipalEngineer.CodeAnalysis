namespace PrincipalEngineer.Analysis.Core.ValueObjects;

public record DeveloperIntent
{
    public string Intent { get; init; } = string.Empty;
    public string PrimaryGoal { get; init; } = string.Empty;
    public IReadOnlyList<string> Challenges { get; init; } = Array.Empty<string>();
    public string Complexity { get; init; } = "medium";
    public IReadOnlyList<string> FocusAreas { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> SuggestedGuidanceTypes { get; init; } = Array.Empty<string>();
}
