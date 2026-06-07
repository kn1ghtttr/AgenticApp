using AgenticApp.Core.Models;
using Microsoft.Extensions.Configuration;

namespace AgenticApp.Infrastructure.Configuration;

/// <summary>
/// Builds strongly typed runtime options from configuration and environment variables.
/// </summary>
public static class AppRuntimeOptionsFactory
{
    public static AppRuntimeOptions Create(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var options = new AppRuntimeOptions();
        var runtimeModeRaw = configuration["Runtime:Mode"]
            ?? configuration["Demo:Mode"]
            ?? Environment.GetEnvironmentVariable("AGENTIC_APP_MODE")
            ?? nameof(RuntimeMode.Local);

        if (Enum.TryParse<RuntimeMode>(runtimeModeRaw, ignoreCase: true, out var runtimeMode))
        {
            options.Mode = runtimeMode;
        }

        options.AzureOpenAi.Endpoint = configuration["AzureOpenAI:Endpoint"]
            ?? Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
            ?? string.Empty;
        options.AzureOpenAi.ApiKey = configuration["AzureOpenAI:ApiKey"]
            ?? Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY")
            ?? string.Empty;
        options.AzureOpenAi.ModelName = configuration["AzureOpenAI:ModelName"]
            ?? Environment.GetEnvironmentVariable("AZURE_OPENAI_MODEL_NAME")
            ?? "gpt-4o";
        options.AzureOpenAi.EmbeddingModel = configuration["AzureOpenAI:EmbeddingModel"]
            ?? Environment.GetEnvironmentVariable("AZURE_OPENAI_EMBEDDING_MODEL")
            ?? "text-embedding-3-large";

        return options;
    }

    public static bool CanUseAzure(AppRuntimeOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        return options.Mode == RuntimeMode.Azure && !string.IsNullOrWhiteSpace(options.AzureOpenAi.Endpoint);
    }
}

