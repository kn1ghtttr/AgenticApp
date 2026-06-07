using AgenticApp.Core.Models;
using AgenticApp.Core.Services;
using Azure;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace AgenticApp.Infrastructure.Services;

/// <summary>
/// Response generator backed by Azure OpenAI.
/// </summary>
public sealed class AzureOpenAiResponseGenerator : IAiResponseGenerator
{
    private readonly ChatClient _chatClient;
    private readonly ILogger<AzureOpenAiResponseGenerator> _logger;

    public bool IsAvailable => true;

    public AzureOpenAiResponseGenerator(AppRuntimeOptions options, ILogger<AzureOpenAiResponseGenerator> logger)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.AzureOpenAi.Endpoint);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.AzureOpenAi.ModelName);

        _logger = logger;

        var endpoint = new Uri(options.AzureOpenAi.Endpoint);
        AzureOpenAIClient client;

        if (string.IsNullOrWhiteSpace(options.AzureOpenAi.ApiKey))
        {
            client = new AzureOpenAIClient(endpoint, new DefaultAzureCredential());
        }
        else
        {
            client = new AzureOpenAIClient(endpoint, new AzureKeyCredential(options.AzureOpenAi.ApiKey));
        }

        _chatClient = client.GetChatClient(options.AzureOpenAi.ModelName);
    }

    public async Task<string?> GenerateAsync(
        string systemPrompt,
        string userPrompt,
        string context,
        CancellationToken cancellationToken = default)
    {
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(systemPrompt),
            new UserChatMessage($"Context:\n{context}\n\nUser request:\n{userPrompt}")
        };

        try
        {
            var completion = await _chatClient.CompleteChatAsync(messages, cancellationToken: cancellationToken);
            var text = completion.Value.Content
                .Select(part => part.Text)
                .FirstOrDefault(static value => !string.IsNullOrWhiteSpace(value));

            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Azure OpenAI generation failed, local fallback will be used.");
            return null;
        }
    }
}

