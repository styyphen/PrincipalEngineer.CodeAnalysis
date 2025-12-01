using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PrincipalEngineer.Analysis.LLM.Configuration;
using PrincipalEngineer.Analysis.LLM.Interfaces;
using PrincipalEngineer.Analysis.LLM.Models;

namespace PrincipalEngineer.Analysis.LLM.Services;

public class OllamaService : ILLMService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaConfiguration _config;
    private readonly ICodeSanitizer _codeSanitizer;
    private readonly ILogger<OllamaService> _logger;

    public OllamaService(
        HttpClient httpClient,
        IOptions<OllamaConfiguration> config,
        ICodeSanitizer codeSanitizer,
        ILogger<OllamaService> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _config = config?.Value ?? throw new ArgumentNullException(nameof(config));
        _codeSanitizer = codeSanitizer ?? throw new ArgumentNullException(nameof(codeSanitizer));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _httpClient.BaseAddress = new Uri(_config.BaseUrl);
        _httpClient.Timeout = _config.RequestTimeout;
    }

    public async Task<LLMResponse> GenerateGuidanceAsync(
        GuidanceRequest request,
        CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            _logger.LogInformation("Generating {Type} guidance using Ollama", request.Type);

            var sanitizedPrompt = _config.EnableCodeSanitization
                ? await _codeSanitizer.SanitizeAsync(request.Prompt, cancellationToken)
                : request.Prompt;

            var ollamaRequest = new OllamaGenerateRequest
            {
                Model = _config.DefaultModel,
                Prompt = sanitizedPrompt,
                Options = new OllamaOptions
                {
                    Temperature = _config.Temperature,
                    NumPredict = _config.MaxTokens,
                    Stop = new[] { "```\n\n", "## End" }
                },
                Stream = false,
                System = GetSystemPrompt(request.Type)
            };

            var response = await _httpClient.PostAsJsonAsync("/api/generate", ollamaRequest, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(cancellationToken: cancellationToken);

            if (result == null)
                throw new LLMServiceException("Failed to deserialize Ollama response");

            var processingTime = DateTime.UtcNow - startTime;

            _logger.LogInformation(
                "Guidance generated successfully in {Duration}ms ({TokenCount} tokens)",
                processingTime.TotalMilliseconds,
                result.EvalCount);

            return new LLMResponse
            {
                Content = result.Response,
                Model = result.Model,
                ProcessedLocally = true,
                SanitizationApplied = _config.EnableCodeSanitization,
                ProcessingTime = processingTime,
                TokensGenerated = result.EvalCount
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error communicating with Ollama service");
            throw new LLMServiceException("Failed to communicate with Ollama service", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse Ollama response");
            throw new LLMServiceException("Invalid response from Ollama service", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error generating guidance with Ollama");
            throw new LLMServiceException("Failed to generate guidance", ex);
        }
    }

    public async Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/tags", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Ollama health check failed");
            return false;
        }
    }

    private string GetSystemPrompt(Core.Enums.GuidanceType type)
    {
        return type switch
        {
            Core.Enums.GuidanceType.Implementation =>
                "You are a helpful senior software engineer providing implementation guidance to a developer working on a draft pull request. Be supportive, educational, and focus on practical advice.",

            Core.Enums.GuidanceType.Security =>
                "You are a security expert reviewing code for potential vulnerabilities. Explain security issues clearly and provide concrete remediation steps.",

            Core.Enums.GuidanceType.Performance =>
                "You are a performance optimization specialist. Identify performance bottlenecks and suggest specific improvements with examples.",

            Core.Enums.GuidanceType.Architecture =>
                "You are a software architect. Provide guidance on design patterns, separation of concerns, and architectural best practices.",

            Core.Enums.GuidanceType.Testing =>
                "You are a test engineering expert. Suggest testing strategies, test cases, and how to improve test coverage.",

            Core.Enums.GuidanceType.CriticalIssues =>
                "You are a principal engineer reviewing critical code issues. Be direct but supportive, focusing on why these issues matter and how to fix them.",

            _ =>
                "You are a helpful software engineering mentor. Provide clear, actionable guidance to help developers improve their code."
        };
    }
}
