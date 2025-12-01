namespace PrincipalEngineer.Analysis.Core.ValueObjects;

public record PullRequestInfo
{
    public string Title { get; init; }
    public string Description { get; init; }
    public string Branch { get; init; }
    public DeveloperProfile Author { get; init; }
    public int Number { get; init; }

    public PullRequestInfo(
        string title,
        string description,
        string branch,
        DeveloperProfile author,
        int number)
    {
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? string.Empty;
        Branch = branch ?? throw new ArgumentNullException(nameof(branch));
        Author = author ?? throw new ArgumentNullException(nameof(author));
        Number = number;
    }
}
