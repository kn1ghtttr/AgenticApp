using AgenticApp.Core.Models;
using AgenticApp.Core.Services;
using AgenticApp.Infrastructure.Configuration;
using AgenticApp.Infrastructure.Services;
using AgenticApp.Infrastructure.Tools;
using AgenticApp.Infrastructure.VectorStore;
using AgenticApp.Workflows.Agents;
using AgenticApp.Workflows.Orchestration;
using Microsoft.Extensions.Options;

namespace AgenticApp.Api;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAgenticAppServices(this IServiceCollection services, IConfiguration configuration)
    {
        var runtimeOptions = AppRuntimeOptionsFactory.Create(configuration);
        services.AddSingleton(Options.Create(runtimeOptions));
        services.AddSingleton(sp => sp.GetRequiredService<IOptions<AppRuntimeOptions>>().Value);

        if (AppRuntimeOptionsFactory.CanUseAzure(runtimeOptions))
        {
            services.AddSingleton<IAiResponseGenerator, AzureOpenAiResponseGenerator>();
        }
        else
        {
            services.AddSingleton<IAiResponseGenerator, NullAiResponseGenerator>();
        }

        services.AddSingleton<IWeatherService, MockWeatherService>();
        services.AddSingleton<IStockService, MockStockService>();
        services.AddSingleton<INewsService, MockNewsService>();
        services.AddSingleton<IVectorStore, InMemoryVectorStore>();

        services.AddSingleton<WeatherTools>();
        services.AddSingleton<StockTools>();
        services.AddSingleton<NewsTools>();

        services.AddSingleton<WeatherAgent>(sp =>
        {
            var tools = sp.GetRequiredService<WeatherTools>();
            var aiResponseGenerator = sp.GetRequiredService<IAiResponseGenerator>();
            var logger = sp.GetRequiredService<ILogger<WeatherAgent>>();
            return new WeatherAgent(tools, aiResponseGenerator, logger);
        });

        services.AddSingleton<FinancialAgent>(sp =>
        {
            var tools = sp.GetRequiredService<StockTools>();
            var aiResponseGenerator = sp.GetRequiredService<IAiResponseGenerator>();
            var logger = sp.GetRequiredService<ILogger<FinancialAgent>>();
            return new FinancialAgent(tools, aiResponseGenerator, logger);
        });

        services.AddSingleton<NewsResearchAgent>(sp =>
        {
            var tools = sp.GetRequiredService<NewsTools>();
            var aiResponseGenerator = sp.GetRequiredService<IAiResponseGenerator>();
            var logger = sp.GetRequiredService<ILogger<NewsResearchAgent>>();
            return new NewsResearchAgent(tools, aiResponseGenerator, logger);
        });

        services.AddSingleton<SupportAgent>(sp =>
        {
            var vectorStore = sp.GetRequiredService<IVectorStore>();
            var aiResponseGenerator = sp.GetRequiredService<IAiResponseGenerator>();
            var logger = sp.GetRequiredService<ILogger<SupportAgent>>();
            return new SupportAgent(vectorStore, aiResponseGenerator, logger);
        });

        services.AddSingleton<AgentRouter>();
        services.AddSingleton<IAgentOrchestrator, MultiAgentOrchestrator>();

        return services;
    }
}

