using PrincipalEngineer.Analysis.Core.Enums;

namespace PrincipalEngineer.Analysis.LLM.Models;

public class GuidanceRequest
{
    public string Prompt { get; set; } = string.Empty;
    public GuidanceType Type { get; set; }
    public Dictionary<string, object>? Context { get; set; }
}

public class LLMResponse
{
    public string Content { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public bool ProcessedLocally { get; set; }
    public bool SanitizationApplied { get; set; }
    public TimeSpan ProcessingTime { get; set; }
    public int TokensGenerated { get; set; }
}

public class LLMServiceException : Exception
{
    public LLMServiceException(string message) : base(message) { }
    public LLMServiceException(string message, Exception innerException) : base(message, innerException) { }
}
