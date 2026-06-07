namespace AgenticApp.Core.Models;

/// <summary>
/// Runtime mode and AI provider settings.
/// </summary>
public class AppRuntimeOptions
{
    public RuntimeMode Mode { get; set; } = RuntimeMode.Local;
    public AzureOpenAiOptions AzureOpenAi { get; set; } = new();
}

public class AzureOpenAiOptions
{
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string ModelName { get; set; } = "gpt-4o";
    public string EmbeddingModel { get; set; } = "text-embedding-3-large";
}

