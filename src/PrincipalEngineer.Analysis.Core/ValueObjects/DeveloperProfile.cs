using PrincipalEngineer.Analysis.Core.Enums;

namespace PrincipalEngineer.Analysis.Core.ValueObjects;

public record DeveloperProfile
{
    public string DisplayName { get; init; }
    public string Username { get; init; }
    public SkillLevel SkillLevel { get; init; }
    public string? Email { get; init; }

    public DeveloperProfile(string username, SkillLevel skillLevel, string? displayName = null, string? email = null)
    {
        Username = username ?? throw new ArgumentNullException(nameof(username));
        DisplayName = displayName ?? username;
        SkillLevel = skillLevel;
        Email = email;
    }
}
