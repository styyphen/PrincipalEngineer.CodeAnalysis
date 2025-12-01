using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.Enums;
using PrincipalEngineer.Analysis.Core.ValueObjects;
using PrincipalEngineer.Analysis.LLM.Interfaces;
using PrincipalEngineer.Analysis.LLM.Models;

namespace PrincipalEngineer.Analysis.LLM.Services;

public class DeveloperIntentAnalyzer : IDeveloperIntentAnalyzer
{
    private readonly ILLMService _llmService;
    private readonly ILogger<DeveloperIntentAnalyzer> _logger;

    public DeveloperIntentAnalyzer(
        ILLMService llmService,
        ILogger<DeveloperIntentAnalyzer> logger)
    {
        _llmService = llmService ?? throw new ArgumentNullException(nameof(llmService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<DeveloperIntent> AnalyzeIntentAsync(
        PullRequestInfo prInfo,
        IEnumerable<CodeChange> changes,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Analyzing developer intent for PR: {PrTitle}", prInfo.Title);

            var changesSummary = GenerateChangesSummary(changes);

            var prompt = $@"
Analyze this draft pull request to understand the developer's intent and provide helpful guidance.

**PR Title:** {prInfo.Title}
**PR Description:** {prInfo.Description}
**Author:** {prInfo.Author.DisplayName} (Level: {prInfo.Author.SkillLevel})
**Branch:** {prInfo.Branch}

**Code Changes Summary:**
{changesSummary}

Based on the title, description, and code changes, analyze:
1. What is the developer trying to achieve?
2. What challenges might they face?
3. What type of guidance would be most helpful?
4. What is the complexity level of this change?
5. What areas should they focus on for quality?

Respond in JSON format:
{{
  ""intent"": ""Brief description of what they're trying to achieve"",
  ""primaryGoal"": ""The main objective"",
  ""challenges"": [""List of potential challenges""],
  ""complexity"": ""low|medium|high"",
  ""focusAreas"": [""Areas where guidance would be most valuable""],
  ""suggestedGuidanceTypes"": [""implementation"", ""architecture"", ""security"", ""performance"", ""testing""]
}}";

            var response = await _llmService.GenerateGuidanceAsync(new GuidanceRequest
            {
                Prompt = prompt,
                Type = GuidanceType.IntentAnalysis
            }, cancellationToken);

            // Try to parse the JSON response
            var intent = TryParseIntent(response.Content);

            _logger.LogInformation(
                "Intent analysis completed: {Intent} (Complexity: {Complexity})",
                intent.Intent,
                intent.Complexity);

            return intent;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to analyze developer intent");

            // Return a default intent rather than throwing
            return new DeveloperIntent
            {
                Intent = "Implement changes in draft pull request",
                PrimaryGoal = prInfo.Title,
                Challenges = new[] { "Unable to analyze intent automatically" },
                Complexity = "medium",
                FocusAreas = new[] { "code quality", "testing" },
                SuggestedGuidanceTypes = new[] { "implementation" }
            };
        }
    }

    private string GenerateChangesSummary(IEnumerable<CodeChange> changes)
    {
        var summary = new StringBuilder();
        var changesList = changes.ToList();

        foreach (var change in changesList.Take(10)) // Limit for prompt size
        {
            summary.AppendLine($"- {change.ChangeType}: {change.FilePath} ({change.Language})");
            if (change.AddedLines > 0)
                summary.AppendLine($"  Added: {change.AddedLines} lines");
            if (change.RemovedLines > 0)
                summary.AppendLine($"  Removed: {change.RemovedLines} lines");
        }

        var totalChanges = changesList.Count;
        if (totalChanges > 10)
        {
            summary.AppendLine($"... and {totalChanges - 10} more files");
        }

        return summary.ToString();
    }

    private DeveloperIntent TryParseIntent(string content)
    {
        try
        {
            // Try to extract JSON from markdown code blocks if present
            var jsonContent = ExtractJsonFromMarkdown(content);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var intent = JsonSerializer.Deserialize<DeveloperIntent>(jsonContent, options);
            return intent ?? CreateDefaultIntent();
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to parse intent JSON, using default");
            return CreateDefaultIntent();
        }
    }

    private string ExtractJsonFromMarkdown(string content)
    {
        // Check if content is wrapped in markdown code blocks
        var jsonMatch = System.Text.RegularExpressions.Regex.Match(content, @"```(?:json)?\s*(\{[\s\S]*?\})\s*```");
        if (jsonMatch.Success)
        {
            return jsonMatch.Groups[1].Value.Trim();
        }

        // Try to find JSON object without code blocks
        var objectMatch = System.Text.RegularExpressions.Regex.Match(content, @"\{[\s\S]*\}");
        if (objectMatch.Success)
        {
            return objectMatch.Value.Trim();
        }

        return content;
    }

    private DeveloperIntent CreateDefaultIntent()
    {
        return new DeveloperIntent
        {
            Intent = "Implement changes in draft pull request",
            PrimaryGoal = "Complete the implementation",
            Challenges = new[] { "Code quality", "Testing coverage" },
            Complexity = "medium",
            FocusAreas = new[] { "implementation", "testing" },
            SuggestedGuidanceTypes = new[] { "implementation" }
        };
    }
}
