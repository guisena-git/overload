using Anthropic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenAI.Embeddings;
using Overload.Api.Coach;

namespace Overload.Api.Tests.Coach;

public class CoachSetupTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public void Startup_WithInvalidSetting_Fails()
    {
        using var invalid = WithSetting("Coach:ComparisonWeeks", "0");

        var exception = Assert.Throws<OptionsValidationException>(() => invalid.CreateClient());

        Assert.Contains(nameof(CoachOptions.ComparisonWeeks), exception.Message);
    }

    [Theory]
    [InlineData(typeof(IAnthropicClient), "Anthropic:ApiKey")]
    [InlineData(typeof(EmbeddingClient), "OpenAI:ApiKey")]
    public void AiClient_WithoutApiKey_FailsNamingTheSetting(Type clientType, string settingName)
    {
        using var withoutKey = WithSetting(settingName, "");

        var exception = Assert.Throws<InvalidOperationException>(
            () => withoutKey.Services.GetRequiredService(clientType));

        Assert.Contains(settingName, exception.Message);
    }

    [Theory]
    [InlineData(typeof(IAnthropicClient), "Anthropic:ApiKey")]
    [InlineData(typeof(EmbeddingClient), "OpenAI:ApiKey")]
    public void AiClient_WithApiKey_IsRegistered(Type clientType, string settingName)
    {
        using var withKey = WithSetting(settingName, "test-key");

        Assert.NotNull(withKey.Services.GetRequiredService(clientType));
    }

    private WebApplicationFactory<Program> WithSetting(string name, string value) =>
        factory.WithWebHostBuilder(builder => builder.UseSetting(name, value));
}
