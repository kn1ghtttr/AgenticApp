using AgenticApp.Core.Models;
using AgenticApp.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace AgenticApp.Tests;

/// <summary>
/// Tests for runtime configuration and Azure mode detection.
/// </summary>
public class RuntimeConfigurationTests
{
    [Fact]
    public void Factory_Should_Default_To_Local_Mode()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();

        var options = AppRuntimeOptionsFactory.Create(configuration);

        Assert.Equal(RuntimeMode.Local, options.Mode);
        Assert.False(AppRuntimeOptionsFactory.CanUseAzure(options));
    }

    [Fact]
    public void Factory_Should_Enable_Azure_When_Mode_And_Endpoint_Are_Configured()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Runtime:Mode"] = "Azure",
                ["AzureOpenAI:Endpoint"] = "https://example.openai.azure.com/",
                ["AzureOpenAI:ModelName"] = "gpt-4o"
            })
            .Build();

        var options = AppRuntimeOptionsFactory.Create(configuration);

        Assert.Equal(RuntimeMode.Azure, options.Mode);
        Assert.Equal("https://example.openai.azure.com/", options.AzureOpenAi.Endpoint);
        Assert.True(AppRuntimeOptionsFactory.CanUseAzure(options));
    }
}

