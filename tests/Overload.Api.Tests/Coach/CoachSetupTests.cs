using Anthropic;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenAI.Embeddings;
using Overload.Api.Coach;
using Overload.Api.Coach.Search;

namespace Overload.Api.Tests.Coach;

public class CoachSetupTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("Coach:RetrievedStudies", "0", nameof(CoachOptions.RetrievedStudies))]
    [InlineData("Coach:RetrievedStudies", "21", nameof(CoachOptions.RetrievedStudies))]
    [InlineData("Coach:ChatModel", "", nameof(CoachOptions.ChatModel))]
    [InlineData("Coach:EmbeddingModel", "", nameof(CoachOptions.EmbeddingModel))]
    public void Startup_WithInvalidSetting_Fails(string settingName, string value, string propertyName)
    {
        var exception = Assert.Throws<OptionsValidationException>(
            () => StartupValidation.Run(settingName, value));

        Assert.Contains(propertyName, exception.Message);
    }

    [Theory]
    [InlineData(typeof(IAnthropicClient), "Anthropic:ApiKey")]
    [InlineData(typeof(EmbeddingClient), "OpenAI:ApiKey")]
    [InlineData(typeof(StudySearch), "OpenAI:ApiKey")]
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
    [InlineData(typeof(StudySearch), "OpenAI:ApiKey")]
    public void AiClient_WithApiKey_IsRegistered(Type clientType, string settingName)
    {
        using var withKey = WithSetting(settingName, "test-key");

        Assert.NotNull(withKey.Services.GetRequiredService(clientType));
    }

    // Input: StudySearch requested twice from the same app.
    // Expected: the same object, so the study vectors are kept between searches.
    [Fact]
    public void StudySearch_RequestedTwice_IsTheSameObject()
    {
        using var withKey = WithSetting("OpenAI:ApiKey", "test-key");

        var first = withKey.Services.GetRequiredService<StudySearch>();
        var second = withKey.Services.GetRequiredService<StudySearch>();

        Assert.Same(first, second);
    }

    private WebApplicationFactory<Program> WithSetting(string name, string value) =>
        factory.WithWebHostBuilder(builder => builder.UseSetting(name, value));
}
