using Anthropic;
using Microsoft.Extensions.Options;
using OpenAI.Embeddings;
using Overload.Api.Coach.Search;

namespace Overload.Api.Coach;

public static class CoachServiceCollectionExtensions
{
    public const string AnthropicApiKeyName = "Anthropic:ApiKey";
    public const string OpenAIApiKeyName = "OpenAI:ApiKey";

    /// <summary>
    /// Registers the coach settings, the two AI clients and the study search. The keys are read when a client is
    /// first used, so the rest of the API and the tests run without them.
    /// </summary>
    public static IServiceCollection AddCoach(this IServiceCollection services)
    {
        services.AddOptions<CoachOptions>()
            .BindConfiguration(CoachOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<AnalysisLimits>()
            .BindConfiguration(AnalysisLimits.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IAnthropicClient>(provider =>
            new AnthropicClient { ApiKey = GetApiKey(provider, AnthropicApiKeyName) });

        services.AddSingleton(provider => new EmbeddingClient(
            provider.GetRequiredService<IOptions<CoachOptions>>().Value.EmbeddingModel,
            GetApiKey(provider, OpenAIApiKeyName)));

        services.AddSingleton<ITextEmbedder, OpenAITextEmbedder>();

        services.AddSingleton(provider => new StudySearch(
            provider.GetRequiredService<ITextEmbedder>(),
            StudyLoader.Load(Path.Combine(AppContext.BaseDirectory, "Coach", "Studies")),
            provider.GetRequiredService<IOptions<CoachOptions>>()));

        return services;
    }

    private static string GetApiKey(IServiceProvider provider, string name)
    {
        var apiKey = provider.GetRequiredService<IConfiguration>()[name];

        return string.IsNullOrWhiteSpace(apiKey)
            ? throw new InvalidOperationException(
                $"The setting '{name}' is missing. Add it with: " +
                $"dotnet user-secrets set \"{name}\" \"<your key>\" --project src/api/Overload.Api")
            : apiKey;
    }
}
