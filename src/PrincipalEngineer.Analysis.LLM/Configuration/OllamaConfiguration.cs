namespace PrincipalEngineer.Analysis.LLM.Configuration;

public class OllamaConfiguration
{
    public const string SectionName = "Ollama";

    public string BaseUrl { get; set; } = "http://localhost:11434";
    public string DefaultModel { get; set; } = "codellama:13b-instruct";
    public int MaxTokens { get; set; } = 2048;
    public float Temperature { get; set; } = 0.3f;
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromMinutes(2);
    public bool EnableCodeSanitization { get; set; } = true;
    public int MaxRetries { get; set; } = 3;
}
