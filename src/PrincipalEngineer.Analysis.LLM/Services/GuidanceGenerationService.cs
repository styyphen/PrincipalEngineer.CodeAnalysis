using Microsoft.Extensions.Logging;
using PrincipalEngineer.Analysis.Core.Entities;
using PrincipalEngineer.Analysis.Core.Enums;
using PrincipalEngineer.Analysis.Core.ValueObjects;
using PrincipalEngineer.Analysis.LLM.Interfaces;
using PrincipalEngineer.Analysis.LLM.Models;

namespace PrincipalEngineer.Analysis.LLM.Services;

public class GuidanceGenerationService : IGuidanceGenerationService
{
    private readonly ILLMService _llmService;
    private readonly ILogger<GuidanceGenerationService> _logger;

    public GuidanceGenerationService(
        ILLMService llmService,
        ILogger<GuidanceGenerationService> logger)
    {
        _llmService = llmService ?? throw new ArgumentNullException(nameof(llmService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IEnumerable<GuidanceComment>> GenerateGuidanceAsync(
        DeveloperIntent intent,
        AnalysisResult staticAnalysisResult,
        CancellationToken cancellationToken = default)
    {
        var guidanceItems = new List<GuidanceComment>();

        _logger.LogInformation(
            "Generating guidance for intent: {Intent} with {ViolationCount} violations",
            intent.Intent,
            staticAnalysisResult.TotalViolations);

        try
        {
            // 1. Generate implementation guidance based on intent
            if (intent.SuggestedGuidanceTypes.Contains("implementation"))
            {
                var implementationGuidance = await GenerateImplementationGuidanceAsync(intent, cancellationToken);
                guidanceItems.Add(implementationGuidance);
            }

            // 2. Enhance critical violations with educational content
            if (staticAnalysisResult.CriticalViolations > 0)
            {
                var criticalGuidance = await GenerateCriticalViolationsGuidanceAsync(
                    staticAnalysisResult.Violations.Where(v => v.Severity == ViolationSeverity.Critical),
                    intent,
                    cancellationToken);
                guidanceItems.Add(criticalGuidance);
            }

            // 3. Security-specific guidance
            if (staticAnalysisResult.SecurityViolations > 0)
            {
                var securityGuidance = await GenerateSecurityGuidanceAsync(
                    staticAnalysisResult.Violations.Where(v => v.Category == ViolationCategory.Security),
                    intent,
                    cancellationToken);
                guidanceItems.Add(securityGuidance);
            }

            // 4. General quality improvements for other violations
            var otherViolations = staticAnalysisResult.Violations
                .Where(v => v.Severity != ViolationSeverity.Critical && v.Category != ViolationCategory.Security)
                .ToList();

            if (otherViolations.Any())
            {
                var qualityGuidance = await GenerateCodeQualityGuidanceAsync(otherViolations, intent, cancellationToken);
                guidanceItems.Add(qualityGuidance);
            }

            _logger.LogInformation("Generated {GuidanceCount} guidance items", guidanceItems.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate guidance");

            // Return at least a basic guidance item
            guidanceItems.Add(new GuidanceComment(
                "Review the code changes and ensure they meet quality standards.",
                GuidanceType.Implementation,
                Priority.Medium
            ));
        }

        return guidanceItems;
    }

    private async Task<GuidanceComment> GenerateImplementationGuidanceAsync(
        DeveloperIntent intent,
        CancellationToken cancellationToken)
    {
        var prompt = $@"
Generate helpful implementation guidance for a developer working on: {intent.Intent}

**Primary Goal:** {intent.PrimaryGoal}
**Complexity Level:** {intent.Complexity}
**Potential Challenges:** {string.Join(", ", intent.Challenges)}
**Focus Areas:** {string.Join(", ", intent.FocusAreas)}

Create a supportive implementation guide that includes:
1. **Implementation Checklist** - Key steps to complete the work
2. **Best Practices** - Relevant patterns and principles
3. **Testing Strategy** - How to validate their implementation
4. **Potential Pitfalls** - Common issues to avoid

Format as markdown with clear sections. Be encouraging and helpful - this is work in progress.
Keep advice concise and directly relevant to their changes.
Focus on the most impactful guidance first.
";

        var response = await _llmService.GenerateGuidanceAsync(new GuidanceRequest
        {
            Prompt = prompt,
            Type = GuidanceType.Implementation
        }, cancellationToken);

        return new GuidanceComment(
            response.Content,
            GuidanceType.Implementation,
            intent.Complexity == "high" ? Priority.High : Priority.Medium
        );
    }

    private async Task<GuidanceComment> GenerateCriticalViolationsGuidanceAsync(
        IEnumerable<StaticViolation> violations,
        DeveloperIntent intent,
        CancellationToken cancellationToken)
    {
        var violationsList = violations.Take(5).ToList(); // Limit to top 5 critical issues
        var violationsSummary = string.Join("\n", violationsList.Select(v =>
            $"- **{v.RuleName}** in {Path.GetFileName(v.FilePath)}:{v.LineNumber}\n  {v.Message}"));

        var prompt = $@"
A developer working on '{intent.Intent}' has some critical code issues that need attention:

**Critical Violations Found:**
{violationsSummary}

**Developer Context:**
- Goal: {intent.PrimaryGoal}
- Complexity: {intent.Complexity}

Create helpful guidance that:
1. Explains why these issues are critical in their specific context
2. Provides clear steps to resolve each issue
3. Explains the business impact if not fixed
4. Suggests how to prevent similar issues

Format as markdown. Be supportive and educational - focus on learning, not criticism.
Prioritize the most critical fixes first.
";

        var response = await _llmService.GenerateGuidanceAsync(new GuidanceRequest
        {
            Prompt = prompt,
            Type = GuidanceType.CriticalIssues
        }, cancellationToken);

        return new GuidanceComment(
            response.Content,
            GuidanceType.CriticalIssues,
            Priority.Critical
        );
    }

    private async Task<GuidanceComment> GenerateSecurityGuidanceAsync(
        IEnumerable<StaticViolation> violations,
        DeveloperIntent intent,
        CancellationToken cancellationToken)
    {
        var violationsList = violations.Take(5).ToList();
        var violationsSummary = string.Join("\n", violationsList.Select(v =>
            $"- **{v.RuleName}** ({v.RuleId}) in {Path.GetFileName(v.FilePath)}:{v.LineNumber}\n  {v.Message}"));

        var prompt = $@"
Security vulnerabilities have been detected in the code for: '{intent.Intent}'

**Security Issues:**
{violationsSummary}

Provide security-focused guidance:
1. Explain the security risk for each issue
2. Show how these could be exploited
3. Provide secure code examples
4. Recommend security best practices

Format as markdown. Be clear and direct about security risks.
Prioritize by severity and exploitability.
";

        var response = await _llmService.GenerateGuidanceAsync(new GuidanceRequest
        {
            Prompt = prompt,
            Type = GuidanceType.Security
        }, cancellationToken);

        return new GuidanceComment(
            response.Content,
            GuidanceType.Security,
            Priority.Critical
        );
    }

    private async Task<GuidanceComment> GenerateCodeQualityGuidanceAsync(
        IList<StaticViolation> violations,
        DeveloperIntent intent,
        CancellationToken cancellationToken)
    {
        var topViolations = violations
            .GroupBy(v => v.RuleId)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => $"- **{g.First().RuleName}** ({g.Count()} occurrences)")
            .ToList();

        var violationsSummary = string.Join("\n", topViolations);

        var prompt = $@"
The code for '{intent.Intent}' has some quality improvements that could be made:

**Common Issues:**
{violationsSummary}

**Total violations:** {violations.Count}

Provide constructive guidance on:
1. Why these patterns matter for code quality
2. How to address the most common issues
3. Best practices to follow
4. Quick wins for immediate improvement

Format as markdown. Be encouraging - these are opportunities for improvement.
Focus on education and practical solutions.
";

        var response = await _llmService.GenerateGuidanceAsync(new GuidanceRequest
        {
            Prompt = prompt,
            Type = GuidanceType.CodeQuality
        }, cancellationToken);

        return new GuidanceComment(
            response.Content,
            GuidanceType.CodeQuality,
            Priority.Medium
        );
    }
}
